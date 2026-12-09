using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuestionBankSystem
{
    public partial class RegisterForm : Form
    {
        public RegisterForm() { InitializeComponent(); }

        private void CmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isInstructor = cmbRole.Text == "Instructor";
            lblCode.Visible = isInstructor;
            txtInstructorCode.Visible = isInstructor;
        }

        private void CreateButton_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            if (username == "" || txtPassword.Text == "" || txtConfirmPassword.Text == "" || cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show("Please complete all fields and select a role.");
                return;
            }
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }
            if (cmbRole.Text == "Instructor" && txtInstructorCode.Text != AppData.InstructorCode)
            {
                MessageBox.Show("Incorrect instructor code.");
                return;
            }
            try
            {
                if (DatabaseHelper.UsernameExists(username))
                {
                    MessageBox.Show("This username already exists.");
                    return;
                }
                DatabaseHelper.RegisterUser(username, txtPassword.Text, cmbRole.Text);
                MessageBox.Show("Account created successfully.");
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Registration", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to create account: " + ex.Message);
            }
        }

        private void CancelButton_Click(object sender, EventArgs e) { Close(); }
    }
}
