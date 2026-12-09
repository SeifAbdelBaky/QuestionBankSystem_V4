using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuestionBankSystem
{
    public partial class Form2 : Form
    {
        private Question? questionToEdit;
        private bool isEditing;

        public Form2() { InitializeComponent(); }

        public Form2(Question question) : this()
        {
            questionToEdit = question;
            isEditing = true;
            lblTitle.Text = "Edit Question";
            txtQuestion.Text = question.QuestionText;
            txtOption1.Text = question.Option1;
            txtOption2.Text = question.Option2;
            txtOption3.Text = question.Option3;
            txtOption4.Text = question.Option4;
            cmbSubject.SelectedItem = question.Subject;
            cmbDifficulty.SelectedItem = question.Difficulty;
            cmbCorrectAnswer.SelectedItem = question.CorrectAnswer;
            btnSave.Text = "Update";
        }

        private void btnBack_Click(object sender, EventArgs e) { Close(); }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtQuestion.Text.Trim() == "" || txtOption1.Text.Trim() == "" ||
                txtOption2.Text.Trim() == "" || txtOption3.Text.Trim() == "" || txtOption4.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the question and all four options.");
                return;
            }
            if (cmbSubject.SelectedIndex == -1 || cmbDifficulty.SelectedIndex == -1 || cmbCorrectAnswer.SelectedIndex == -1)
            {
                MessageBox.Show("Please select subject, difficulty and correct answer.");
                return;
            }

            Question q = questionToEdit ?? new Question();
            q.QuestionText = txtQuestion.Text.Trim();
            q.Option1 = txtOption1.Text.Trim();
            q.Option2 = txtOption2.Text.Trim();
            q.Option3 = txtOption3.Text.Trim();
            q.Option4 = txtOption4.Text.Trim();
            q.Subject = cmbSubject.Text;
            q.Difficulty = cmbDifficulty.Text;
            q.CorrectAnswer = cmbCorrectAnswer.Text;

            try
            {
                bool saved = isEditing ? DatabaseHelper.UpdateQuestion(q) : DatabaseHelper.SaveQuestion(q);
                if (!saved) { MessageBox.Show("No database record was changed."); return; }
                MessageBox.Show(isEditing ? "Question updated successfully." : "Question added successfully.");
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to save question: " + ex.Message);
            }
        }
    }
}
