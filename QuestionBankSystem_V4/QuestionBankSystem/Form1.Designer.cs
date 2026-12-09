namespace QuestionBankSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            dashboardPanel = new FlowLayoutPanel();
            btnAddQuestion = new Button();
            btnDisplayQuestions = new Button();
            btnStatistics = new Button();
            btnTakeQuiz = new Button();
            btnExit = new Button();
            btnBackground = new Button();
            btnNetwork = new Button();
            btnLogout = new Button();
            dashboardPanel.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 21F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(760, 88);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Question Bank System";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dashboardPanel
            // 
            dashboardPanel.AutoScroll = true;
            dashboardPanel.Controls.Add(btnAddQuestion);
            dashboardPanel.Controls.Add(btnDisplayQuestions);
            dashboardPanel.Controls.Add(btnStatistics);
            dashboardPanel.Controls.Add(btnTakeQuiz);
            dashboardPanel.Controls.Add(btnBackground);
            dashboardPanel.Controls.Add(btnNetwork);
            dashboardPanel.Controls.Add(btnExit);
            dashboardPanel.Controls.Add(btnLogout);
            dashboardPanel.FlowDirection = FlowDirection.TopDown;
            dashboardPanel.Location = new Point(130, 98);
            dashboardPanel.Name = "dashboardPanel";
            dashboardPanel.Size = new Size(500, 430);
            dashboardPanel.TabIndex = 0;
            dashboardPanel.WrapContents = false;
            // 
            // btnAddQuestion
            // 
            btnAddQuestion.BackColor = Color.DarkSlateGray;
            btnAddQuestion.FlatStyle = FlatStyle.Flat;
            btnAddQuestion.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddQuestion.ForeColor = Color.White;
            btnAddQuestion.Location = new Point(0, 0);
            btnAddQuestion.Margin = new Padding(0, 0, 0, 10);
            btnAddQuestion.Name = "btnAddQuestion";
            btnAddQuestion.Size = new Size(480, 48);
            btnAddQuestion.TabIndex = 0;
            btnAddQuestion.Text = "Add Question";
            btnAddQuestion.UseVisualStyleBackColor = false;
            btnAddQuestion.Click += btnAddQuestion_Click;
            // 
            // btnDisplayQuestions
            // 
            btnDisplayQuestions.BackColor = Color.DarkSlateGray;
            btnDisplayQuestions.FlatStyle = FlatStyle.Flat;
            btnDisplayQuestions.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDisplayQuestions.ForeColor = Color.White;
            btnDisplayQuestions.Location = new Point(0, 58);
            btnDisplayQuestions.Margin = new Padding(0, 0, 0, 10);
            btnDisplayQuestions.Name = "btnDisplayQuestions";
            btnDisplayQuestions.Size = new Size(480, 48);
            btnDisplayQuestions.TabIndex = 1;
            btnDisplayQuestions.Text = "Display Questions";
            btnDisplayQuestions.UseVisualStyleBackColor = false;
            btnDisplayQuestions.Click += btnDisplayQuestions_Click;
            // 
            // btnStatistics
            // 
            btnStatistics.BackColor = Color.DarkSlateGray;
            btnStatistics.FlatStyle = FlatStyle.Flat;
            btnStatistics.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStatistics.ForeColor = Color.White;
            btnStatistics.Location = new Point(0, 116);
            btnStatistics.Margin = new Padding(0, 0, 0, 10);
            btnStatistics.Name = "btnStatistics";
            btnStatistics.Size = new Size(480, 48);
            btnStatistics.TabIndex = 2;
            btnStatistics.Text = "Question Statistics";
            btnStatistics.UseVisualStyleBackColor = false;
            btnStatistics.Click += btnStatistics_Click;
            // 
            // btnTakeQuiz
            // 
            btnTakeQuiz.BackColor = Color.DarkSlateGray;
            btnTakeQuiz.FlatStyle = FlatStyle.Flat;
            btnTakeQuiz.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTakeQuiz.ForeColor = Color.White;
            btnTakeQuiz.Location = new Point(0, 174);
            btnTakeQuiz.Margin = new Padding(0, 0, 0, 10);
            btnTakeQuiz.Name = "btnTakeQuiz";
            btnTakeQuiz.Size = new Size(480, 48);
            btnTakeQuiz.TabIndex = 3;
            btnTakeQuiz.Text = "Take a Quiz";
            btnTakeQuiz.UseVisualStyleBackColor = false;
            btnTakeQuiz.Click += btnTakeQuiz_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.DarkSlateGray;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(0, 348);
            btnExit.Margin = new Padding(0, 0, 0, 10);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(480, 48);
            btnExit.TabIndex = 4;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // btnBackground
            // 
            btnBackground.BackColor = Color.DarkSlateGray;
            btnBackground.FlatStyle = FlatStyle.Flat;
            btnBackground.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBackground.ForeColor = Color.White;
            btnBackground.Location = new Point(0, 232);
            btnBackground.Margin = new Padding(0, 0, 0, 10);
            btnBackground.Name = "btnBackground";
            btnBackground.Size = new Size(480, 48);
            btnBackground.TabIndex = 5;
            btnBackground.Text = "Background Tasks\r\n";
            btnBackground.UseVisualStyleBackColor = false;
            btnBackground.Click += btnBackground_Click;
            // 
            // btnNetwork
            // 
            btnNetwork.BackColor = Color.DarkSlateGray;
            btnNetwork.FlatStyle = FlatStyle.Flat;
            btnNetwork.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNetwork.ForeColor = Color.White;
            btnNetwork.Location = new Point(0, 290);
            btnNetwork.Margin = new Padding(0, 0, 0, 10);
            btnNetwork.Name = "btnNetwork";
            btnNetwork.Size = new Size(480, 48);
            btnNetwork.TabIndex = 6;
            btnNetwork.Text = "Connect to Question Bank\r\n";
            btnNetwork.UseVisualStyleBackColor = false;
            btnNetwork.Click += btnNetwork_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.Gray;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(0, 406);
            btnLogout.Margin = new Padding(0, 0, 0, 10);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(480, 48);
            btnLogout.TabIndex = 7;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(760, 560);
            Controls.Add(dashboardPanel);
            Controls.Add(lblTitle);
            MinimumSize = new Size(776, 599);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Question Bank System";
            dashboardPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #region Windows Form Designer generated code fields
        private Label lblTitle;
        private FlowLayoutPanel dashboardPanel;
        private Button btnAddQuestion;
        private Button btnDisplayQuestions;
        private Button btnExit;
        private Button btnTakeQuiz;
        private Button btnStatistics;
        private Button btnLogout;
        private Button btnBackground;
        private Button btnNetwork;
        #endregion
    }
}
