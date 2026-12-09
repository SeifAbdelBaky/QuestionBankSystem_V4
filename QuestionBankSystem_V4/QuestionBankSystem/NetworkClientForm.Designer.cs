namespace QuestionBankSystem
{
    partial class NetworkClientForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblHost;
        private System.Windows.Forms.TextBox txtHost;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.NumericUpDown numPort;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblSubject;
        private System.Windows.Forms.ComboBox cmbSubject;
        private System.Windows.Forms.Label lblDifficulty;
        private System.Windows.Forms.ComboBox cmbDifficulty;
        private System.Windows.Forms.Button btnRequest;
        private System.Windows.Forms.Label lblQuestions;
        private System.Windows.Forms.ListBox lstQuestions;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblHeading = new System.Windows.Forms.Label();
            lblHost = new System.Windows.Forms.Label();
            txtHost = new System.Windows.Forms.TextBox();
            lblPort = new System.Windows.Forms.Label();
            numPort = new System.Windows.Forms.NumericUpDown();
            btnConnect = new System.Windows.Forms.Button();
            btnDisconnect = new System.Windows.Forms.Button();
            lblStatus = new System.Windows.Forms.Label();
            lblSubject = new System.Windows.Forms.Label();
            cmbSubject = new System.Windows.Forms.ComboBox();
            lblDifficulty = new System.Windows.Forms.Label();
            cmbDifficulty = new System.Windows.Forms.ComboBox();
            btnRequest = new System.Windows.Forms.Button();
            lblQuestions = new System.Windows.Forms.Label();
            lstQuestions = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
            SuspendLayout();
            // lblHeading
            lblHeading.AutoSize = true;
            lblHeading.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            lblHeading.Location = new System.Drawing.Point(22, 16);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new System.Drawing.Size(355, 32);
            lblHeading.Text = "Question Bank Network Client";
            // lblHost
            lblHost.AutoSize = true;
            lblHost.Location = new System.Drawing.Point(22, 78);
            lblHost.Name = "lblHost";
            lblHost.Size = new System.Drawing.Size(105, 20);
            lblHost.Text = "Server IP / Host:";
            // txtHost
            txtHost.Location = new System.Drawing.Point(128, 74);
            txtHost.Name = "txtHost";
            txtHost.Size = new System.Drawing.Size(125, 23);
            txtHost.Text = "127.0.0.1";
            // lblPort
            lblPort.AutoSize = true;
            lblPort.Location = new System.Drawing.Point(270, 78);
            lblPort.Name = "lblPort";
            lblPort.Size = new System.Drawing.Size(35, 20);
            lblPort.Text = "Port:";
            // numPort
            numPort.Location = new System.Drawing.Point(310, 74);
            numPort.Maximum = 65535;
            numPort.Minimum = 1;
            numPort.Name = "numPort";
            numPort.Size = new System.Drawing.Size(80, 23);
            numPort.Value = 5050;
            // btnConnect
            btnConnect.Location = new System.Drawing.Point(405, 70);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new System.Drawing.Size(82, 32);
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += Connect_Click;
            // btnDisconnect
            btnDisconnect.Enabled = false;
            btnDisconnect.Location = new System.Drawing.Point(495, 70);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new System.Drawing.Size(90, 32);
            btnDisconnect.Text = "Disconnect";
            btnDisconnect.UseVisualStyleBackColor = true;
            btnDisconnect.Click += Disconnect_Click;
            // lblStatus
            lblStatus.AutoSize = true;
            lblStatus.Location = new System.Drawing.Point(600, 78);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(120, 20);
            lblStatus.Text = "Status: Disconnected";
            // lblSubject
            lblSubject.AutoSize = true;
            lblSubject.Location = new System.Drawing.Point(22, 126);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new System.Drawing.Size(53, 20);
            lblSubject.Text = "Subject:";
            // cmbSubject
            cmbSubject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            cmbSubject.FormattingEnabled = true;
            cmbSubject.Items.AddRange(new object[] { "Computer Science", "Programming", "Database" });
            cmbSubject.Location = new System.Drawing.Point(82, 122);
            cmbSubject.Name = "cmbSubject";
            cmbSubject.Size = new System.Drawing.Size(155, 23);
            cmbSubject.Text = "Computer Science";
            // lblDifficulty
            lblDifficulty.AutoSize = true;
            lblDifficulty.Location = new System.Drawing.Point(260, 126);
            lblDifficulty.Name = "lblDifficulty";
            lblDifficulty.Size = new System.Drawing.Size(64, 20);
            lblDifficulty.Text = "Difficulty:";
            // cmbDifficulty
            cmbDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbDifficulty.FormattingEnabled = true;
            cmbDifficulty.Items.AddRange(new object[] { "Easy", "Medium", "Hard" });
            cmbDifficulty.Location = new System.Drawing.Point(330, 122);
            cmbDifficulty.Name = "cmbDifficulty";
            cmbDifficulty.Size = new System.Drawing.Size(120, 23);
            cmbDifficulty.SelectedIndex = 0;
            // btnRequest
            btnRequest.Enabled = false;
            btnRequest.Location = new System.Drawing.Point(475, 118);
            btnRequest.Name = "btnRequest";
            btnRequest.Size = new System.Drawing.Size(135, 32);
            btnRequest.Text = "Get Questions";
            btnRequest.UseVisualStyleBackColor = true;
            btnRequest.Click += Request_Click;
            // lblQuestions
            lblQuestions.AutoSize = true;
            lblQuestions.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblQuestions.Location = new System.Drawing.Point(22, 168);
            lblQuestions.Name = "lblQuestions";
            lblQuestions.Size = new System.Drawing.Size(260, 19);
            lblQuestions.Text = "Questions received from the server";
            // lstQuestions
            lstQuestions.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lstQuestions.FormattingEnabled = true;
            lstQuestions.HorizontalScrollbar = true;
            lstQuestions.ItemHeight = 20;
            lstQuestions.Location = new System.Drawing.Point(22, 196);
            lstQuestions.Name = "lstQuestions";
            lstQuestions.Size = new System.Drawing.Size(704, 274);
            // NetworkClientForm
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(760, 500);
            Controls.Add(lblHeading);
            Controls.Add(lblHost);
            Controls.Add(txtHost);
            Controls.Add(lblPort);
            Controls.Add(numPort);
            Controls.Add(btnConnect);
            Controls.Add(btnDisconnect);
            Controls.Add(lblStatus);
            Controls.Add(lblSubject);
            Controls.Add(cmbSubject);
            Controls.Add(lblDifficulty);
            Controls.Add(cmbDifficulty);
            Controls.Add(btnRequest);
            Controls.Add(lblQuestions);
            Controls.Add(lstQuestions);
            MinimumSize = new System.Drawing.Size(776, 539);
            Name = "NetworkClientForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            MaximizeBox = false;
            Text = "Question Bank - TCP Student Client";
            ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
