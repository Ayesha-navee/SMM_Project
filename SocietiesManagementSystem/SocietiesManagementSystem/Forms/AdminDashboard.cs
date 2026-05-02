using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SocietiesManagementSystem.DataAccess;
using SocietiesManagementSystem.Models;

namespace SocietiesManagementSystem.Forms
{
    public class AdminDashboard : Form
    {
        private TabControl tabControl;
        private DataGridView dgvSocieties;
        private DataGridView dgvStudents;

        public AdminDashboard()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = $"Admin Dashboard - Welcome {Session.CurrentUser?.FullName}";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            tabControl = new TabControl { Dock = DockStyle.Fill };

            // Societies Tab
            TabPage tabSocieties = new TabPage("Manage Societies");
            dgvSocieties = new DataGridView { Dock = DockStyle.Top, Height = 450, AllowUserToAddRows = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            Button btnApproveSociety = new Button { Text = "Approve Selected", Location = new Point(20, 470), Width = 120 };
            btnApproveSociety.Click += BtnApproveSociety_Click;
            Button btnSuspendSociety = new Button { Text = "Suspend Selected", Location = new Point(160, 470), Width = 120 };
            btnSuspendSociety.Click += BtnSuspendSociety_Click;
            
            tabSocieties.Controls.Add(dgvSocieties);
            tabSocieties.Controls.Add(btnApproveSociety);
            tabSocieties.Controls.Add(btnSuspendSociety);

            // Students Tab
            TabPage tabStudents = new TabPage("Manage Students");
            dgvStudents = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, ReadOnly = true };
            tabStudents.Controls.Add(dgvStudents);

            tabControl.TabPages.Add(tabSocieties);
            tabControl.TabPages.Add(tabStudents);

            this.Controls.Add(tabControl);
        }

        private void LoadData()
        {
            dgvSocieties.DataSource = DatabaseHelper.ExecuteQuery("SELECT SocietyID, Name, Description, Status, CreatedAt FROM Societies");
            dgvStudents.DataSource = DatabaseHelper.ExecuteQuery("SELECT UserID, FullName, Email, Role, CreatedAt FROM Users WHERE Role = 'Student'");
        }

        private void BtnApproveSociety_Click(object sender, EventArgs e)
        {
            if (dgvSocieties.SelectedRows.Count > 0)
            {
                int societyId = Convert.ToInt32(dgvSocieties.SelectedRows[0].Cells["SocietyID"].Value);
                DatabaseHelper.ExecuteNonQuery($"UPDATE Societies SET Status = 'Approved' WHERE SocietyID = {societyId}");
                LoadData();
            }
        }

        private void BtnSuspendSociety_Click(object sender, EventArgs e)
        {
            if (dgvSocieties.SelectedRows.Count > 0)
            {
                int societyId = Convert.ToInt32(dgvSocieties.SelectedRows[0].Cells["SocietyID"].Value);
                DatabaseHelper.ExecuteNonQuery($"UPDATE Societies SET Status = 'Suspended' WHERE SocietyID = {societyId}");
                LoadData();
            }
        }
    }
}
