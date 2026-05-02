using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SocietiesManagementSystem.DataAccess;
using SocietiesManagementSystem.Models;

namespace SocietiesManagementSystem.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtEmail;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;
        private Label lblMessage;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Login - Societies Management System";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label { Text = "Welcome to SMS", Font = new Font("Arial", 14, FontStyle.Bold), AutoSize = true, Location = new Point(110, 20) };
            
            Label lblEmail = new Label { Text = "Email:", Location = new Point(50, 70), AutoSize = true };
            txtEmail = new TextBox { Location = new Point(130, 70), Width = 200 };

            Label lblPassword = new Label { Text = "Password:", Location = new Point(50, 110), AutoSize = true };
            txtPassword = new TextBox { Location = new Point(130, 110), Width = 200, PasswordChar = '*' };

            btnLogin = new Button { Text = "Login", Location = new Point(130, 160), Width = 90 };
            btnLogin.Click += BtnLogin_Click;

            btnRegister = new Button { Text = "Register", Location = new Point(240, 160), Width = 90 };
            btnRegister.Click += BtnRegister_Click;

            lblMessage = new Label { Location = new Point(50, 200), AutoSize = true, ForeColor = Color.Red };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblEmail);
            this.Controls.Add(txtEmail);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);
            this.Controls.Add(btnRegister);
            this.Controls.Add(lblMessage);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Please enter both email and password.";
                return;
            }

            try
            {
                string query = "SELECT UserID, FullName, Email, Role FROM Users WHERE Email = @Email AND PasswordHash = @Password";
                SqlParameter[] parameters = {
                    new SqlParameter("@Email", email),
                    new SqlParameter("@Password", password) // In real app, use hashing
                };

                var dt = DatabaseHelper.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    Session.CurrentUser = new User
                    {
                        UserID = Convert.ToInt32(dt.Rows[0]["UserID"]),
                        FullName = dt.Rows[0]["FullName"].ToString(),
                        Email = dt.Rows[0]["Email"].ToString(),
                        Role = dt.Rows[0]["Role"].ToString()
                    };

                    this.Hide();
                    
                    if (Session.CurrentUser.Role == "Admin")
                    {
                        new AdminDashboard().ShowDialog();
                    }
                    else if (Session.CurrentUser.Role == "Student")
                    {
                        new StudentDashboard().ShowDialog();
                    }
                    else if (Session.CurrentUser.Role == "SocietyHead")
                    {
                        new SocietyHeadDashboard().ShowDialog();
                    }

                    this.Show(); // show login again when dashboard is closed
                    txtPassword.Clear();
                }
                else
                {
                    lblMessage.Text = "Invalid email or password.";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Database Error: " + ex.Message;
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            this.Hide();
            new RegistrationForm().ShowDialog();
            this.Show();
        }
    }
}
