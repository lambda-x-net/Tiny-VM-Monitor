namespace Tiny_VM_Manager
{
    partial class frmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            mnuTrey = new ContextMenuStrip(components);
            mnuTreyVM = new ToolStripMenuItem();
            mnuTreySep1 = new ToolStripSeparator();
            mnuTreyVMMS = new ToolStripMenuItem();
            mnuTreySchedules = new ToolStripMenuItem();
            mnuTreyStartUp = new ToolStripMenuItem();
            mnuTreySep2 = new ToolStripSeparator();
            mnuTreyExit = new ToolStripMenuItem();
            icoTray = new NotifyIcon(components);
            mnuTreySep3 = new ToolStripSeparator();
            mnuTrey.SuspendLayout();
            SuspendLayout();
            // 
            // mnuTrey
            // 
            mnuTrey.Items.AddRange(new ToolStripItem[] { mnuTreyVM, mnuTreySep1, mnuTreyStartUp, mnuTreySchedules, mnuTreySep2, mnuTreyVMMS, mnuTreySep3, mnuTreyExit });
            mnuTrey.Name = "mnuTrey";
            mnuTrey.Size = new Size(193, 154);
            mnuTrey.Text = "Tiny VM Manager (Connected)";
            // 
            // mnuTreyVM
            // 
            mnuTreyVM.Name = "mnuTreyVM";
            mnuTreyVM.Size = new Size(192, 22);
            mnuTreyVM.Text = "Virtual Machines";
            // 
            // mnuTreySep1
            // 
            mnuTreySep1.Name = "mnuTreySep1";
            mnuTreySep1.Size = new Size(189, 6);
            // 
            // mnuTreyVMMS
            // 
            mnuTreyVMMS.Name = "mnuTreyVMMS";
            mnuTreyVMMS.Size = new Size(192, 22);
            mnuTreyVMMS.Text = "Run Hyper-V Manager";
            mnuTreyVMMS.Click += mnuTreyVMMSClick_Click;
            // 
            // mnuTreySchedules
            // 
            mnuTreySchedules.Name = "mnuTreySchedules";
            mnuTreySchedules.Size = new Size(192, 22);
            mnuTreySchedules.Text = "Auto-Start Schedule";
            mnuTreySchedules.Click += mnuTreySchedules_Click;
            // 
            // mnuTreyStartUp
            // 
            mnuTreyStartUp.Name = "mnuTreyStartUp";
            mnuTreyStartUp.Size = new Size(192, 22);
            mnuTreyStartUp.Text = "Run On Start Up";
            mnuTreyStartUp.CheckStateChanged += mnuTreyStartUp_CheckStateChanged;
            mnuTreyStartUp.Click += mnuTreyStartUp_Click;
            // 
            // mnuTreySep2
            // 
            mnuTreySep2.Name = "mnuTreySep2";
            mnuTreySep2.Size = new Size(189, 6);
            // 
            // mnuTreyExit
            // 
            mnuTreyExit.Name = "mnuTreyExit";
            mnuTreyExit.Size = new Size(192, 22);
            mnuTreyExit.Text = "Exit";
            mnuTreyExit.Click += mnuTreyExit_Click;
            // 
            // icoTray
            // 
            icoTray.ContextMenuStrip = mnuTrey;
            icoTray.Icon = (Icon)resources.GetObject("icoTray.Icon");
            icoTray.Text = "Tiny VM Monitor";
            icoTray.Visible = true;
            icoTray.MouseClick += icoTray_MouseClick;
            // 
            // mnuTreySep3
            // 
            mnuTreySep3.Name = "mnuTreySep3";
            mnuTreySep3.Size = new Size(189, 6);
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(198, 30);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmMain";
            ShowIcon = false;
            ShowInTaskbar = false;
            Text = "Tiny VM Manager";
            Shown += frmMain_Shown;
            mnuTrey.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ContextMenuStrip   mnuTrey;
        private ToolStripMenuItem  mnuTreyVM;
        private ToolStripSeparator mnuTreySep1;
        private ToolStripMenuItem  mnuTreyVMMS;
        private ToolStripMenuItem  mnuTreySchedules;
        private ToolStripMenuItem  mnuTreyStartUp;
        private ToolStripSeparator mnuTreySep2;
        private ToolStripMenuItem  mnuTreyExit;
        private NotifyIcon         icoTray;
        private ToolStripSeparator mnuTreySep3;
    }
}
