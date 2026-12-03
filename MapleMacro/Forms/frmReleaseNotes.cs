using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MapleMacro
{
    public partial class frmReleaseNotes : Form
    {
        public frmReleaseNotes(Form pfrm, string pNote)
        {
            InitializeComponent();
            WindowSnap.Attach(this);
            labCaption.MouseDown += panelTitleBar_MouseDown;
            this.FormBorderStyle = FormBorderStyle.None;
            richTextBox1.Text = pNote + Environment.NewLine + Environment.NewLine; 
            StartPosition = FormStartPosition.Manual;
            Location = new Point(pfrm.Location.X + pfrm.Width + 10, pfrm.Location.Y);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.CloseReason == CloseReason.UserClosing && Owner is MainForm main && main.IsExecutionLocked)
                e.Cancel = true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #region 拖曳視窗
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        private void panelTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }
        #endregion

        private void btnMinimum_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
    }
}

