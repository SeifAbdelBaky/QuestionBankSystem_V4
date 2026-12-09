using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuestionBankSystem
{
    public partial class Form5 : Form
    {
        private List<Question> questions = new List<Question>();
        private DataTable answers = new DataTable();
        private int currentQuestionIndex;
        private int score;

        public Form5() { InitializeComponent(); }
        public Form5(List<Question> questions) : this()
        {
            this.questions = questions;
            answers.Columns.Add("QuestionID", typeof(int));
            answers.Columns.Add("SelectedAnswer", typeof(string));
            answers.Columns.Add("IsCorrect", typeof(bool));
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            currentQuestionIndex = 0;
            score = 0;
            if (questions.Count == 0) { MessageBox.Show("There are no questions in this quiz."); Close(); return; }
            ShowCurrentQuestion();
        }

        private void ShowCurrentQuestion()
        {
            Question question = questions[currentQuestionIndex];
            lblQuestion.Text = question.QuestionText;
            rdoOption1.Text = question.Option1;
            rdoOption2.Text = question.Option2;
            rdoOption3.Text = question.Option3;
            rdoOption4.Text = question.Option4;
            rdoOption1.Checked = false;
            rdoOption2.Checked = false;
            rdoOption3.Checked = false;
            rdoOption4.Checked = false;
            lblProgress.Text = "Question " + (currentQuestionIndex + 1) + " of " + questions.Count;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (!rdoOption1.Checked && !rdoOption2.Checked && !rdoOption3.Checked && !rdoOption4.Checked)
            { MessageBox.Show("Please select an answer."); return; }
            string selectedAnswer = rdoOption1.Checked ? "Option 1" :
                rdoOption2.Checked ? "Option 2" : rdoOption3.Checked ? "Option 3" : "Option 4";
            bool isCorrect = selectedAnswer == questions[currentQuestionIndex].CorrectAnswer;
            if (isCorrect) score++;
            answers.Rows.Add(questions[currentQuestionIndex].QuestionID, selectedAnswer, isCorrect);

            if (currentQuestionIndex < questions.Count - 1)
            {
                currentQuestionIndex++;
                ShowCurrentQuestion();
            }
            else
            {
                try
                {
                    if (AppData.CurrentUser != null)
                        DatabaseHelper.SaveQuizAttempt(AppData.CurrentUser.UserID, score, questions.Count, new DataTable(), answers);
                    using (ResultForm result = new ResultForm(score, questions.Count)) result.ShowDialog();
                    Close();
                }
                catch (SqlException ex) { MessageBox.Show("Your score was calculated, but saving the attempt failed: " + ex.Message); }
                catch (Exception ex) { MessageBox.Show("Unable to save quiz result: " + ex.Message); }
            }
        }

        private void btnBack_Click(object sender, EventArgs e) { Close(); }
    }
}
