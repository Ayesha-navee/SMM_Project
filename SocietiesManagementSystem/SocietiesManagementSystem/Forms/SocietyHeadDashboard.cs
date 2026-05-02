using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SocietiesManagementSystem.DataAccess;
using SocietiesManagementSystem.Models;

namespace SocietiesManagementSystem.Forms
{
    public class SocietyHeadDashboard : Form
    {
        private TabControl tabControl;
        private DataGridView dgvMemberships;
        private DataGridView dgvEvents;
        private int MySocietyID = -1;

        public SocietyHeadDashboard()
        {
            InitializeComponent();
            LoadSocietyInfo();
            LoadData();
        }

        private void LoadSocietyInfo()
        {
            if (Session.CurrentUser != null)
            {
                var dt = DatabaseHelper.ExecuteQuery($"SELECT SocietyID FROM Societies WHERE HeadID = {Session.CurrentUser.UserID}");
                if (dt.Rows.Count > 0)
                {
                    MySocietyID = Convert.ToInt32(dt.Rows[0]["SocietyID"]);
                }
            }
        }

        private void InitializeComponent()
        {
            this.Text = $"Society Head Dashboard - Welcome {Session.CurrentUser?.FullName}";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            tabControl = new TabControl { Dock = DockStyle.Fill };

            // Manage Memberships Tab
            TabPage tabMemberships = new TabPage("Manage Requests");
            dgvMemberships = new DataGridView { Dock = DockStyle.Top, Height = 450, AllowUserToAddRows = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            Button btnApproveMember = new Button { Text = "Approve Member", Location = new Point(20, 470), Width = 120 };
            btnApproveMember.Click += BtnApproveMember_Click;
            Button btnRejectMember = new Button { Text = "Reject Member", Location = new Point(160, 470), Width = 120 };
            btnRejectMember.Click += BtnRejectMember_Click;
            
            tabMemberships.Controls.Add(dgvMemberships);
            tabMemberships.Controls.Add(btnApproveMember);
            tabMemberships.Controls.Add(btnRejectMember);

            // Manage Events Tab
            TabPage tabEvents = new TabPage("Manage Events");
            dgvEvents = new DataGridView { Dock = DockStyle.Top, Height = 400, AllowUserToAddRows = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            
            Button btnCreateEvent = new Button { Text = "Create Event", Location = new Point(20, 420), Width = 120 };
            btnCreateEvent.Click += BtnCreateEvent_Click;

            tabEvents.Controls.Add(dgvEvents);
            tabEvents.Controls.Add(btnCreateEvent);

            tabControl.TabPages.Add(tabMemberships);
            tabControl.TabPages.Add(tabEvents);

            this.Controls.Add(tabControl);
        }

        private void LoadData()
        {
            if (MySocietyID != -1)
            {
                dgvMemberships.DataSource = DatabaseHelper.ExecuteQuery(
                    $"SELECT m.MembershipID, u.FullName, u.Email, m.Status, m.AppliedDate " +
                    $"FROM Memberships m INNER JOIN Users u ON m.UserID = u.UserID " +
                    $"WHERE m.SocietyID = {MySocietyID}");

                dgvEvents.DataSource = DatabaseHelper.ExecuteQuery(
                    $"SELECT EventID, Title, EventDate, Location, Status FROM Events WHERE SocietyID = {MySocietyID}");
            }
        }

        private void BtnApproveMember_Click(object sender, EventArgs e)
        {
            if (dgvMemberships.SelectedRows.Count > 0)
            {
                int membershipId = Convert.ToInt32(dgvMemberships.SelectedRows[0].Cells["MembershipID"].Value);
                DatabaseHelper.ExecuteNonQuery($"UPDATE Memberships SET Status = 'Approved' WHERE MembershipID = {membershipId}");
                LoadData();
            }
        }

        private void BtnRejectMember_Click(object sender, EventArgs e)
        {
            if (dgvMemberships.SelectedRows.Count > 0)
            {
                int membershipId = Convert.ToInt32(dgvMemberships.SelectedRows[0].Cells["MembershipID"].Value);
                DatabaseHelper.ExecuteNonQuery($"UPDATE Memberships SET Status = 'Rejected' WHERE MembershipID = {membershipId}");
                LoadData();
            }
        }

        private void BtnCreateEvent_Click(object sender, EventArgs e)
        {
            if (MySocietyID == -1)
            {
                MessageBox.Show("You don't have an approved society yet. Admin must assign/approve one first.");
                return;
            }

            string title = Prompt.ShowDialog("Enter Event Title:", "New Event");
            string location = Prompt.ShowDialog("Enter Location:", "New Event");
            
            if (!string.IsNullOrEmpty(title) && !string.IsNullOrEmpty(location))
            {
                string query = "INSERT INTO Events (SocietyID, Title, Description, EventDate, Location, Status) VALUES (@SocietyID, @Title, @Desc, @Date, @Location, 'Pending')";
                SqlParameter[] parameters = {
                    new SqlParameter("@SocietyID", MySocietyID),
                    new SqlParameter("@Title", title),
                    new SqlParameter("@Desc", "New Event Description"),
                    new SqlParameter("@Date", DateTime.Now.AddDays(7)),
                    new SqlParameter("@Location", location)
                };
                DatabaseHelper.ExecuteNonQuery(query, parameters);
                MessageBox.Show("Event created and pending admin approval.");
                LoadData();
            }
        }
    }

    public static class Prompt
    {
        public static string ShowDialog(string text, string caption)
        {
            Form prompt = new Form()
            {
                Width = 400,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterScreen
            };
            Label textLabel = new Label() { Left = 50, Top = 20, Text = text, AutoSize = true };
            TextBox textBox = new TextBox() { Left = 50, Top = 50, Width = 280 };
            Button confirmation = new Button() { Text = "Ok", Left = 230, Width = 100, Top = 80, DialogResult = DialogResult.OK };
            confirmation.Click += (sender, e) => { prompt.Close(); };
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation;

            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : "";
        }
    }
}
