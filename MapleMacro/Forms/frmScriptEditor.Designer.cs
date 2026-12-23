namespace MapleMacro
{
    partial class frmScriptEditor
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmScriptEditor));
            dgvCommand = new MapleMacro.CommandGridView();
            btnAddText = new System.Windows.Forms.Button();
            txtKeyinText = new System.Windows.Forms.TextBox();
            label13 = new System.Windows.Forms.Label();
            btnAddMouse = new System.Windows.Forms.Button();
            txtPointY = new System.Windows.Forms.TextBox();
            txtPointX = new System.Windows.Forms.TextBox();
            cmbMouseType = new System.Windows.Forms.ComboBox();
            label9 = new System.Windows.Forms.Label();
            label6 = new System.Windows.Forms.Label();
            txtSetPoint = new System.Windows.Forms.TextBox();
            btnRemove = new System.Windows.Forms.Button();
            btnEditCommand = new System.Windows.Forms.Button();
            btnCancelEdit = new System.Windows.Forms.Button();
            btnCopyCommand = new System.Windows.Forms.Button();
            btnStartPointCapture = new System.Windows.Forms.Button();
            btnMoveDown = new System.Windows.Forms.Button();
            btnMoveUp = new System.Windows.Forms.Button();
            btnAddKey = new System.Windows.Forms.Button();
            cmbKeyType = new System.Windows.Forms.ComboBox();
            labSleepSeconds = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            btnAddSleepTime = new System.Windows.Forms.Button();
            label3 = new System.Windows.Forms.Label();
            label11 = new System.Windows.Forms.Label();
            txtSleepHours = new System.Windows.Forms.TextBox();
            txtSleepMilliseconds = new System.Windows.Forms.TextBox();
            txtSleepMinutes = new System.Windows.Forms.TextBox();
            txtSleepSeconds = new System.Windows.Forms.TextBox();
            panelTitleBar = new System.Windows.Forms.Panel();
            labCaption = new System.Windows.Forms.Label();
            btnClose = new System.Windows.Forms.Button();
            panelMain = new System.Windows.Forms.Panel();
            editorColumns = new System.Windows.Forms.TableLayoutPanel();
            panelAddCommand = new System.Windows.Forms.Panel();
            commandEditor = new System.Windows.Forms.TableLayoutPanel();
            targetWindowCard = new System.Windows.Forms.TableLayoutPanel();
            targetWindowCardHeading = new System.Windows.Forms.Label();
            enableWindowLockRow = new System.Windows.Forms.FlowLayoutPanel();
            chbLockWindow = new System.Windows.Forms.CheckBox();
            panelLock = new System.Windows.Forms.Panel();
            lockOptions = new System.Windows.Forms.FlowLayoutPanel();
            chooseWindowRow = new System.Windows.Forms.FlowLayoutPanel();
            btnLock = new System.Windows.Forms.Button();
            txtWindowName = new System.Windows.Forms.TextBox();
            stopWithWindowRow = new System.Windows.Forms.FlowLayoutPanel();
            chbStop = new System.Windows.Forms.CheckBox();
            chbBringTargetForward = new System.Windows.Forms.CheckBox();
            mouseCard = new System.Windows.Forms.TableLayoutPanel();
            mouseCardHeading = new System.Windows.Forms.Label();
            mouseCommandRow = new System.Windows.Forms.FlowLayoutPanel();
            coordinateHotKeyRow = new System.Windows.Forms.FlowLayoutPanel();
            relativeCoordinatesRow = new System.Windows.Forms.FlowLayoutPanel();
            chbLockPoint = new System.Windows.Forms.CheckBox();
            keyboardCard = new System.Windows.Forms.TableLayoutPanel();
            keyboardCardHeading = new System.Windows.Forms.Label();
            keyCommandRow = new System.Windows.Forms.FlowLayoutPanel();
            txtKeyCommand = new System.Windows.Forms.TextBox();
            textCard = new System.Windows.Forms.TableLayoutPanel();
            textCardHeading = new System.Windows.Forms.Label();
            textCommandRow = new System.Windows.Forms.FlowLayoutPanel();
            waitCard = new System.Windows.Forms.TableLayoutPanel();
            waitCardHeading = new System.Windows.Forms.Label();
            waitTimeRow = new System.Windows.Forms.FlowLayoutPanel();
            waitActionsRow = new System.Windows.Forms.FlowLayoutPanel();
            commandList = new System.Windows.Forms.TableLayoutPanel();
            commandListHeading = new System.Windows.Forms.Label();
            scriptFileRow = new System.Windows.Forms.FlowLayoutPanel();
            label16 = new System.Windows.Forms.Label();
            txtScriptFileName = new System.Windows.Forms.TextBox();
            commandButtonsRow = new System.Windows.Forms.FlowLayoutPanel();
            tmrFindWindow = new System.Windows.Forms.Timer(components);
            colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colFunction = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colInfo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colCommand = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colIsLockPoint = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvCommand).BeginInit();
            panelTitleBar.SuspendLayout();
            panelMain.SuspendLayout();
            editorColumns.SuspendLayout();
            panelAddCommand.SuspendLayout();
            commandEditor.SuspendLayout();
            targetWindowCard.SuspendLayout();
            enableWindowLockRow.SuspendLayout();
            panelLock.SuspendLayout();
            lockOptions.SuspendLayout();
            chooseWindowRow.SuspendLayout();
            stopWithWindowRow.SuspendLayout();
            mouseCard.SuspendLayout();
            mouseCommandRow.SuspendLayout();
            coordinateHotKeyRow.SuspendLayout();
            relativeCoordinatesRow.SuspendLayout();
            keyboardCard.SuspendLayout();
            keyCommandRow.SuspendLayout();
            textCard.SuspendLayout();
            textCommandRow.SuspendLayout();
            waitCard.SuspendLayout();
            waitTimeRow.SuspendLayout();
            waitActionsRow.SuspendLayout();
            commandList.SuspendLayout();
            scriptFileRow.SuspendLayout();
            commandButtonsRow.SuspendLayout();
            SuspendLayout();
            // 
            // dgvCommand
            // 
            dgvCommand.AllowUserToAddRows = false;
            dgvCommand.AllowUserToDeleteRows = false;
            dgvCommand.AllowUserToResizeColumns = false;
            dgvCommand.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
            dgvCommand.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvCommand.BackgroundColor = System.Drawing.Color.White;
            dgvCommand.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvCommand.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCommand.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(18, 34, 57);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft JhengHei UI", 11F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(18, 34, 57);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvCommand.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvCommand.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCommand.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colType, colFunction, colInfo, colNote, colCommand, colIsLockPoint });
            dgvCommand.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvCommand.EnableHeadersVisualStyles = false;
            dgvCommand.GridColor = System.Drawing.Color.FromArgb(220, 230, 242);
            dgvCommand.Location = new System.Drawing.Point(12, 103);
            dgvCommand.MultiSelect = true;
            dgvCommand.Name = "dgvCommand";
            dgvCommand.RowHeadersVisible = false;
            dgvCommand.RowHeadersWidth = 51;
            dgvCommand.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(27, 89, 198);
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dgvCommand.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvCommand.RowTemplate.Height = 26;
            dgvCommand.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvCommand.Size = new System.Drawing.Size(434, 466);
            dgvCommand.TabIndex = 43;
            // 
            // btnAddText
            // 
            btnAddText.Anchor = System.Windows.Forms.AnchorStyles.Left;
            btnAddText.AutoSize = true;
            btnAddText.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnAddText.MinimumSize = new System.Drawing.Size(58, 30);
            btnAddText.BackColor = System.Drawing.Color.FromArgb(27, 89, 198);
            btnAddText.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAddText.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 230, 242);
            btnAddText.FlatAppearance.BorderSize = 0;
            btnAddText.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAddText.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            btnAddText.ForeColor = System.Drawing.Color.White;
            btnAddText.Location = new System.Drawing.Point(218, 3);
            btnAddText.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
            btnAddText.Name = "btnAddText";
            btnAddText.Size = new System.Drawing.Size(58, 30);
            btnAddText.TabIndex = 1;
            btnAddText.Text = "加入";
            btnAddText.UseVisualStyleBackColor = false;
            btnAddText.Click += btnAddText_Click;
            // 
            // txtKeyinText
            // 
            txtKeyinText.Anchor = System.Windows.Forms.AnchorStyles.Left;
            txtKeyinText.BackColor = System.Drawing.Color.White;
            txtKeyinText.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtKeyinText.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            txtKeyinText.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            txtKeyinText.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            txtKeyinText.Location = new System.Drawing.Point(3, 6);
            txtKeyinText.Name = "txtKeyinText";
            txtKeyinText.Size = new System.Drawing.Size(205, 24);
            txtKeyinText.TabIndex = 0;
            // 
            // label13
            // 
            label13.Anchor = System.Windows.Forms.AnchorStyles.Left;
            label13.AutoSize = true;
            label13.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            label13.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            label13.Location = new System.Drawing.Point(73, 8);
            label13.Name = "label13";
            label13.Size = new System.Drawing.Size(31, 18);
            label13.TabIndex = 1;
            label13.Text = "X：";
            // 
            // btnAddMouse
            // 
            btnAddMouse.Anchor = System.Windows.Forms.AnchorStyles.Left;
            btnAddMouse.AutoSize = true;
            btnAddMouse.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnAddMouse.MinimumSize = new System.Drawing.Size(58, 28);
            btnAddMouse.BackColor = System.Drawing.Color.FromArgb(27, 89, 198);
            btnAddMouse.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAddMouse.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 230, 242);
            btnAddMouse.FlatAppearance.BorderSize = 0;
            btnAddMouse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAddMouse.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            btnAddMouse.ForeColor = System.Drawing.Color.White;
            btnAddMouse.Location = new System.Drawing.Point(238, 3);
            btnAddMouse.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
            btnAddMouse.Name = "btnAddMouse";
            btnAddMouse.Size = new System.Drawing.Size(52, 28);
            btnAddMouse.TabIndex = 5;
            btnAddMouse.Text = "加入";
            btnAddMouse.UseVisualStyleBackColor = false;
            btnAddMouse.Click += btnAddMouse_Click;
            // 
            // txtPointY
            // 
            txtPointY.Anchor = System.Windows.Forms.AnchorStyles.Left;
            txtPointY.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
            txtPointY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtPointY.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            txtPointY.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            txtPointY.Location = new System.Drawing.Point(190, 5);
            txtPointY.Name = "txtPointY";
            txtPointY.ReadOnly = true;
            txtPointY.Size = new System.Drawing.Size(38, 24);
            txtPointY.TabIndex = 4;
            txtPointY.TabStop = false;
            // 
            // txtPointX
            // 
            txtPointX.Anchor = System.Windows.Forms.AnchorStyles.Left;
            txtPointX.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
            txtPointX.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtPointX.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            txtPointX.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            txtPointX.Location = new System.Drawing.Point(110, 5);
            txtPointX.Name = "txtPointX";
            txtPointX.ReadOnly = true;
            txtPointX.Size = new System.Drawing.Size(38, 24);
            txtPointX.TabIndex = 2;
            txtPointX.TabStop = false;
            // 
            // cmbMouseType
            // 
            cmbMouseType.Anchor = System.Windows.Forms.AnchorStyles.Left;
            cmbMouseType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbMouseType.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            cmbMouseType.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            cmbMouseType.FormattingEnabled = true;
            cmbMouseType.Items.AddRange(new object[] { "左鍵", "右鍵" });
            cmbMouseType.Location = new System.Drawing.Point(3, 4);
            cmbMouseType.Name = "cmbMouseType";
            cmbMouseType.Size = new System.Drawing.Size(64, 25);
            cmbMouseType.TabIndex = 0;
            cmbMouseType.Tag = "";
            // 
            // label9
            // 
            label9.Anchor = System.Windows.Forms.AnchorStyles.Left;
            label9.AutoSize = true;
            label9.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            label9.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            label9.Location = new System.Drawing.Point(154, 8);
            label9.Name = "label9";
            label9.Size = new System.Drawing.Size(30, 18);
            label9.TabIndex = 3;
            label9.Text = "Y：";
            // 
            // label6
            // 
            label6.Anchor = System.Windows.Forms.AnchorStyles.Left;
            label6.AutoSize = true;
            label6.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            label6.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            label6.Location = new System.Drawing.Point(3, 6);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(64, 18);
            label6.TabIndex = 0;
            label6.Text = "設定座標";
            // 
            // txtSetPoint
            // 
            txtSetPoint.Anchor = System.Windows.Forms.AnchorStyles.Left;
            txtSetPoint.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
            txtSetPoint.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtSetPoint.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            txtSetPoint.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            txtSetPoint.ImeMode = System.Windows.Forms.ImeMode.Disable;
            txtSetPoint.Location = new System.Drawing.Point(73, 3);
            txtSetPoint.MaxLength = 5;
            txtSetPoint.Name = "txtSetPoint";
            txtSetPoint.ReadOnly = true;
            txtSetPoint.ShortcutsEnabled = false;
            txtSetPoint.Size = new System.Drawing.Size(63, 24);
            txtSetPoint.TabIndex = 1;
            txtSetPoint.Text = "F9";
            txtSetPoint.Enter += txtControl_Enter;
            txtSetPoint.KeyDown += txtControl_KeyDown;
            txtSetPoint.KeyPress += txtControl_KeyPress;
            txtSetPoint.Leave += txtControl_Leave;
            txtSetPoint.PreviewKeyDown += txtControl_PreviewKeyDown;
            //
            // btnStartPointCapture
            //
            btnStartPointCapture.AccessibleName = "開始設定座標";
            btnStartPointCapture.Anchor = System.Windows.Forms.AnchorStyles.Left;
            btnStartPointCapture.AutoSize = true;
            btnStartPointCapture.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnStartPointCapture.BackColor = System.Drawing.Color.FromArgb(27, 89, 198);
            btnStartPointCapture.Cursor = System.Windows.Forms.Cursors.Hand;
            btnStartPointCapture.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 230, 242);
            btnStartPointCapture.FlatAppearance.BorderSize = 0;
            btnStartPointCapture.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnStartPointCapture.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            btnStartPointCapture.ForeColor = System.Drawing.Color.White;
            btnStartPointCapture.Location = new System.Drawing.Point(146, 0);
            btnStartPointCapture.Margin = new System.Windows.Forms.Padding(7, 0, 3, 0);
            btnStartPointCapture.MinimumSize = new System.Drawing.Size(76, 28);
            btnStartPointCapture.Name = "btnStartPointCapture";
            btnStartPointCapture.Size = new System.Drawing.Size(76, 28);
            btnStartPointCapture.TabIndex = 2;
            btnStartPointCapture.Text = "開始設定";
            btnStartPointCapture.UseVisualStyleBackColor = false;
            btnStartPointCapture.Click += btnStartPointCapture_Click;
            // 
            // btnRemove
            // 
            btnRemove.AccessibleName = "刪除指令";
            btnRemove.Anchor = System.Windows.Forms.AnchorStyles.Left;
            btnRemove.BackColor = System.Drawing.Color.White;
            btnRemove.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRemove.Enabled = false;
            btnRemove.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 230, 242);
            btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRemove.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            btnRemove.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            btnRemove.Location = new System.Drawing.Point(143, 3);
            btnRemove.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new System.Drawing.Size(60, 30);
            btnRemove.TabIndex = 3;
            btnRemove.Text = "刪除";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;
            //
            // btnEditCommand
            //
            btnEditCommand.AccessibleName = "編輯選取指令";
            btnEditCommand.Anchor = System.Windows.Forms.AnchorStyles.Left;
            btnEditCommand.AutoSize = true;
            btnEditCommand.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnEditCommand.BackColor = System.Drawing.Color.White;
            btnEditCommand.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEditCommand.Enabled = false;
            btnEditCommand.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 230, 242);
            btnEditCommand.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEditCommand.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            btnEditCommand.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            btnEditCommand.Location = new System.Drawing.Point(213, 3);
            btnEditCommand.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
            btnEditCommand.MinimumSize = new System.Drawing.Size(60, 30);
            btnEditCommand.Name = "btnEditCommand";
            btnEditCommand.Size = new System.Drawing.Size(60, 30);
            btnEditCommand.TabIndex = 4;
            btnEditCommand.Text = "編輯";
            btnEditCommand.UseVisualStyleBackColor = false;
            btnEditCommand.Click += btnEditCommand_Click;
            //
            // btnCopyCommand
            //
            btnCopyCommand.AccessibleName = "複製選取指令";
            btnCopyCommand.Anchor = System.Windows.Forms.AnchorStyles.Left;
            btnCopyCommand.AutoSize = true;
            btnCopyCommand.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnCopyCommand.BackColor = System.Drawing.Color.White;
            btnCopyCommand.Cursor = System.Windows.Forms.Cursors.Hand;
            btnCopyCommand.Enabled = false;
            btnCopyCommand.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 230, 242);
            btnCopyCommand.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCopyCommand.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            btnCopyCommand.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            btnCopyCommand.Location = new System.Drawing.Point(283, 3);
            btnCopyCommand.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
            btnCopyCommand.MinimumSize = new System.Drawing.Size(60, 30);
            btnCopyCommand.Name = "btnCopyCommand";
            btnCopyCommand.Size = new System.Drawing.Size(60, 30);
            btnCopyCommand.TabIndex = 5;
            btnCopyCommand.Text = "複製";
            btnCopyCommand.UseVisualStyleBackColor = false;
            btnCopyCommand.Click += btnCopyCommand_Click;
            //
            // btnCancelEdit
            //
            btnCancelEdit.AccessibleName = "取消編輯";
            btnCancelEdit.Anchor = System.Windows.Forms.AnchorStyles.Left;
            btnCancelEdit.AutoSize = true;
            btnCancelEdit.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnCancelEdit.BackColor = System.Drawing.Color.White;
            btnCancelEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            btnCancelEdit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 230, 242);
            btnCancelEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCancelEdit.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            btnCancelEdit.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            btnCancelEdit.Location = new System.Drawing.Point(353, 3);
            btnCancelEdit.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
            btnCancelEdit.MinimumSize = new System.Drawing.Size(60, 30);
            btnCancelEdit.Name = "btnCancelEdit";
            btnCancelEdit.Size = new System.Drawing.Size(80, 30);
            btnCancelEdit.TabIndex = 6;
            btnCancelEdit.Text = "取消編輯";
            btnCancelEdit.UseVisualStyleBackColor = false;
            btnCancelEdit.Visible = false;
            btnCancelEdit.Click += btnCancelEdit_Click;
            // 
            // btnMoveDown
            // 
            btnMoveDown.Anchor = System.Windows.Forms.AnchorStyles.Left;
            btnMoveDown.BackColor = System.Drawing.Color.White;
            btnMoveDown.Cursor = System.Windows.Forms.Cursors.Hand;
            btnMoveDown.Enabled = false;
            btnMoveDown.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 230, 242);
            btnMoveDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMoveDown.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            btnMoveDown.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            btnMoveDown.Location = new System.Drawing.Point(73, 3);
            btnMoveDown.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
            btnMoveDown.Name = "btnMoveDown";
            btnMoveDown.Size = new System.Drawing.Size(60, 30);
            btnMoveDown.TabIndex = 1;
            btnMoveDown.Text = "下移";
            btnMoveDown.UseVisualStyleBackColor = false;
            btnMoveDown.Click += btnMoveDown_Click;
            // 
            // btnMoveUp
            // 
            btnMoveUp.Anchor = System.Windows.Forms.AnchorStyles.Left;
            btnMoveUp.BackColor = System.Drawing.Color.White;
            btnMoveUp.Cursor = System.Windows.Forms.Cursors.Hand;
            btnMoveUp.Enabled = false;
            btnMoveUp.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 230, 242);
            btnMoveUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMoveUp.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            btnMoveUp.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            btnMoveUp.Location = new System.Drawing.Point(3, 3);
            btnMoveUp.Name = "btnMoveUp";
            btnMoveUp.Size = new System.Drawing.Size(60, 30);
            btnMoveUp.TabIndex = 0;
            btnMoveUp.Text = "上移";
            btnMoveUp.UseVisualStyleBackColor = false;
            btnMoveUp.Click += btnMoveUp_Click;
            // 
            // btnAddKey
            // 
            btnAddKey.Anchor = System.Windows.Forms.AnchorStyles.Left;
            btnAddKey.AutoSize = true;
            btnAddKey.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnAddKey.MinimumSize = new System.Drawing.Size(58, 30);
            btnAddKey.BackColor = System.Drawing.Color.FromArgb(27, 89, 198);
            btnAddKey.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAddKey.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 230, 242);
            btnAddKey.FlatAppearance.BorderSize = 0;
            btnAddKey.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAddKey.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            btnAddKey.ForeColor = System.Drawing.Color.White;
            btnAddKey.Location = new System.Drawing.Point(233, 3);
            btnAddKey.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
            btnAddKey.Name = "btnAddKey";
            btnAddKey.Size = new System.Drawing.Size(58, 30);
            btnAddKey.TabIndex = 2;
            btnAddKey.Text = "加入";
            btnAddKey.UseVisualStyleBackColor = false;
            btnAddKey.Click += btnAddKey_Click;
            // 
            // cmbKeyType
            // 
            cmbKeyType.Anchor = System.Windows.Forms.AnchorStyles.Left;
            cmbKeyType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbKeyType.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            cmbKeyType.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            cmbKeyType.FormattingEnabled = true;
            cmbKeyType.Items.AddRange(new object[] { "按鍵", "按下", "彈起" });
            cmbKeyType.Location = new System.Drawing.Point(3, 5);
            cmbKeyType.Name = "cmbKeyType";
            cmbKeyType.Size = new System.Drawing.Size(88, 25);
            cmbKeyType.TabIndex = 0;
            cmbKeyType.Tag = "";
            cmbKeyType.TextChanged += cmbKeyType_SelectedIndexChanged;
            // 
            // labSleepSeconds
            // 
            labSleepSeconds.Anchor = System.Windows.Forms.AnchorStyles.Left;
            labSleepSeconds.AutoSize = true;
            labSleepSeconds.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            labSleepSeconds.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            labSleepSeconds.Location = new System.Drawing.Point(3, 9);
            labSleepSeconds.Name = "labSleepSeconds";
            labSleepSeconds.Size = new System.Drawing.Size(74, 18);
            labSleepSeconds.TabIndex = 0;
            labSleepSeconds.Text = "(總共 0 秒)";
            // 
            // label2
            // 
            label2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            label2.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            label2.Location = new System.Drawing.Point(176, 6);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(22, 18);
            label2.TabIndex = 5;
            label2.Text = "秒";
            // 
            // label4
            // 
            label4.Anchor = System.Windows.Forms.AnchorStyles.Left;
            label4.AutoSize = true;
            label4.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            label4.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            label4.Location = new System.Drawing.Point(44, 6);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(22, 18);
            label4.TabIndex = 1;
            label4.Text = "時";
            // 
            // btnAddSleepTime
            // 
            btnAddSleepTime.Anchor = System.Windows.Forms.AnchorStyles.Left;
            btnAddSleepTime.AutoSize = true;
            btnAddSleepTime.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnAddSleepTime.MinimumSize = new System.Drawing.Size(58, 30);
            btnAddSleepTime.BackColor = System.Drawing.Color.FromArgb(27, 89, 198);
            btnAddSleepTime.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAddSleepTime.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 230, 242);
            btnAddSleepTime.FlatAppearance.BorderSize = 0;
            btnAddSleepTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAddSleepTime.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            btnAddSleepTime.ForeColor = System.Drawing.Color.White;
            btnAddSleepTime.Location = new System.Drawing.Point(87, 3);
            btnAddSleepTime.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
            btnAddSleepTime.Name = "btnAddSleepTime";
            btnAddSleepTime.Size = new System.Drawing.Size(58, 30);
            btnAddSleepTime.TabIndex = 1;
            btnAddSleepTime.Text = " 加入";
            btnAddSleepTime.UseVisualStyleBackColor = false;
            btnAddSleepTime.Click += btnAddSleepTime_Click;
            // 
            // label3
            // 
            label3.Anchor = System.Windows.Forms.AnchorStyles.Left;
            label3.AutoSize = true;
            label3.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            label3.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            label3.Location = new System.Drawing.Point(110, 6);
            label3.Margin = new System.Windows.Forms.Padding(0);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(22, 18);
            label3.TabIndex = 3;
            label3.Text = "分";
            // 
            // label11
            // 
            label11.Anchor = System.Windows.Forms.AnchorStyles.Left;
            label11.AutoSize = true;
            label11.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            label11.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            label11.Location = new System.Drawing.Point(245, 6);
            label11.Name = "label11";
            label11.Size = new System.Drawing.Size(36, 18);
            label11.TabIndex = 7;
            label11.Text = "毫秒";
            // 
            // txtSleepHours
            // 
            txtSleepHours.Anchor = System.Windows.Forms.AnchorStyles.Left;
            txtSleepHours.BackColor = System.Drawing.Color.White;
            txtSleepHours.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtSleepHours.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            txtSleepHours.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            txtSleepHours.ImeMode = System.Windows.Forms.ImeMode.Disable;
            txtSleepHours.Location = new System.Drawing.Point(3, 3);
            txtSleepHours.MaxLength = 4;
            txtSleepHours.Name = "txtSleepHours";
            txtSleepHours.Size = new System.Drawing.Size(35, 24);
            txtSleepHours.TabIndex = 0;
            txtSleepHours.Text = "0";
            txtSleepHours.TextChanged += TextBoxOnlyNumber_TextChanged;
            txtSleepHours.KeyPress += TextBoxOnlyNumber_KeyPress;
            // 
            // txtSleepMilliseconds
            // 
            txtSleepMilliseconds.Anchor = System.Windows.Forms.AnchorStyles.Left;
            txtSleepMilliseconds.BackColor = System.Drawing.Color.White;
            txtSleepMilliseconds.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtSleepMilliseconds.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            txtSleepMilliseconds.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            txtSleepMilliseconds.ImeMode = System.Windows.Forms.ImeMode.Disable;
            txtSleepMilliseconds.Location = new System.Drawing.Point(204, 3);
            txtSleepMilliseconds.MaxLength = 4;
            txtSleepMilliseconds.Name = "txtSleepMilliseconds";
            txtSleepMilliseconds.Size = new System.Drawing.Size(35, 24);
            txtSleepMilliseconds.TabIndex = 6;
            txtSleepMilliseconds.Text = "0";
            txtSleepMilliseconds.TextChanged += TextBoxOnlyNumber_TextChanged;
            txtSleepMilliseconds.KeyPress += TextBoxOnlyNumber_KeyPress;
            // 
            // txtSleepMinutes
            // 
            txtSleepMinutes.Anchor = System.Windows.Forms.AnchorStyles.Left;
            txtSleepMinutes.BackColor = System.Drawing.Color.White;
            txtSleepMinutes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtSleepMinutes.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            txtSleepMinutes.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            txtSleepMinutes.ImeMode = System.Windows.Forms.ImeMode.Disable;
            txtSleepMinutes.Location = new System.Drawing.Point(72, 3);
            txtSleepMinutes.MaxLength = 4;
            txtSleepMinutes.Name = "txtSleepMinutes";
            txtSleepMinutes.Size = new System.Drawing.Size(35, 24);
            txtSleepMinutes.TabIndex = 2;
            txtSleepMinutes.Text = "0";
            txtSleepMinutes.TextChanged += TextBoxOnlyNumber_TextChanged;
            txtSleepMinutes.KeyPress += TextBoxOnlyNumber_KeyPress;
            // 
            // txtSleepSeconds
            // 
            txtSleepSeconds.Anchor = System.Windows.Forms.AnchorStyles.Left;
            txtSleepSeconds.BackColor = System.Drawing.Color.White;
            txtSleepSeconds.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtSleepSeconds.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            txtSleepSeconds.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            txtSleepSeconds.ImeMode = System.Windows.Forms.ImeMode.Disable;
            txtSleepSeconds.Location = new System.Drawing.Point(135, 3);
            txtSleepSeconds.MaxLength = 4;
            txtSleepSeconds.Name = "txtSleepSeconds";
            txtSleepSeconds.Size = new System.Drawing.Size(35, 24);
            txtSleepSeconds.TabIndex = 4;
            txtSleepSeconds.Text = "0";
            txtSleepSeconds.TextChanged += TextBoxOnlyNumber_TextChanged;
            txtSleepSeconds.KeyPress += TextBoxOnlyNumber_KeyPress;
            // 
            // panelTitleBar
            // 
            panelTitleBar.BackColor = System.Drawing.Color.FromArgb(18, 34, 57);
            panelTitleBar.Controls.Add(labCaption);
            panelTitleBar.Controls.Add(btnClose);
            panelTitleBar.Dock = System.Windows.Forms.DockStyle.Top;
            panelTitleBar.Location = new System.Drawing.Point(0, 0);
            panelTitleBar.Margin = new System.Windows.Forms.Padding(0);
            panelTitleBar.Name = "panelTitleBar";
            panelTitleBar.Size = new System.Drawing.Size(850, 36);
            panelTitleBar.TabIndex = 45;
            // 
            // labCaption
            // 
            labCaption.AutoSize = true;
            labCaption.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14F, System.Drawing.FontStyle.Bold);
            labCaption.ForeColor = System.Drawing.Color.White;
            labCaption.Location = new System.Drawing.Point(14, 6);
            labCaption.Name = "labCaption";
            labCaption.Size = new System.Drawing.Size(105, 24);
            labCaption.TabIndex = 4;
            labCaption.Text = "腳本編輯器";
            // 
            // btnClose
            // 
            btnClose.BackColor = System.Drawing.Color.FromArgb(18, 34, 57);
            btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            btnClose.Dock = System.Windows.Forms.DockStyle.Right;
            btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 230, 242);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 79, 95);
            btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnClose.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            btnClose.ForeColor = System.Drawing.Color.White;
            btnClose.Location = new System.Drawing.Point(810, 0);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(40, 36);
            btnClose.TabIndex = 3;
            btnClose.Text = "X";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // panelMain
            // 
            panelMain.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
            panelMain.Controls.Add(editorColumns);
            panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            panelMain.Location = new System.Drawing.Point(0, 36);
            panelMain.Name = "panelMain";
            panelMain.Padding = new System.Windows.Forms.Padding(5);
            panelMain.Size = new System.Drawing.Size(850, 600);
            panelMain.TabIndex = 46;
            // 
            // editorColumns
            // 
            editorColumns.ColumnCount = 2;
            editorColumns.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 370F));
            editorColumns.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            editorColumns.Controls.Add(panelAddCommand, 0, 0);
            editorColumns.Controls.Add(commandList, 1, 0);
            editorColumns.Dock = System.Windows.Forms.DockStyle.Fill;
            editorColumns.Location = new System.Drawing.Point(5, 5);
            editorColumns.Name = "editorColumns";
            editorColumns.Padding = new System.Windows.Forms.Padding(3);
            editorColumns.RowCount = 1;
            editorColumns.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            editorColumns.Size = new System.Drawing.Size(840, 590);
            editorColumns.TabIndex = 0;
            // 
            // panelAddCommand
            // 
            panelAddCommand.AutoScroll = true;
            panelAddCommand.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
            panelAddCommand.Controls.Add(commandEditor);
            panelAddCommand.Dock = System.Windows.Forms.DockStyle.Fill;
            panelAddCommand.Location = new System.Drawing.Point(6, 6);
            panelAddCommand.Name = "panelAddCommand";
            panelAddCommand.Padding = new System.Windows.Forms.Padding(2);
            panelAddCommand.Size = new System.Drawing.Size(364, 578);
            panelAddCommand.TabIndex = 45;
            // 
            // commandEditor
            // 
            commandEditor.AutoSize = true;
            commandEditor.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            commandEditor.ColumnCount = 1;
            commandEditor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            commandEditor.Controls.Add(targetWindowCard, 0, 0);
            commandEditor.Controls.Add(mouseCard, 0, 1);
            commandEditor.Controls.Add(keyboardCard, 0, 2);
            commandEditor.Controls.Add(textCard, 0, 3);
            commandEditor.Controls.Add(waitCard, 0, 4);
            commandEditor.Dock = System.Windows.Forms.DockStyle.Top;
            commandEditor.Location = new System.Drawing.Point(2, 2);
            commandEditor.Name = "commandEditor";
            commandEditor.Padding = new System.Windows.Forms.Padding(2, 0, 2, 0);
            commandEditor.RowCount = 5;
            commandEditor.RowStyles.Add(new System.Windows.Forms.RowStyle());
            commandEditor.RowStyles.Add(new System.Windows.Forms.RowStyle());
            commandEditor.RowStyles.Add(new System.Windows.Forms.RowStyle());
            commandEditor.RowStyles.Add(new System.Windows.Forms.RowStyle());
            commandEditor.RowStyles.Add(new System.Windows.Forms.RowStyle());
            commandEditor.Size = new System.Drawing.Size(360, 556);
            commandEditor.TabIndex = 0;
            // 
            // targetWindowCard
            // 
            targetWindowCard.AutoSize = true;
            targetWindowCard.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            targetWindowCard.BackColor = System.Drawing.Color.White;
            targetWindowCard.ColumnCount = 1;
            targetWindowCard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            targetWindowCard.Controls.Add(targetWindowCardHeading, 0, 0);
            targetWindowCard.Controls.Add(enableWindowLockRow, 0, 1);
            targetWindowCard.Controls.Add(panelLock, 0, 2);
            targetWindowCard.Dock = System.Windows.Forms.DockStyle.Top;
            targetWindowCard.Location = new System.Drawing.Point(5, 2);
            targetWindowCard.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            targetWindowCard.Name = "targetWindowCard";
            targetWindowCard.Padding = new System.Windows.Forms.Padding(9, 4, 9, 4);
            targetWindowCard.RowCount = 4;
            targetWindowCard.RowStyles.Add(new System.Windows.Forms.RowStyle());
            targetWindowCard.RowStyles.Add(new System.Windows.Forms.RowStyle());
            targetWindowCard.RowStyles.Add(new System.Windows.Forms.RowStyle());
            targetWindowCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            targetWindowCard.Size = new System.Drawing.Size(350, 164);
            targetWindowCard.TabIndex = 0;
            // 
            // targetWindowCardHeading
            // 
            targetWindowCardHeading.AutoSize = true;
            targetWindowCardHeading.Font = new System.Drawing.Font("Microsoft JhengHei UI", 11F, System.Drawing.FontStyle.Bold);
            targetWindowCardHeading.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            targetWindowCardHeading.Location = new System.Drawing.Point(9, 6);
            targetWindowCardHeading.Margin = new System.Windows.Forms.Padding(0, 2, 8, 3);
            targetWindowCardHeading.Name = "targetWindowCardHeading";
            targetWindowCardHeading.Size = new System.Drawing.Size(69, 19);
            targetWindowCardHeading.TabIndex = 0;
            targetWindowCardHeading.Text = "目標視窗";
            // 
            // enableWindowLockRow
            // 
            enableWindowLockRow.AutoSize = true;
            enableWindowLockRow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            enableWindowLockRow.Controls.Add(chbLockWindow);
            enableWindowLockRow.Dock = System.Windows.Forms.DockStyle.Top;
            enableWindowLockRow.Location = new System.Drawing.Point(9, 29);
            enableWindowLockRow.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            enableWindowLockRow.Name = "enableWindowLockRow";
            enableWindowLockRow.Size = new System.Drawing.Size(332, 28);
            enableWindowLockRow.TabIndex = 1;
            enableWindowLockRow.WrapContents = false;
            // 
            // chbLockWindow
            // 
            chbLockWindow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            chbLockWindow.AutoSize = true;
            chbLockWindow.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            chbLockWindow.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            chbLockWindow.Location = new System.Drawing.Point(3, 3);
            chbLockWindow.Name = "chbLockWindow";
            chbLockWindow.Size = new System.Drawing.Size(83, 22);
            chbLockWindow.TabIndex = 0;
            chbLockWindow.Text = "鎖定視窗";
            chbLockWindow.UseVisualStyleBackColor = true;
            chbLockWindow.CheckedChanged += chbLock_CheckedChanged;
            // 
            // panelLock
            // 
            panelLock.AutoSize = true;
            panelLock.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            panelLock.Controls.Add(lockOptions);
            panelLock.Dock = System.Windows.Forms.DockStyle.Top;
            panelLock.Enabled = false;
            panelLock.Location = new System.Drawing.Point(12, 61);
            panelLock.Name = "panelLock";
            panelLock.Size = new System.Drawing.Size(326, 96);
            panelLock.TabIndex = 47;
            // 
            // lockOptions
            // 
            lockOptions.AutoSize = true;
            lockOptions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            lockOptions.Controls.Add(chooseWindowRow);
            lockOptions.Controls.Add(stopWithWindowRow);
            lockOptions.Controls.Add(chbBringTargetForward);
            lockOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            lockOptions.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            lockOptions.Location = new System.Drawing.Point(0, 0);
            lockOptions.Margin = new System.Windows.Forms.Padding(0);
            lockOptions.Name = "lockOptions";
            lockOptions.Size = new System.Drawing.Size(326, 96);
            lockOptions.TabIndex = 0;
            lockOptions.WrapContents = false;
            // 
            // chooseWindowRow
            // 
            chooseWindowRow.AutoSize = true;
            chooseWindowRow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            chooseWindowRow.Controls.Add(btnLock);
            chooseWindowRow.Controls.Add(txtWindowName);
            chooseWindowRow.Dock = System.Windows.Forms.DockStyle.Top;
            chooseWindowRow.Location = new System.Drawing.Point(0, 1);
            chooseWindowRow.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            chooseWindowRow.Name = "chooseWindowRow";
            chooseWindowRow.Size = new System.Drawing.Size(275, 36);
            chooseWindowRow.TabIndex = 0;
            chooseWindowRow.WrapContents = false;
            // 
            // btnLock
            // 
            btnLock.Anchor = System.Windows.Forms.AnchorStyles.Left;
            btnLock.BackColor = System.Drawing.Color.FromArgb(27, 89, 198);
            btnLock.Cursor = System.Windows.Forms.Cursors.Hand;
            btnLock.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 230, 242);
            btnLock.FlatAppearance.BorderSize = 0;
            btnLock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLock.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            btnLock.ForeColor = System.Drawing.Color.White;
            btnLock.Location = new System.Drawing.Point(3, 3);
            btnLock.Name = "btnLock";
            btnLock.Size = new System.Drawing.Size(58, 30);
            btnLock.TabIndex = 0;
            btnLock.Text = "鎖定";
            btnLock.UseVisualStyleBackColor = false;
            btnLock.Click += btnLock_Click;
            // 
            // txtWindowName
            // 
            txtWindowName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            txtWindowName.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
            txtWindowName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtWindowName.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            txtWindowName.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            txtWindowName.Location = new System.Drawing.Point(67, 6);
            txtWindowName.Name = "txtWindowName";
            txtWindowName.ReadOnly = true;
            txtWindowName.Size = new System.Drawing.Size(205, 24);
            txtWindowName.TabIndex = 1;
            // 
            // stopWithWindowRow
            // 
            stopWithWindowRow.AutoSize = true;
            stopWithWindowRow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            stopWithWindowRow.Controls.Add(chbStop);
            stopWithWindowRow.Dock = System.Windows.Forms.DockStyle.Top;
            stopWithWindowRow.Location = new System.Drawing.Point(0, 39);
            stopWithWindowRow.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            stopWithWindowRow.Name = "stopWithWindowRow";
            stopWithWindowRow.Size = new System.Drawing.Size(275, 28);
            stopWithWindowRow.TabIndex = 2;
            stopWithWindowRow.WrapContents = false;
            // 
            // chbStop
            // 
            chbStop.Anchor = System.Windows.Forms.AnchorStyles.Left;
            chbStop.AutoSize = true;
            chbStop.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            chbStop.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            chbStop.Location = new System.Drawing.Point(3, 3);
            chbStop.Name = "chbStop";
            chbStop.Size = new System.Drawing.Size(153, 22);
            chbStop.TabIndex = 0;
            chbStop.Text = "視窗關閉時停止腳本";
            chbStop.UseVisualStyleBackColor = true;
            // 
            // chbBringTargetForward
            // 
            chbBringTargetForward.AutoSize = true;
            chbBringTargetForward.Checked = true;
            chbBringTargetForward.CheckState = System.Windows.Forms.CheckState.Checked;
            chbBringTargetForward.Enabled = false;
            chbBringTargetForward.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            chbBringTargetForward.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            chbBringTargetForward.Location = new System.Drawing.Point(3, 71);
            chbBringTargetForward.Name = "chbBringTargetForward";
            chbBringTargetForward.Size = new System.Drawing.Size(195, 22);
            chbBringTargetForward.TabIndex = 3;
            chbBringTargetForward.Text = "執行前將視窗顯示於最上層";
            chbBringTargetForward.UseVisualStyleBackColor = true;
            // 
            // mouseCard
            // 
            mouseCard.AutoSize = true;
            mouseCard.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            mouseCard.BackColor = System.Drawing.Color.White;
            mouseCard.ColumnCount = 1;
            mouseCard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            mouseCard.Controls.Add(mouseCardHeading, 0, 0);
            mouseCard.Controls.Add(mouseCommandRow, 0, 1);
            mouseCard.Controls.Add(coordinateHotKeyRow, 0, 2);
            mouseCard.Controls.Add(relativeCoordinatesRow, 0, 3);
            mouseCard.Dock = System.Windows.Forms.DockStyle.Top;
            mouseCard.Location = new System.Drawing.Point(5, 170);
            mouseCard.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            mouseCard.Name = "mouseCard";
            mouseCard.Padding = new System.Windows.Forms.Padding(9, 4, 9, 4);
            mouseCard.RowCount = 5;
            mouseCard.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mouseCard.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mouseCard.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mouseCard.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mouseCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            mouseCard.Size = new System.Drawing.Size(350, 130);
            mouseCard.TabIndex = 1;
            // 
            // mouseCardHeading
            // 
            mouseCardHeading.AutoSize = true;
            mouseCardHeading.Font = new System.Drawing.Font("Microsoft JhengHei UI", 11F, System.Drawing.FontStyle.Bold);
            mouseCardHeading.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            mouseCardHeading.Location = new System.Drawing.Point(9, 6);
            mouseCardHeading.Margin = new System.Windows.Forms.Padding(0, 2, 8, 3);
            mouseCardHeading.Name = "mouseCardHeading";
            mouseCardHeading.Size = new System.Drawing.Size(39, 19);
            mouseCardHeading.TabIndex = 0;
            mouseCardHeading.Text = "滑鼠";
            // 
            // mouseCommandRow
            // 
            mouseCommandRow.AutoSize = true;
            mouseCommandRow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            mouseCommandRow.Controls.Add(cmbMouseType);
            mouseCommandRow.Controls.Add(label13);
            mouseCommandRow.Controls.Add(txtPointX);
            mouseCommandRow.Controls.Add(label9);
            mouseCommandRow.Controls.Add(txtPointY);
            mouseCommandRow.Controls.Add(btnAddMouse);
            mouseCommandRow.Dock = System.Windows.Forms.DockStyle.Top;
            mouseCommandRow.Location = new System.Drawing.Point(9, 29);
            mouseCommandRow.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            mouseCommandRow.Name = "mouseCommandRow";
            mouseCommandRow.Size = new System.Drawing.Size(332, 34);
            mouseCommandRow.TabIndex = 1;
            mouseCommandRow.WrapContents = false;
            // 
            // coordinateHotKeyRow
            // 
            coordinateHotKeyRow.AutoSize = true;
            coordinateHotKeyRow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            coordinateHotKeyRow.Controls.Add(label6);
            coordinateHotKeyRow.Controls.Add(txtSetPoint);
            coordinateHotKeyRow.Controls.Add(btnStartPointCapture);
            coordinateHotKeyRow.Dock = System.Windows.Forms.DockStyle.Top;
            coordinateHotKeyRow.Location = new System.Drawing.Point(9, 65);
            coordinateHotKeyRow.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            coordinateHotKeyRow.Name = "coordinateHotKeyRow";
            coordinateHotKeyRow.Size = new System.Drawing.Size(332, 30);
            coordinateHotKeyRow.TabIndex = 2;
            coordinateHotKeyRow.WrapContents = false;
            // 
            // relativeCoordinatesRow
            // 
            relativeCoordinatesRow.AutoSize = true;
            relativeCoordinatesRow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            relativeCoordinatesRow.Controls.Add(chbLockPoint);
            relativeCoordinatesRow.Dock = System.Windows.Forms.DockStyle.Top;
            relativeCoordinatesRow.Location = new System.Drawing.Point(9, 97);
            relativeCoordinatesRow.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            relativeCoordinatesRow.Name = "relativeCoordinatesRow";
            relativeCoordinatesRow.Size = new System.Drawing.Size(332, 28);
            relativeCoordinatesRow.TabIndex = 1;
            relativeCoordinatesRow.WrapContents = false;
            // 
            // chbLockPoint
            // 
            chbLockPoint.Anchor = System.Windows.Forms.AnchorStyles.Left;
            chbLockPoint.AutoSize = true;
            chbLockPoint.Enabled = false;
            chbLockPoint.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            chbLockPoint.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            chbLockPoint.Location = new System.Drawing.Point(3, 3);
            chbLockPoint.Name = "chbLockPoint";
            chbLockPoint.Size = new System.Drawing.Size(153, 22);
            chbLockPoint.TabIndex = 0;
            chbLockPoint.Text = "將座標鎖定在視窗內";
            chbLockPoint.UseVisualStyleBackColor = true;
            chbLockPoint.CheckedChanged += chbLockPoint_CheckedChanged;
            // 
            // keyboardCard
            // 
            keyboardCard.AutoSize = true;
            keyboardCard.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            keyboardCard.BackColor = System.Drawing.Color.White;
            keyboardCard.ColumnCount = 1;
            keyboardCard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            keyboardCard.Controls.Add(keyboardCardHeading, 0, 0);
            keyboardCard.Controls.Add(keyCommandRow, 0, 1);
            keyboardCard.Dock = System.Windows.Forms.DockStyle.Top;
            keyboardCard.Location = new System.Drawing.Point(5, 304);
            keyboardCard.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            keyboardCard.Name = "keyboardCard";
            keyboardCard.Padding = new System.Windows.Forms.Padding(9, 4, 9, 4);
            keyboardCard.RowCount = 3;
            keyboardCard.RowStyles.Add(new System.Windows.Forms.RowStyle());
            keyboardCard.RowStyles.Add(new System.Windows.Forms.RowStyle());
            keyboardCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            keyboardCard.Size = new System.Drawing.Size(350, 70);
            keyboardCard.TabIndex = 2;
            // 
            // keyboardCardHeading
            // 
            keyboardCardHeading.AutoSize = true;
            keyboardCardHeading.Font = new System.Drawing.Font("Microsoft JhengHei UI", 11F, System.Drawing.FontStyle.Bold);
            keyboardCardHeading.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            keyboardCardHeading.Location = new System.Drawing.Point(9, 6);
            keyboardCardHeading.Margin = new System.Windows.Forms.Padding(0, 2, 8, 3);
            keyboardCardHeading.Name = "keyboardCardHeading";
            keyboardCardHeading.Size = new System.Drawing.Size(39, 19);
            keyboardCardHeading.TabIndex = 0;
            keyboardCardHeading.Text = "鍵盤";
            // 
            // keyCommandRow
            // 
            keyCommandRow.AutoSize = true;
            keyCommandRow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            keyCommandRow.Controls.Add(cmbKeyType);
            keyCommandRow.Controls.Add(txtKeyCommand);
            keyCommandRow.Controls.Add(btnAddKey);
            keyCommandRow.Dock = System.Windows.Forms.DockStyle.Top;
            keyCommandRow.Location = new System.Drawing.Point(9, 29);
            keyCommandRow.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            keyCommandRow.Name = "keyCommandRow";
            keyCommandRow.Size = new System.Drawing.Size(332, 36);
            keyCommandRow.TabIndex = 1;
            keyCommandRow.WrapContents = false;
            // 
            // txtKeyCommand
            // 
            txtKeyCommand.Anchor = System.Windows.Forms.AnchorStyles.Left;
            txtKeyCommand.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
            txtKeyCommand.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtKeyCommand.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            txtKeyCommand.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            txtKeyCommand.ImeMode = System.Windows.Forms.ImeMode.Disable;
            txtKeyCommand.Location = new System.Drawing.Point(97, 6);
            txtKeyCommand.Name = "txtKeyCommand";
            txtKeyCommand.ReadOnly = true;
            txtKeyCommand.ShortcutsEnabled = false;
            txtKeyCommand.Size = new System.Drawing.Size(126, 24);
            txtKeyCommand.TabIndex = 1;
            txtKeyCommand.Enter += txtControl_Enter;
            txtKeyCommand.KeyDown += txtControl_KeyDown;
            txtKeyCommand.KeyPress += txtControl_KeyPress;
            txtKeyCommand.Leave += txtControl_Leave;
            txtKeyCommand.PreviewKeyDown += txtControl_PreviewKeyDown;
            // 
            // textCard
            // 
            textCard.AutoSize = true;
            textCard.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            textCard.BackColor = System.Drawing.Color.White;
            textCard.ColumnCount = 1;
            textCard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            textCard.Controls.Add(textCardHeading, 0, 0);
            textCard.Controls.Add(textCommandRow, 0, 1);
            textCard.Dock = System.Windows.Forms.DockStyle.Top;
            textCard.Location = new System.Drawing.Point(5, 378);
            textCard.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            textCard.Name = "textCard";
            textCard.Padding = new System.Windows.Forms.Padding(9, 4, 9, 4);
            textCard.RowCount = 3;
            textCard.RowStyles.Add(new System.Windows.Forms.RowStyle());
            textCard.RowStyles.Add(new System.Windows.Forms.RowStyle());
            textCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            textCard.Size = new System.Drawing.Size(350, 70);
            textCard.TabIndex = 3;
            // 
            // textCardHeading
            // 
            textCardHeading.AutoSize = true;
            textCardHeading.Font = new System.Drawing.Font("Microsoft JhengHei UI", 11F, System.Drawing.FontStyle.Bold);
            textCardHeading.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            textCardHeading.Location = new System.Drawing.Point(9, 6);
            textCardHeading.Margin = new System.Windows.Forms.Padding(0, 2, 8, 3);
            textCardHeading.Name = "textCardHeading";
            textCardHeading.Size = new System.Drawing.Size(69, 19);
            textCardHeading.TabIndex = 0;
            textCardHeading.Text = "文字輸入";
            // 
            // textCommandRow
            // 
            textCommandRow.AutoSize = true;
            textCommandRow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            textCommandRow.Controls.Add(txtKeyinText);
            textCommandRow.Controls.Add(btnAddText);
            textCommandRow.Dock = System.Windows.Forms.DockStyle.Top;
            textCommandRow.Location = new System.Drawing.Point(9, 29);
            textCommandRow.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            textCommandRow.Name = "textCommandRow";
            textCommandRow.Size = new System.Drawing.Size(332, 36);
            textCommandRow.TabIndex = 1;
            textCommandRow.WrapContents = false;
            // 
            // waitCard
            // 
            waitCard.AutoSize = true;
            waitCard.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            waitCard.BackColor = System.Drawing.Color.White;
            waitCard.ColumnCount = 1;
            waitCard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            waitCard.Controls.Add(waitCardHeading, 0, 0);
            waitCard.Controls.Add(waitTimeRow, 0, 1);
            waitCard.Controls.Add(waitActionsRow, 0, 2);
            waitCard.Dock = System.Windows.Forms.DockStyle.Top;
            waitCard.Location = new System.Drawing.Point(5, 452);
            waitCard.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            waitCard.Name = "waitCard";
            waitCard.Padding = new System.Windows.Forms.Padding(9, 4, 9, 4);
            waitCard.RowCount = 4;
            waitCard.RowStyles.Add(new System.Windows.Forms.RowStyle());
            waitCard.RowStyles.Add(new System.Windows.Forms.RowStyle());
            waitCard.RowStyles.Add(new System.Windows.Forms.RowStyle());
            waitCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            waitCard.Size = new System.Drawing.Size(350, 102);
            waitCard.TabIndex = 4;
            // 
            // waitCardHeading
            // 
            waitCardHeading.AutoSize = true;
            waitCardHeading.Font = new System.Drawing.Font("Microsoft JhengHei UI", 11F, System.Drawing.FontStyle.Bold);
            waitCardHeading.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            waitCardHeading.Location = new System.Drawing.Point(9, 6);
            waitCardHeading.Margin = new System.Windows.Forms.Padding(0, 2, 8, 3);
            waitCardHeading.Name = "waitCardHeading";
            waitCardHeading.Size = new System.Drawing.Size(69, 19);
            waitCardHeading.TabIndex = 0;
            waitCardHeading.Text = "等待時間";
            // 
            // waitTimeRow
            // 
            waitTimeRow.AutoSize = true;
            waitTimeRow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            waitTimeRow.Controls.Add(txtSleepHours);
            waitTimeRow.Controls.Add(label4);
            waitTimeRow.Controls.Add(txtSleepMinutes);
            waitTimeRow.Controls.Add(label3);
            waitTimeRow.Controls.Add(txtSleepSeconds);
            waitTimeRow.Controls.Add(label2);
            waitTimeRow.Controls.Add(txtSleepMilliseconds);
            waitTimeRow.Controls.Add(label11);
            waitTimeRow.Dock = System.Windows.Forms.DockStyle.Top;
            waitTimeRow.Location = new System.Drawing.Point(9, 29);
            waitTimeRow.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            waitTimeRow.Name = "waitTimeRow";
            waitTimeRow.Size = new System.Drawing.Size(332, 30);
            waitTimeRow.TabIndex = 1;
            waitTimeRow.WrapContents = false;
            // 
            // waitActionsRow
            // 
            waitActionsRow.AutoSize = true;
            waitActionsRow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            waitActionsRow.Controls.Add(labSleepSeconds);
            waitActionsRow.Controls.Add(btnAddSleepTime);
            waitActionsRow.Dock = System.Windows.Forms.DockStyle.Top;
            waitActionsRow.Location = new System.Drawing.Point(9, 61);
            waitActionsRow.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            waitActionsRow.Name = "waitActionsRow";
            waitActionsRow.Size = new System.Drawing.Size(332, 36);
            waitActionsRow.TabIndex = 2;
            waitActionsRow.WrapContents = false;
            // 
            // commandList
            // 
            commandList.BackColor = System.Drawing.Color.White;
            commandList.ColumnCount = 1;
            commandList.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            commandList.Controls.Add(commandListHeading, 0, 0);
            commandList.Controls.Add(scriptFileRow, 0, 1);
            commandList.Controls.Add(commandButtonsRow, 0, 2);
            commandList.Controls.Add(dgvCommand, 0, 3);
            commandList.Dock = System.Windows.Forms.DockStyle.Fill;
            commandList.Location = new System.Drawing.Point(376, 6);
            commandList.Name = "commandList";
            commandList.Padding = new System.Windows.Forms.Padding(9, 6, 9, 6);
            commandList.RowCount = 4;
            commandList.RowStyles.Add(new System.Windows.Forms.RowStyle());
            commandList.RowStyles.Add(new System.Windows.Forms.RowStyle());
            commandList.RowStyles.Add(new System.Windows.Forms.RowStyle());
            commandList.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            commandList.Size = new System.Drawing.Size(458, 578);
            commandList.TabIndex = 46;
            // 
            // commandListHeading
            // 
            commandListHeading.AutoSize = true;
            commandListHeading.Font = new System.Drawing.Font("Microsoft JhengHei UI", 11F, System.Drawing.FontStyle.Bold);
            commandListHeading.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            commandListHeading.Location = new System.Drawing.Point(9, 8);
            commandListHeading.Margin = new System.Windows.Forms.Padding(0, 2, 8, 3);
            commandListHeading.Name = "commandListHeading";
            commandListHeading.Size = new System.Drawing.Size(69, 19);
            commandListHeading.TabIndex = 0;
            commandListHeading.Text = "指令清單";
            // 
            // scriptFileRow
            // 
            scriptFileRow.AutoSize = true;
            scriptFileRow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            scriptFileRow.Controls.Add(label16);
            scriptFileRow.Controls.Add(txtScriptFileName);
            scriptFileRow.Dock = System.Windows.Forms.DockStyle.Top;
            scriptFileRow.Location = new System.Drawing.Point(9, 31);
            scriptFileRow.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            scriptFileRow.Name = "scriptFileRow";
            scriptFileRow.Size = new System.Drawing.Size(440, 30);
            scriptFileRow.TabIndex = 1;
            scriptFileRow.WrapContents = false;
            // 
            // label16
            // 
            label16.Anchor = System.Windows.Forms.AnchorStyles.Left;
            label16.AutoSize = true;
            label16.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            label16.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            label16.Location = new System.Drawing.Point(3, 6);
            label16.Name = "label16";
            label16.Size = new System.Drawing.Size(78, 18);
            label16.TabIndex = 0;
            label16.Text = "目前腳本：";
            // 
            // txtScriptFileName
            // 
            txtScriptFileName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            txtScriptFileName.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
            txtScriptFileName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtScriptFileName.Enabled = false;
            txtScriptFileName.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            txtScriptFileName.ForeColor = System.Drawing.Color.FromArgb(27, 43, 63);
            txtScriptFileName.Location = new System.Drawing.Point(87, 3);
            txtScriptFileName.Name = "txtScriptFileName";
            txtScriptFileName.ReadOnly = true;
            txtScriptFileName.Size = new System.Drawing.Size(250, 24);
            txtScriptFileName.TabIndex = 1;
            // 
            // commandButtonsRow
            // 
            commandButtonsRow.AutoSize = true;
            commandButtonsRow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            commandButtonsRow.Controls.Add(btnMoveUp);
            commandButtonsRow.Controls.Add(btnMoveDown);
            commandButtonsRow.Controls.Add(btnRemove);
            commandButtonsRow.Controls.Add(btnEditCommand);
            commandButtonsRow.Controls.Add(btnCopyCommand);
            commandButtonsRow.Controls.Add(btnCancelEdit);
            commandButtonsRow.Dock = System.Windows.Forms.DockStyle.Top;
            commandButtonsRow.Location = new System.Drawing.Point(9, 63);
            commandButtonsRow.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            commandButtonsRow.Name = "commandButtonsRow";
            commandButtonsRow.Size = new System.Drawing.Size(440, 36);
            commandButtonsRow.TabIndex = 2;
            commandButtonsRow.WrapContents = false;
            // 
            // tmrFindWindow
            // 
            tmrFindWindow.Interval = 35;
            tmrFindWindow.Tick += tmrFindWindow_Tick;
            // 
            // colType
            // 
            colType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            colType.DataPropertyName = "Type";
            colType.HeaderText = "類型";
            colType.MinimumWidth = 6;
            colType.Name = "colType";
            colType.ReadOnly = true;
            colType.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            colType.Width = 58;
            // 
            // colFunction
            // 
            colFunction.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            colFunction.DataPropertyName = "Function";
            colFunction.HeaderText = "功能";
            colFunction.MinimumWidth = 6;
            colFunction.Name = "colFunction";
            colFunction.ReadOnly = true;
            colFunction.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            colFunction.Width = 74;
            // 
            // colInfo
            // 
            colInfo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            colInfo.DataPropertyName = "DisplayInfo";
            colInfo.HeaderText = "內容";
            colInfo.MinimumWidth = 6;
            colInfo.Name = "colInfo";
            colInfo.ReadOnly = true;
            colInfo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colNote
            // 
            colNote.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            colNote.DataPropertyName = "Note";
            colNote.HeaderText = "備註";
            colNote.MinimumWidth = 6;
            colNote.Name = "colNote";
            colNote.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            colNote.Width = 150;
            // 
            // colCommand
            // 
            colCommand.DataPropertyName = "Command";
            colCommand.HeaderText = "指令";
            colCommand.MinimumWidth = 6;
            colCommand.Name = "colCommand";
            colCommand.ReadOnly = true;
            colCommand.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            colCommand.Visible = false;
            colCommand.Width = 48;
            // 
            // colIsLockPoint
            // 
            colIsLockPoint.DataPropertyName = "IsLockPoint";
            colIsLockPoint.HeaderText = "鎖定視窗座標";
            colIsLockPoint.MinimumWidth = 6;
            colIsLockPoint.Name = "colIsLockPoint";
            colIsLockPoint.ReadOnly = true;
            colIsLockPoint.Visible = false;
            colIsLockPoint.Width = 112;
            // 
            // frmScriptEditor
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
            ClientSize = new System.Drawing.Size(850, 636);
            Controls.Add(panelMain);
            Controls.Add(panelTitleBar);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            MinimizeBox = false;
            Name = "frmScriptEditor";
            StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            Text = "腳本編輯器";
            FormClosing += frmScriptEditor_FormClosing;
            Load += frmScriptEditor_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCommand).EndInit();
            panelTitleBar.ResumeLayout(false);
            panelTitleBar.PerformLayout();
            panelMain.ResumeLayout(false);
            editorColumns.ResumeLayout(false);
            panelAddCommand.ResumeLayout(false);
            panelAddCommand.PerformLayout();
            commandEditor.ResumeLayout(false);
            commandEditor.PerformLayout();
            targetWindowCard.ResumeLayout(false);
            targetWindowCard.PerformLayout();
            enableWindowLockRow.ResumeLayout(false);
            enableWindowLockRow.PerformLayout();
            panelLock.ResumeLayout(false);
            panelLock.PerformLayout();
            lockOptions.ResumeLayout(false);
            lockOptions.PerformLayout();
            chooseWindowRow.ResumeLayout(false);
            chooseWindowRow.PerformLayout();
            stopWithWindowRow.ResumeLayout(false);
            stopWithWindowRow.PerformLayout();
            mouseCard.ResumeLayout(false);
            mouseCard.PerformLayout();
            mouseCommandRow.ResumeLayout(false);
            mouseCommandRow.PerformLayout();
            coordinateHotKeyRow.ResumeLayout(false);
            coordinateHotKeyRow.PerformLayout();
            relativeCoordinatesRow.ResumeLayout(false);
            relativeCoordinatesRow.PerformLayout();
            keyboardCard.ResumeLayout(false);
            keyboardCard.PerformLayout();
            keyCommandRow.ResumeLayout(false);
            keyCommandRow.PerformLayout();
            textCard.ResumeLayout(false);
            textCard.PerformLayout();
            textCommandRow.ResumeLayout(false);
            textCommandRow.PerformLayout();
            waitCard.ResumeLayout(false);
            waitCard.PerformLayout();
            waitTimeRow.ResumeLayout(false);
            waitTimeRow.PerformLayout();
            waitActionsRow.ResumeLayout(false);
            waitActionsRow.PerformLayout();
            commandList.ResumeLayout(false);
            commandList.PerformLayout();
            scriptFileRow.ResumeLayout(false);
            scriptFileRow.PerformLayout();
            commandButtonsRow.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private MapleMacro.CommandGridView dgvCommand;
        private System.Windows.Forms.Button btnAddText;
        private System.Windows.Forms.TextBox txtKeyinText;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnAddMouse;
        private System.Windows.Forms.TextBox txtPointY;
        private System.Windows.Forms.TextBox txtPointX;
        private System.Windows.Forms.ComboBox cmbMouseType;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtSetPoint;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnEditCommand;
        private System.Windows.Forms.Button btnCancelEdit;
        private System.Windows.Forms.Button btnCopyCommand;
        private System.Windows.Forms.Button btnStartPointCapture;
        private System.Windows.Forms.Button btnMoveDown;
        private System.Windows.Forms.Button btnMoveUp;
        private System.Windows.Forms.Button btnAddKey;
        private System.Windows.Forms.ComboBox cmbKeyType;
        private System.Windows.Forms.Label labSleepSeconds;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnAddSleepTime;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtSleepHours;
        private System.Windows.Forms.TextBox txtSleepMilliseconds;
        private System.Windows.Forms.TextBox txtSleepMinutes;
        private System.Windows.Forms.TextBox txtSleepSeconds;
        private System.Windows.Forms.Panel panelTitleBar;
        private System.Windows.Forms.Label labCaption;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelAddCommand;
        private System.Windows.Forms.TextBox txtKeyCommand;
        private System.Windows.Forms.Panel panelLock;
        private System.Windows.Forms.Button btnLock;
        private System.Windows.Forms.TextBox txtWindowName;
        private System.Windows.Forms.CheckBox chbStop;
        private System.Windows.Forms.CheckBox chbBringTargetForward;
        private System.Windows.Forms.CheckBox chbLockPoint;
        private System.Windows.Forms.CheckBox chbLockWindow;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtScriptFileName;
        private System.Windows.Forms.Timer tmrFindWindow;
        private System.Windows.Forms.FlowLayoutPanel chooseWindowRow;
        private System.Windows.Forms.FlowLayoutPanel relativeCoordinatesRow;
        private System.Windows.Forms.FlowLayoutPanel stopWithWindowRow;
        private System.Windows.Forms.FlowLayoutPanel enableWindowLockRow;
        private System.Windows.Forms.FlowLayoutPanel mouseCommandRow;
        private System.Windows.Forms.FlowLayoutPanel coordinateHotKeyRow;
        private System.Windows.Forms.FlowLayoutPanel keyCommandRow;
        private System.Windows.Forms.FlowLayoutPanel textCommandRow;
        private System.Windows.Forms.FlowLayoutPanel waitTimeRow;
        private System.Windows.Forms.FlowLayoutPanel waitActionsRow;
        private System.Windows.Forms.FlowLayoutPanel scriptFileRow;
        private System.Windows.Forms.FlowLayoutPanel commandButtonsRow;
        private System.Windows.Forms.FlowLayoutPanel lockOptions;
        private System.Windows.Forms.Label targetWindowCardHeading;
        private System.Windows.Forms.TableLayoutPanel targetWindowCard;
        private System.Windows.Forms.Label mouseCardHeading;
        private System.Windows.Forms.TableLayoutPanel mouseCard;
        private System.Windows.Forms.Label keyboardCardHeading;
        private System.Windows.Forms.TableLayoutPanel keyboardCard;
        private System.Windows.Forms.Label textCardHeading;
        private System.Windows.Forms.TableLayoutPanel textCard;
        private System.Windows.Forms.Label waitCardHeading;
        private System.Windows.Forms.TableLayoutPanel waitCard;
        private System.Windows.Forms.TableLayoutPanel commandEditor;
        private System.Windows.Forms.Label commandListHeading;
        private System.Windows.Forms.TableLayoutPanel commandList;
        private System.Windows.Forms.TableLayoutPanel editorColumns;
        private System.Windows.Forms.DataGridViewTextBoxColumn colType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFunction;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInfo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNote;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCommand;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colIsLockPoint;
    }
}
