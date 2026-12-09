using System;
using System.Windows.Forms;

namespace QuestionBankSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            bool instructor = AppData.CurrentUser?.Role == "Instructor";
            Text = "Question Bank System - " + AppData.CurrentUser?.Role;
            lblTitle.Text = "Welcome " + AppData.CurrentUser?.Username;

            // The Designer controls all positions and sizes. Role-specific buttons
            // are only shown or hidden; FlowLayoutPanel automatically rearranges them.
            btnAddQuestion.Visible = instructor;
            btnDisplayQuestions.Visible = instructor;
            btnStatistics.Visible = instructor;
            btnTakeQuiz.Visible = !instructor;

            btnNetwork.Text = instructor
     ? "Question Bank TCP Server"
     : "Connect to Question Bank";
        }

        private void btnBackground_Click(object sender, EventArgs e)
        {
            using (BackgroundTasksForm form = new BackgroundTasksForm())
            {
                form.ShowDialog(this);
            }
        }

        private void btnNetwork_Click(object sender, EventArgs e)
        {
            bool instructor = AppData.CurrentUser?.Role == "Instructor";
            if (instructor)
            {
                using (NetworkServerForm form = new NetworkServerForm())
                {
                    form.ShowDialog(this);
                }
            }
            else
            {
                using (NetworkClientForm form = new NetworkClientForm())
                {
                    form.ShowDialog(this);
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e) { Application.Exit(); }

        private void btnDisplayQuestions_Click(object sender, EventArgs e)
        {
            using (Form3 form = new Form3(this))
            {
                Hide();
                form.ShowDialog();
                Show();
            }
        }

        private void btnAddQuestion_Click(object sender, EventArgs e)
        {
            using (Form2 form = new Form2()) form.ShowDialog(this);
        }

        private void btnTakeQuiz_Click(object sender, EventArgs e)
        {
            using (Form4 form = new Form4()) form.ShowDialog(this);
        }

        private void btnStatistics_Click(object sender, EventArgs e)
        {
            using (StatisticsForm form = new StatisticsForm()) form.ShowDialog(this);
        }

        private void btnLogout_Click(object sender, EventArgs e) { Close(); }
    }
}
