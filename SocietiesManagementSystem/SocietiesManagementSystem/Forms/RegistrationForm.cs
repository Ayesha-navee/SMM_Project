using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SocietiesManagementSystem.DataAccess;

namespace SocietiesManagementSystem.Forms
{
    public class RegistrationForm : Form
    {
        private TextBox txtFullName;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private ComboBox cmbRole;
        private Button btnRegister;
        private Button btnCancel;
        private Label lblMessage;

        public RegistrationForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Register - Societies Management System";
            this.Size = new Size(400, 350);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label { Text = "Create an Account", Font = new Font("Arial", 14, FontStyle.Bold), AutoSize = true, Location = new Point(110, 20) };
            
            Label lblName = new Label { Text = "Full Name:", Location = new Point(50, 70), AutoSize = true };
            txtFullName = new TextBox { Location = new Point(130, 70), Width = 200 };

            Label lblEmail = new Label { Text = "Email:", Location = new Point(50, 110), AutoSize = true };
            txtEmail = new TextBox { Location = new Point(130, 110), Width = 200 };

            Label lblPassword = new Label { Text = "Password:", Location = new Point(50, 150), AutoSize = true };
            txtPassword = new TextBox { Location = new Point(130, 150), Width = 200, PasswordChar = '*' };

            Label lblRole = new Label { Text = "Role:", Location = new Point(50, 190), AutoSize = true };
            cmbRole = new ComboBox { Location = new Point(130, 190), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new string[] { "Student", "SocietyHead" });
            cmbRole.SelectedIndex = 0;

            btnRegister = new Button { Text = "Register", Location = new Point(130, 240), Width = 90 };
            btnRegister.Click += BtnRegister_Click;

            btnCancel = new Button { Text = "Cancel", Location = new Point(240, 240), Width = 90 };
            btnCancel.Click += (s, e) => this.Close();

            lblMessage = new Label { Location = new Point(50, 280), AutoSize = true, ForeColor = Color.Red };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblName);
            this.Controls.Add(txtFullName);
            this.Controls.Add(lblEmail);
            this.Controls.Add(txtEmail);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(lblRole);
            this.Controls.Add(cmbRole);
            this.Controls.Add(btnRegister);
            this.Controls.Add(btnCancel);
            this.Controls.Add(lblMessage);
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFullName.Text) || string.IsNullOrEmpty(txtEmail.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                lblMessage.Text = "All fields are required.";
                return;
            }

            try
            {
                string query = "INSERT INTO Users (FullName, Email, PasswordHash, Role) VALUES (@Name, @Email, @Password, @Role)";
                SqlParameter[] parameters = {
                    new SqlParameter("@Name", txtFullName.Text.Trim()),
                    new SqlParameter("@Email", txtEmail.Text.Trim()),
                    new SqlParameter("@Password", txtPassword.Text.Trim()),
                    new SqlParameter("@Role", cmbRole.SelectedItem.ToString())
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                MessageBox.Show("Registration successful! You can now log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: Email might already exist or DB is offline.";
            }
        }
    }
}
