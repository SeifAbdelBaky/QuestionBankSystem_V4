using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuestionBankSystem
{
    public partial class Form3 : Form
    {
        private Form1? mainForm;
        private DataTable questionsTable = new DataTable();
        private BindingSource questionBinding = new BindingSource();

        public Form3() { InitializeComponent(); }
        public Form3(Form1 mainForm) : this() { this.mainForm = mainForm; }

        private void Form3_Load(object sender, EventArgs e) { LoadQuestions(); }

        private void LoadQuestions(string search = "", string subject = "", string difficulty = "")
        {
            try
            {
                DataSet dataSet = DatabaseHelper.GetQuestionsDataSet(search, subject, difficulty);
                questionsTable = dataSet.Tables["Questions"] ?? new DataTable();
                questionBinding.DataSource = questionsTable;
                gridQuestions.DataSource = questionBinding;
                if (gridQuestions.Columns["QuestionID"] != null)
                    gridQuestions.Columns["QuestionID"].Visible = false;
                if (gridQuestions.Columns["CorrectAnswer"] != null)
                    gridQuestions.Columns["CorrectAnswer"].Visible = false;
                if (gridQuestions.Columns["Option1"] != null) gridQuestions.Columns["Option1"].Visible = false;
                if (gridQuestions.Columns["Option2"] != null) gridQuestions.Columns["Option2"].Visible = false;
                if (gridQuestions.Columns["Option3"] != null) gridQuestions.Columns["Option3"].Visible = false;
                if (gridQuestions.Columns["Option4"] != null) gridQuestions.Columns["Option4"].Visible = false;
                lblDetails.Text = "Records loaded from SQL Server: " + questionsTable.Rows.Count;
            }
            catch (SqlException ex) { MessageBox.Show("Database error: " + ex.Message); }
            catch (Exception ex) { MessageBox.Show("Unable to load questions: " + ex.Message); }
        }

        private Question? GetSelectedQuestion()
        {
            if (gridQuestions.CurrentRow == null || gridQuestions.CurrentRow.IsNewRow) return null;
            DataGridViewRow row = gridQuestions.CurrentRow;
            return new Question
            {
                QuestionID = Convert.ToInt32(row.Cells["QuestionID"].Value),
                QuestionText = Convert.ToString(row.Cells["QuestionText"].Value) ?? "",
                Subject = Convert.ToString(row.Cells["Subject"].Value) ?? "",
                Difficulty = Convert.ToString(row.Cells["Difficulty"].Value) ?? "",
                Option1 = Convert.ToString(row.Cells["Option1"].Value) ?? "",
                Option2 = Convert.ToString(row.Cells["Option2"].Value) ?? "",
                Option3 = Convert.ToString(row.Cells["Option3"].Value) ?? "",
                Option4 = Convert.ToString(row.Cells["Option4"].Value) ?? "",
                CorrectAnswer = Convert.ToString(row.Cells["CorrectAnswer"].Value) ?? ""
            };
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text.Trim() == "") { MessageBox.Show("Please enter a search word."); return; }
            LoadQuestions(txtSearch.Text.Trim());
            if (questionsTable.Rows.Count == 0) MessageBox.Show("Question not found.");
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbSubject.SelectedIndex = -1;
            cmbDifficulty.SelectedIndex = -1;
            LoadQuestions();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (cmbSubject.SelectedIndex == -1 || cmbDifficulty.SelectedIndex == -1)
            { MessageBox.Show("Please select subject and difficulty."); return; }
            LoadQuestions("", cmbSubject.Text, cmbDifficulty.Text);
            if (questionsTable.Rows.Count == 0) MessageBox.Show("No questions found.");
        }

        private void lstQuestions_SelectedIndexChanged(object? sender, EventArgs e) { }

        private void btnEdit_Click(object? sender, EventArgs e)
        {
            Question? selected = GetSelectedQuestion();
            if (selected == null) { MessageBox.Show("Please select a question."); return; }
            using (Form2 form = new Form2(selected)) form.ShowDialog();
            LoadQuestions(txtSearch.Text.Trim(),
                cmbSubject.SelectedIndex >= 0 ? cmbSubject.Text : "",
                cmbDifficulty.SelectedIndex >= 0 ? cmbDifficulty.Text : "");
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            Question? selected = GetSelectedQuestion();
            if (selected == null) { MessageBox.Show("Please select a question."); return; }
            if (MessageBox.Show("Delete this question?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                if (DatabaseHelper.DeleteQuestion(selected.QuestionID))
                    MessageBox.Show("Question deleted successfully.");
                LoadQuestions();
            }
            catch (SqlException ex) { MessageBox.Show("Database error: " + ex.Message); }
            catch (Exception ex) { MessageBox.Show("Unable to delete question: " + ex.Message); }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            mainForm?.Show();
            Close();
        }
    }
}
