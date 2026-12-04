using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MapleMacro
{
    internal sealed class WindowSnap : NativeWindow
    {
        private const int SystemCommand = 0x0112;
        private const int MoveFromCaption = 0xF012;
        private const int Moving = 0x0216;
        private const int EnterSizeMove = 0x0231;
        private const int ExitSizeMove = 0x0232;

        private readonly Form window;
        private readonly Form main;
        private readonly bool rememberPlacement;
        private DockedEdge dockedEdge;
        private DockedEdge dragStartEdge;
        private Point dockedOffset;
        private Point dragStartLocation;
        private Point? lastDragLocation;
        private bool dragging;
        private bool syncingFromMain;

        internal static void Attach(Form window, params Control[] dragSurfaces) =>
            Attach(window, null, DockedEdge.None, false, dragSurfaces);

        internal static void AttachFollower(Form window, Form main, DockedEdge defaultEdge,
            bool rememberPlacement, params Control[] dragSurfaces) =>
            Attach(window, main, defaultEdge, rememberPlacement, dragSurfaces);

        private static void Attach(Form window, Form main, DockedEdge defaultEdge,
            bool rememberPlacement, Control[] dragSurfaces)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            WindowCorners.Attach(window);
            _ = new WindowSnap(window, main, defaultEdge, rememberPlacement, dragSurfaces);
        }

        private WindowSnap(Form window, Form main, DockedEdge defaultEdge, bool rememberPlacement, Control[] dragSurfaces)
        {
            this.window = window;
            this.main = main;
            this.rememberPlacement = rememberPlacement;
            dockedEdge = defaultEdge;

            window.HandleCreated += (sender, args) => AssignHandle(window.Handle);
            window.HandleDestroyed += (sender, args) =>
            {
                dragging = false;
                ReleaseHandle();
            };
            if (window.IsHandleCreated)
                AssignHandle(window.Handle);
            foreach (Control surface in dragSurfaces)
                surface.MouseDown += DragCaption;

            if (main == null)
                return;

            if (rememberPlacement)
                RestorePlacement(defaultEdge);
            PlaceBeforeFirstShow();
            main.LocationChanged += OnLayoutChanged;
            main.SizeChanged += OnSizeChanged;
            window.SizeChanged += OnSizeChanged;
            window.VisibleChanged += OnLayoutChanged;
            window.Disposed += (sender, args) =>
            {
                main.LocationChanged -= OnLayoutChanged;
                main.SizeChanged -= OnSizeChanged;
            };
        }

        private void DragCaption(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            ReleaseCapture();
            SendMessage(window.Handle, SystemCommand, new IntPtr(MoveFromCaption), IntPtr.Zero);
        }

        #region 原生拖曳訊息
        protected override void WndProc(ref Message message)
        {
            if (message.Msg == Moving && !syncingFromMain)
            {
                var proposed = Marshal.PtrToStructure<NativeRectangle>(message.LParam);
                var bounds = Rectangle.FromLTRB(proposed.Left, proposed.Top, proposed.Right, proposed.Bottom);
                bounds = main == null
                    ? WindowLayout.ClampPosition(bounds, Screen.FromPoint(Cursor.Position).WorkingArea)
                    : ApplySnapToDrag(bounds);
                Marshal.StructureToPtr(new NativeRectangle
                {
                    Left = bounds.Left, Top = bounds.Top, Right = bounds.Right, Bottom = bounds.Bottom
                }, message.LParam, false);
                message.Result = new IntPtr(1);
                return;
            }

            if (main != null && message.Msg == EnterSizeMove)
                BeginDrag();

            base.WndProc(ref message);

            if (main != null && message.Msg == ExitSizeMove && dragging)
                FinishDrag();
        }

        private void BeginDrag()
        {
            dragging = true;
            dragStartLocation = window.Location;
            lastDragLocation = null;
            dragStartEdge = dockedEdge;
        }

        private Rectangle ApplySnapToDrag(Rectangle bounds)
        {
            if (!dragging)
                BeginDrag();
            if (main.IsDisposed || !main.Visible || main.WindowState != FormWindowState.Normal)
                dockedEdge = DockedEdge.None;
            else
                dockedEdge = WindowLayout.SnapToMain(main.Bounds, ref bounds, dockedEdge);

            lastDragLocation = bounds.Location;
            return bounds;
        }

        private void FinishDrag()
        {
            dragging = false;
            // 按 Esc 取消拖曳時，Windows 會把視窗移回開始的位置。
            if (window.Location == dragStartLocation && lastDragLocation != window.Location)
                dockedEdge = dragStartEdge;

            if (dockedEdge != DockedEdge.None)
                dockedOffset = window.Location - (Size)main.Location;
            SyncFromMain();
            if (rememberPlacement)
                IniSettings.SaveFollowerPlacement(window, dockedEdge, dockedOffset);
        }
        #endregion

        #region 跟隨主視窗與還原位置
        private void OnLayoutChanged(object sender, EventArgs args) => SyncFromMain();

        private void OnSizeChanged(object sender, EventArgs args)
        {
            if (!CanSyncFromMain())
                return;

            // 尺寸變更只重新貼合接觸的軸，沿邊偏移不變。
            var bounds = new Rectangle(main.Location + (Size)dockedOffset, window.Size);
            Point location = WindowLayout.AlignContactEdges(main.Bounds, bounds, dockedEdge);
            dockedOffset = location - (Size)main.Location;
            SyncFromMain();
        }

        private bool CanSyncFromMain() =>
            dockedEdge != DockedEdge.None && !syncingFromMain && !dragging &&
            !main.IsDisposed && main.Visible && main.WindowState == FormWindowState.Normal &&
            !window.IsDisposed && !window.Disposing && window.WindowState == FormWindowState.Normal && window.Visible;

        private void SyncFromMain()
        {
            if (!CanSyncFromMain())
                return;

            Point location = main.Location + (Size)dockedOffset;
            if (window.Location == location)
                return;

            syncingFromMain = true;
            try { window.Location = location; }
            finally { syncingFromMain = false; }
        }

        private void RestorePlacement(DockedEdge defaultEdge)
        {
            dockedEdge = IniSettings.ReadFollowerEdge(window, defaultEdge);
            if (dockedEdge != DockedEdge.None)
            {
                IniSettings.TryReadDockedOffset(window, out dockedOffset);
                return;
            }

            if (IniSettings.TryReadDetachedLocation(window, out Point location))
            {
                if (HasVisibleTitleBar(location))
                {
                    window.Location = location;
                    return;
                }
            }

            dockedEdge = defaultEdge;
        }

        private void PlaceBeforeFirstShow()
        {
            if (dockedEdge == DockedEdge.None)
                return;

            Rectangle mainBounds = main.WindowState == FormWindowState.Normal ? main.Bounds : main.RestoreBounds;
            Rectangle bounds = new Rectangle(mainBounds.Location + (Size)dockedOffset, window.Size);
            Point location = WindowLayout.AlignContactEdges(mainBounds, bounds, dockedEdge);
            // 初次開啟時保留可拖曳的標題列，避免整個附屬視窗出現在桌面外。
            if (!HasVisibleTitleBar(location))
            {
                dockedEdge = DockedEdge.None;
                location = WindowLayout.ClampPosition(new Rectangle(location, window.Size),
                    Screen.FromControl(main).WorkingArea).Location;
            }
            window.Location = location;
            dockedOffset = location - (Size)mainBounds.Location;
        }

        private bool HasVisibleTitleBar(Point location)
        {
            var caption = new Rectangle(location, new Size(window.Width, 30));
            foreach (Screen screen in Screen.AllScreens)
            {
                if (screen.WorkingArea.IntersectsWith(caption))
                    return true;
            }
            return false;
        }
        #endregion

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        private struct NativeRectangle
        {
            public int Left, Top, Right, Bottom;
        }
    }
}
