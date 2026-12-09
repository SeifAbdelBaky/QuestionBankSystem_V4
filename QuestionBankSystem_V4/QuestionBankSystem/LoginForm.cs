using System;
using System.Windows.Forms;

namespace QuestionBankSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm() { InitializeComponent(); }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Enter your username and password.");
                return;
            }
            try
            {
                AppData.CurrentUser = DatabaseHelper.Login(txtUsername.Text.Trim(), txtPassword.Text);
                if (AppData.CurrentUser == null)
                {
                    MessageBox.Show("Incorrect username or password.");
                    return;
                }
                Hide();
                using (Form1 mainForm = new Form1()) mainForm.ShowDialog();
                Show();
                txtPassword.Clear();
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to sign in: " + ex.Message);
            }
        }

        private void RegisterButton_Click(object sender, EventArgs e)
        {
            using (RegisterForm form = new RegisterForm()) form.ShowDialog();
        }
    }
}
