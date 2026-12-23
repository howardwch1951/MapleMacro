using System;
using System.Drawing;
using System.Windows.Forms;

namespace MapleMacro
{
    public partial class frmScriptEditor
    {
        private const int TargetBoundsCacheMilliseconds = 200;
        // 鍵盤掛鉤執行緒會讀取這個狀態，判斷是否接受設定座標熱鍵。
        private volatile bool capturingCoordinates;
        private frmCoordinateHint coordinateHint;
        private Timer coordinateHintTimer;
        private Rectangle cachedTargetBounds;
        private long cachedTargetBoundsTick;

        internal bool IsCapturingCoordinates => capturingCoordinates;

        private void btnStartPointCapture_Click(object sender, EventArgs e)
        {
            if (capturingCoordinates)
                StopCoordinateCapture();
            else
                StartCoordinateCapture();
        }

        private void StartCoordinateCapture()
        {
            if (capturingCoordinates || IsScriptRun || mainForm.IsExecutionLocked || selectingWindow || !mouseCard.Enabled)
                return;
            if (!mainForm.GlobalHotKeysAvailable)
            {
                AppPrompt.Show(this, "全域熱鍵未啟用，無法使用設定座標快捷鍵。請以系統管理員身分重新啟動 MapleMacro。",
                    "座標設定", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            capturingCoordinates = true;
            cachedTargetBoundsTick = 0;
            btnStartPointCapture.Text = "結束設定";
            coordinateHint = new frmCoordinateHint();
            if (coordinateHintTimer == null)
            {
                coordinateHintTimer = new Timer(components) { Interval = 30 };
                coordinateHintTimer.Tick += (sender, args) => UpdateCoordinateHint();
            }
            UpdateCoordinateHint();
            coordinateHint.Show();
            coordinateHintTimer.Start();
        }

        internal void StopCoordinateCapture()
        {
            if (!capturingCoordinates)
                return;

            capturingCoordinates = false;
            coordinateHintTimer?.Stop();
            coordinateHint?.Dispose();
            coordinateHint = null;
            if (!IsDisposed && !Disposing)
                btnStartPointCapture.Text = "開始設定";
        }

        private bool CoordinateModeForCapture() => EditingMouseCoordinateMode ?? UseWindowCoordinatesForDraft();

        private void UpdateCoordinateHint()
        {
            if (coordinateHint == null || coordinateHint.IsDisposed)
                return;

            Point cursor = MouseInput.CurrentPosition();
            bool relative = CoordinateModeForCapture();
            string mode = relative ? "視窗內座標" : "螢幕座標";
            bool resolved = TryResolveHintCoordinate(cursor, relative, out Point point);
            string position = resolved ? $"{mode}　X: {point.X}　Y: {point.Y}" : $"{mode}　請將滑鼠移到鎖定的視窗內";
            coordinateHint.UpdateHint(position, !resolved, $"按 {CoordinateHotKey} 設定座標", "按 Esc 結束設定");
            coordinateHint.Follow(cursor);
        }

        // 提示每 30 毫秒更新一次，視窗範圍改為短暫快取，避免頻繁查詢目標視窗。
        private bool TryResolveHintCoordinate(Point cursor, bool relative, out Point point)
        {
            point = cursor;
            if (!relative)
                return true;
            if (!HasTargetWindow())
                return false;

            long now = Environment.TickCount64;
            if (cachedTargetBoundsTick == 0 || now - cachedTargetBoundsTick > TargetBoundsCacheMilliseconds)
            {
                try
                {
                    cachedTargetBounds = GetTargetBounds();
                    cachedTargetBoundsTick = now;
                }
                catch (InvalidOperationException)
                {
                    return false;
                }
            }

            if (!cachedTargetBounds.Contains(cursor))
                return false;
            point.Offset(-cachedTargetBounds.Left, -cachedTargetBounds.Top);
            return true;
        }

        /// <summary>
        /// 由設定座標熱鍵呼叫。座標有效時填入並結束設定；滑鼠不在鎖定視窗內時繼續設定。
        /// </summary>
        internal void CaptureCoordinates(Point position)
        {
            if (!capturingCoordinates || mainForm.IsExecutionLocked || selectingWindow || IsDisposed)
                return;

            try
            {
                if (!TryResolveCoordinate(position, CoordinateModeForCapture(), out Point point))
                    return;
                UpdateCoordinateFields(point);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                return;
            }
            StopCoordinateCapture();
        }
    }
}
