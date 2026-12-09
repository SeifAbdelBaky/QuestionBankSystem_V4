namespace QuestionBankSystem
{
    partial class NetworkServerForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.NumericUpDown numPort;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblClients;
        private System.Windows.Forms.ListBox lstClients;
        private System.Windows.Forms.Label lblActivity;
        private System.Windows.Forms.ListBox lstLog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblHeading = new System.Windows.Forms.Label();
            lblPort = new System.Windows.Forms.Label();
            numPort = new System.Windows.Forms.NumericUpDown();
            btnStart = new System.Windows.Forms.Button();
            btnStop = new System.Windows.Forms.Button();
            lblStatus = new System.Windows.Forms.Label();
            lblClients = new System.Windows.Forms.Label();
            lstClients = new System.Windows.Forms.ListBox();
            lblActivity = new System.Windows.Forms.Label();
            lstLog = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
            SuspendLayout();
            // lblHeading
            lblHeading.AutoSize = true;
            lblHeading.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            lblHeading.Location = new System.Drawing.Point(22, 16);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new System.Drawing.Size(315, 32);
            lblHeading.Text = "Question Bank TCP Server";
            // lblPort
            lblPort.AutoSize = true;
            lblPort.Location = new System.Drawing.Point(22, 78);
            lblPort.Name = "lblPort";
            lblPort.Size = new System.Drawing.Size(35, 20);
            lblPort.Text = "Port:";
            // numPort
            numPort.Location = new System.Drawing.Point(72, 74);
            numPort.Maximum = 65535;
            numPort.Minimum = 1024;
            numPort.Name = "numPort";
            numPort.Size = new System.Drawing.Size(85, 23);
            numPort.Value = 5050;
            // btnStart
            btnStart.Location = new System.Drawing.Point(175, 70);
            btnStart.Name = "btnStart";
            btnStart.Size = new System.Drawing.Size(105, 32);
            btnStart.Text = "Start Server";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += StartServer_Click;
            // btnStop
            btnStop.Enabled = false;
            btnStop.Location = new System.Drawing.Point(292, 70);
            btnStop.Name = "btnStop";
            btnStop.Size = new System.Drawing.Size(105, 32);
            btnStop.Text = "Stop Server";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += StopServer_Click;
            // lblStatus
            lblStatus.AutoSize = true;
            lblStatus.Location = new System.Drawing.Point(420, 78);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(100, 20);
            lblStatus.Text = "Status: Stopped";
            // lblClients
            lblClients.AutoSize = true;
            lblClients.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblClients.Location = new System.Drawing.Point(22, 126);
            lblClients.Name = "lblClients";
            lblClients.Size = new System.Drawing.Size(126, 19);
            lblClients.Text = "Connected clients";
            // lstClients
            lstClients.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lstClients.FormattingEnabled = true;
            lstClients.ItemHeight = 20;
            lstClients.Location = new System.Drawing.Point(22, 152);
            lstClients.Name = "lstClients";
            lstClients.Size = new System.Drawing.Size(340, 300);
            // lblActivity
            lblActivity.AutoSize = true;
            lblActivity.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblActivity.Location = new System.Drawing.Point(380, 126);
            lblActivity.Name = "lblActivity";
            lblActivity.Size = new System.Drawing.Size(107, 19);
            lblActivity.Text = "Server activity";
            // lstLog
            lstLog.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lstLog.FormattingEnabled = true;
            lstLog.HorizontalScrollbar = true;
            lstLog.ItemHeight = 20;
            lstLog.Location = new System.Drawing.Point(380, 152);
            lstLog.Name = "lstLog";
            lstLog.Size = new System.Drawing.Size(358, 300);
            // NetworkServerForm
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(760, 500);
            Controls.Add(lblHeading);
            Controls.Add(lblPort);
            Controls.Add(numPort);
            Controls.Add(btnStart);
            Controls.Add(btnStop);
            Controls.Add(lblStatus);
            Controls.Add(lblClients);
            Controls.Add(lstClients);
            Controls.Add(lblActivity);
            Controls.Add(lstLog);
            MinimumSize = new System.Drawing.Size(776, 539);
            Name = "NetworkServerForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            MaximizeBox = false;
            Text = "Question Bank - TCP Server";
            ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
