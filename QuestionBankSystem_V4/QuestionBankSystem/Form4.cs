using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuestionBankSystem
{
    public partial class Form4 : Form
    {
        public Form4() { InitializeComponent(); }

        private void btnStartQuiz_Click(object sender, EventArgs e)
        {
            if (cmbSubject.SelectedIndex == -1 || cmbDifficulty.SelectedIndex == -1)
            { MessageBox.Show("Please select subject and difficulty."); return; }
            try
            {
                DataTable table = DatabaseHelper.GetQuestionsForQuiz(cmbSubject.Text, cmbDifficulty.Text);
                if (table.Rows.Count == 0)
                { MessageBox.Show("No questions available for the selected subject and difficulty."); return; }
                List<Question> quizQuestions = new List<Question>();
                foreach (DataRow row in table.Rows)
                {
                    quizQuestions.Add(new Question
                    {
                        QuestionID = Convert.ToInt32(row["QuestionID"]),
                        QuestionText = Convert.ToString(row["QuestionText"]) ?? "",
                        Subject = Convert.ToString(row["Subject"]) ?? "",
                        Difficulty = Convert.ToString(row["Difficulty"]) ?? "",
                        Option1 = Convert.ToString(row["Option1"]) ?? "",
                        Option2 = Convert.ToString(row["Option2"]) ?? "",
                        Option3 = Convert.ToString(row["Option3"]) ?? "",
                        Option4 = Convert.ToString(row["Option4"]) ?? "",
                        CorrectAnswer = Convert.ToString(row["CorrectAnswer"]) ?? ""
                    });
                }
                using (Form5 form = new Form5(quizQuestions)) form.ShowDialog();
            }
            catch (SqlException ex) { MessageBox.Show("Database error: " + ex.Message); }
            catch (Exception ex) { MessageBox.Show("Unable to start quiz: " + ex.Message); }
        }
    }
}
