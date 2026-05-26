namespace Tiny_VM_Manager
{
    partial class frmSchedule
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            pnlVMs = new Panel();
            pnlButtons = new Panel();
            btnSave = new Button();
            btnCancel = new Button();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(64, 64, 64);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(560, 28);
            pnlHeader.TabIndex = 1;
            // 
            // pnlVMs
            // 
            pnlVMs.AutoScroll = true;
            pnlVMs.Dock = DockStyle.Fill;
            pnlVMs.Location = new Point(0, 28);
            pnlVMs.Name = "pnlVMs";
            pnlVMs.Size = new Size(560, 188);
            pnlVMs.TabIndex = 0;
            // 
            // pnlButtons
            // 
            pnlButtons.BackColor = SystemColors.Control;
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(0, 216);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(560, 45);
            pnlButtons.TabIndex = 2;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(8, 9);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(80, 26);
            btnSave.TabIndex = 0;
            btnSave.Text = "Save";
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(96, 9);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 26);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Cancel";
            btnCancel.Click += btnCancel_Click;
            // 
            // frmSchedule
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(560, 261);
            Controls.Add(pnlVMs);
            Controls.Add(pnlHeader);
            Controls.Add(pnlButtons);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(576, 300);
            Name = "frmSchedule";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Auto-Start Schedules";
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel  pnlHeader;
        private Panel  pnlVMs;
        private Panel  pnlButtons;
        private Button btnSave;
        private Button btnCancel;
    }
}
