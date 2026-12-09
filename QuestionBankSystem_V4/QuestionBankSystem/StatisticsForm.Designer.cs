namespace QuestionBankSystem
{
    partial class StatisticsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblTotal = new Label();
            pnlChart = new Panel();
            progressBar = new ProgressBar();
            lblLoadingStatus = new Label();
            SuspendLayout();

            lblTitle.Anchor = AnchorStyles.Top;
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkSlateGray;
            lblTitle.Location = new Point(240, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Question Statistics";

            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotal.Location = new Point(30, 78);
            lblTotal.Name = "lblTotal";
            lblTotal.Text = "Total Questions: 0";

            progressBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            progressBar.Location = new Point(30, 108);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(620, 16);
            progressBar.Minimum = 0;
            progressBar.Maximum = 100;

            lblLoadingStatus.AutoSize = true;
            lblLoadingStatus.Location = new Point(665, 107);
            lblLoadingStatus.Name = "lblLoadingStatus";
            lblLoadingStatus.Text = "Ready";

            pnlChart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlChart.BackColor = Color.White;
            pnlChart.Location = new Point(30, 140);
            pnlChart.Name = "pnlChart";
            pnlChart.Size = new Size(760, 320);
            pnlChart.Paint += PnlChart_Paint;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(820, 490);
            MinimumSize = new Size(836, 529);
            Controls.Add(pnlChart);
            Controls.Add(lblLoadingStatus);
            Controls.Add(progressBar);
            Controls.Add(lblTotal);
            Controls.Add(lblTitle);
            Name = "StatisticsForm";
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            Text = "Question Statistics";
            Load += StatisticsForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblTotal;
        private Panel pnlChart;
        private ProgressBar progressBar;
        private Label lblLoadingStatus;
    }
}
