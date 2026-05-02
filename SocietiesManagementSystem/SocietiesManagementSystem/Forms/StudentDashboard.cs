using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SocietiesManagementSystem.DataAccess;
using SocietiesManagementSystem.Models;

namespace SocietiesManagementSystem.Forms
{
    public class StudentDashboard : Form
    {
        private TabControl tabControl;
        private DataGridView dgvSocieties;
        private DataGridView dgvMySocieties;
        private DataGridView dgvEvents;

        public StudentDashboard()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = $"Student Dashboard - Welcome {Session.CurrentUser?.FullName}";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            tabControl = new TabControl { Dock = DockStyle.Fill };

            // Browse Societies Tab
            TabPage tabBrowseSocieties = new TabPage("Browse Societies");
            dgvSocieties = new DataGridView { Dock = DockStyle.Top, Height = 450, AllowUserToAddRows = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            Button btnJoinSociety = new Button { Text = "Apply to Join", Location = new Point(20, 470), Width = 120 };
            btnJoinSociety.Click += BtnJoinSociety_Click;
            
            tabBrowseSocieties.Controls.Add(dgvSocieties);
            tabBrowseSocieties.Controls.Add(btnJoinSociety);

            // My Societies Tab
            TabPage tabMySocieties = new TabPage("My Societies");
            dgvMySocieties = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, ReadOnly = true };
            tabMySocieties.Controls.Add(dgvMySocieties);

            // Events Tab
            TabPage tabEvents = new TabPage("Upcoming Events");
            dgvEvents = new DataGridView { Dock = DockStyle.Top, Height = 450, AllowUserToAddRows = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            Button btnRegisterEvent = new Button { Text = "Register for Event", Location = new Point(20, 470), Width = 150 };
            btnRegisterEvent.Click += BtnRegisterEvent_Click;

            tabEvents.Controls.Add(dgvEvents);
            tabEvents.Controls.Add(btnRegisterEvent);

            tabControl.TabPages.Add(tabBrowseSocieties);
            tabControl.TabPages.Add(tabMySocieties);
            tabControl.TabPages.Add(tabEvents);

            this.Controls.Add(tabControl);
        }

        private void LoadData()
        {
            dgvSocieties.DataSource = DatabaseHelper.ExecuteQuery("SELECT SocietyID, Name, Description, Status FROM Societies WHERE Status = 'Approved'");
            
            if (Session.CurrentUser != null)
            {
                dgvMySocieties.DataSource = DatabaseHelper.ExecuteQuery(
                    $"SELECT s.Name, m.Status, m.AppliedDate FROM Memberships m INNER JOIN Societies s ON m.SocietyID = s.SocietyID WHERE m.UserID = {Session.CurrentUser.UserID}");
            }

            dgvEvents.DataSource = DatabaseHelper.ExecuteQuery("SELECT EventID, Title, Description, EventDate, Location FROM Events WHERE Status = 'Approved'");
        }

        private void BtnJoinSociety_Click(object sender, EventArgs e)
        {
            if (dgvSocieties.SelectedRows.Count > 0 && Session.CurrentUser != null)
            {
                int societyId = Convert.ToInt32(dgvSocieties.SelectedRows[0].Cells["SocietyID"].Value);
                try
                {
                    DatabaseHelper.ExecuteNonQuery($"INSERT INTO Memberships (UserID, SocietyID) VALUES ({Session.CurrentUser.UserID}, {societyId})");
                    MessageBox.Show("Membership request sent!");
                    LoadData();
                }
                catch (Exception)
                {
                    MessageBox.Show("You have already applied to this society.");
                }
            }
        }

        private void BtnRegisterEvent_Click(object sender, EventArgs e)
        {
            if (dgvEvents.SelectedRows.Count > 0 && Session.CurrentUser != null)
            {
                int eventId = Convert.ToInt32(dgvEvents.SelectedRows[0].Cells["EventID"].Value);
                try
                {
                    DatabaseHelper.ExecuteNonQuery($"INSERT INTO EventRegistrations (EventID, UserID) VALUES ({eventId}, {Session.CurrentUser.UserID})");
                    MessageBox.Show("Registered for event successfully!");
                }
                catch (Exception)
                {
                    MessageBox.Show("You are already registered for this event.");
                }
            }
        }
    }
}
