using System;
using System.Windows.Forms;

namespace MapleMacro
{
    public partial class frmReleaseNotes : Form
    {
        public frmReleaseNotes(MainForm owner, string notes)
        {
            InitializeComponent();
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            WindowSnap.AttachFollower(this, owner, DockedEdge.Left, rememberPlacement: false, panelTitleBar, labCaption);
            richTextBox1.Text = notes + Environment.NewLine + Environment.NewLine;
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

        private void btnMinimum_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
    }
}

