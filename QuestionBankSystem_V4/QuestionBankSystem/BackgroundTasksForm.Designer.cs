namespace QuestionBankSystem
{
    partial class BackgroundTasksForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblExplanation;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblCounter;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnRaceDemo;
        private System.Windows.Forms.Button btnFreezeDemo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblHeading = new System.Windows.Forms.Label();
            lblExplanation = new System.Windows.Forms.Label();
            progressBar = new System.Windows.Forms.ProgressBar();
            lblStatus = new System.Windows.Forms.Label();
            lblCounter = new System.Windows.Forms.Label();
            btnStart = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            btnRaceDemo = new System.Windows.Forms.Button();
            btnFreezeDemo = new System.Windows.Forms.Button();
            SuspendLayout();
            // lblHeading
            lblHeading.AutoSize = true;
            lblHeading.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            lblHeading.Location = new System.Drawing.Point(28, 22);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new System.Drawing.Size(340, 32);
            lblHeading.Text = "Background Processing Demo";
            // lblExplanation
            lblExplanation.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblExplanation.Location = new System.Drawing.Point(30, 68);
            lblExplanation.Name = "lblExplanation";
            lblExplanation.Size = new System.Drawing.Size(590, 42);
            lblExplanation.Text = "This demo uses Thread, Task.Run, async/await, Progress<T>, CancellationToken and lock.";
            // progressBar
            progressBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            progressBar.Location = new System.Drawing.Point(30, 128);
            progressBar.Name = "progressBar";
            progressBar.Size = new System.Drawing.Size(590, 30);
            progressBar.Minimum = 0;
            progressBar.Maximum = 100;
            // lblStatus
            lblStatus.AutoSize = true;
            lblStatus.Location = new System.Drawing.Point(30, 178);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(90, 20);
            lblStatus.Text = "Status: Ready";
            // lblCounter
            lblCounter.AutoSize = true;
            lblCounter.Location = new System.Drawing.Point(30, 207);
            lblCounter.Name = "lblCounter";
            lblCounter.Size = new System.Drawing.Size(120, 20);
            lblCounter.Text = "Shared counter: 0";
            // btnStart
            btnStart.Location = new System.Drawing.Point(30, 260);
            btnStart.Name = "btnStart";
            btnStart.Size = new System.Drawing.Size(135, 38);
            btnStart.Text = "Start Work";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += Start_Click;
            // btnCancel
            btnCancel.Enabled = false;
            btnCancel.Location = new System.Drawing.Point(178, 260);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(105, 38);
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += Cancel_Click;
            // btnRaceDemo
            btnRaceDemo.Location = new System.Drawing.Point(296, 260);
            btnRaceDemo.Name = "btnRaceDemo";
            btnRaceDemo.Size = new System.Drawing.Size(150, 38);
            btnRaceDemo.Text = "Race vs Lock";
            btnRaceDemo.UseVisualStyleBackColor = true;
            btnRaceDemo.Click += RaceDemo_Click;
            // btnFreezeDemo
            btnFreezeDemo.Location = new System.Drawing.Point(459, 260);
            btnFreezeDemo.Name = "btnFreezeDemo";
            btnFreezeDemo.Size = new System.Drawing.Size(160, 38);
            btnFreezeDemo.Text = "UI Freeze Demo";
            btnFreezeDemo.UseVisualStyleBackColor = true;
            btnFreezeDemo.Click += FreezeDemo_Click;
            // BackgroundTasksForm
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(650, 315);
            Controls.Add(lblHeading);
            Controls.Add(lblExplanation);
            Controls.Add(progressBar);
            Controls.Add(lblStatus);
            Controls.Add(lblCounter);
            Controls.Add(btnStart);
            Controls.Add(btnCancel);
            Controls.Add(btnRaceDemo);
            Controls.Add(btnFreezeDemo);
            MinimumSize = new System.Drawing.Size(666, 354);
            Name = "BackgroundTasksForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            MaximizeBox = false;
            Text = "Multithreading and Async Work";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
