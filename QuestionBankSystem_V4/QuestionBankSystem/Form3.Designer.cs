namespace QuestionBankSystem
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            lblSubject = new Label();
            cmbSubject = new ComboBox();
            lblDifficulty = new Label();
            cmbDifficulty = new ComboBox();
            lstQuestions = new ListBox();
            gridQuestions = new DataGridView();
            btnShowAll = new Button();
            btnBack = new Button();
            btnFilter = new Button();
            lblDetails = new Label();
            btnEdit = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)gridQuestions).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(52, 34);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(180, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Question Bank";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearch.Location = new Point(52, 113);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(122, 20);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Search Question";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(215, 110);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(300, 27);
            txtSearch.TabIndex = 2;
            // 
            // btnSearch
            // 
            btnSearch.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(627, 110);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 27);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubject.Location = new Point(52, 166);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(60, 20);
            lblSubject.TabIndex = 4;
            lblSubject.Text = "Subject";
            // 
            // cmbSubject
            // 
            cmbSubject.FormattingEnabled = true;
            cmbSubject.Items.AddRange(new object[] { "Computer Science", "Programming", "Database" });
            cmbSubject.Location = new Point(215, 163);
            cmbSubject.Name = "cmbSubject";
            cmbSubject.Size = new Size(121, 23);
            cmbSubject.TabIndex = 5;
            // 
            // lblDifficulty
            // 
            lblDifficulty.AutoSize = true;
            lblDifficulty.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDifficulty.Location = new Point(52, 212);
            lblDifficulty.Name = "lblDifficulty";
            lblDifficulty.Size = new Size(74, 20);
            lblDifficulty.TabIndex = 6;
            lblDifficulty.Text = "Difficulty";
            // 
            // cmbDifficulty
            // 
            cmbDifficulty.FormattingEnabled = true;
            cmbDifficulty.Items.AddRange(new object[] { "Easy", "Medium", "Hard" });
            cmbDifficulty.Location = new Point(215, 209);
            cmbDifficulty.Name = "cmbDifficulty";
            cmbDifficulty.Size = new Size(121, 23);
            cmbDifficulty.TabIndex = 7;
            // 
            // gridQuestions
            // 
            gridQuestions.AllowUserToAddRows = false;
            gridQuestions.AllowUserToDeleteRows = false;
            gridQuestions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridQuestions.ReadOnly = true;
            gridQuestions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridQuestions.MultiSelect = false;
            gridQuestions.Location = new Point(52, 260);
            gridQuestions.Name = "gridQuestions";
            gridQuestions.Size = new Size(780, 244);
            gridQuestions.TabIndex = 15;
            gridQuestions.Visible = true;
            // 
            // lstQuestions
            // 
            lstQuestions.FormattingEnabled = true;
            lstQuestions.Visible = false;
            lstQuestions.Location = new Point(52, 260);
            lstQuestions.Name = "lstQuestions";
            lstQuestions.Size = new Size(650, 244);
            lstQuestions.TabIndex = 8;
            lstQuestions.SelectedIndexChanged += lstQuestions_SelectedIndexChanged;
            // 
            // btnShowAll
            // 
            btnShowAll.Location = new Point(627, 522);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(75, 27);
            btnShowAll.TabIndex = 9;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = true;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(52, 522);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 27);
            btnBack.TabIndex = 10;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(627, 205);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(75, 27);
            btnFilter.TabIndex = 11;
            btnFilter.Text = "Filter";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // lblDetails
            // 
            lblDetails.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDetails.ForeColor = Color.DarkSlateGray;
            lblDetails.Location = new Point(52, 235);
            lblDetails.Name = "lblDetails";
            lblDetails.Size = new Size(650, 20);
            lblDetails.TabIndex = 12;
            lblDetails.Text = "Select a question to view its details.";
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.DarkSlateGray;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(415, 522);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(100, 27);
            btnEdit.TabIndex = 13;
            btnEdit.Text = "Edit Selected";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.DarkSlateGray;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(521, 522);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 27);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "Delete Selected";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 561);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(lblDetails);
            Controls.Add(btnFilter);
            Controls.Add(btnBack);
            Controls.Add(btnShowAll);
            Controls.Add(gridQuestions);
            Controls.Add(lstQuestions);
            Controls.Add(cmbDifficulty);
            Controls.Add(lblDifficulty);
            Controls.Add(cmbSubject);
            Controls.Add(lblSubject);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(lblTitle);
            Name = "Form3";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Question Bank";
            Load += Form3_Load;
            ((System.ComponentModel.ISupportInitialize)gridQuestions).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnSearch;
        private Label lblSubject;
        private ComboBox cmbSubject;
        private Label lblDifficulty;
        private ComboBox cmbDifficulty;
        private ListBox lstQuestions;
        private DataGridView gridQuestions;
        private Button btnShowAll;
        private Button btnBack;
        private Button btnFilter;
        private Label lblDetails;
        private Button btnEdit;
        private Button btnDelete;
    }
}
