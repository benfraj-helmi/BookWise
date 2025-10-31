using System;
using System.Linq;
using System.Windows.Forms;
using Biblio_Projet.Controllers;

namespace Biblio_Projet.Views
{
    public partial class ManageUsersForm : Form
    {
        private UserController _userController;

        public ManageUsersForm()
        {
            InitializeComponent();
            _userController = new UserController();
            txtPassword.PasswordChar = '*';
            cmbRole.Items.AddRange(new[] { "Admin", "Client" });
            LoadUsers();
        }

        private void LoadUsers()
        {
            var users = _userController.GetAllUsers();
            var displayUsers = users.Select(u => new
            {
                u.UserId,
                u.FirstName,
                u.LastName,
                u.Age,
                u.Username,
                Password = "*****",
                u.Role,
                u.CreatedDate
            }).ToList();
            dgvUsers.DataSource = displayUsers;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                string firstName = txtFirstName.Text;
                string lastName = txtLastName.Text;
                int age = int.Parse(txtAge.Text);
                string username = txtUsername.Text;
                string password = txtPassword.Text;
                string role = cmbRole.SelectedItem?.ToString();

                _userController.RegisterUser(firstName, lastName, age, username, password, role);
                LoadUsers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'enregistrement : " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 1)
            {
                int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["UserId"].Value);
                string firstName = txtFirstName.Text;
                string lastName = txtLastName.Text;
                int age = int.Parse(txtAge.Text);
                string username = txtUsername.Text;

                _userController.UpdateUser(userId, firstName, lastName, age, username);
                LoadUsers();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un utilisateur à modifier.");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["UserId"].Value);
                _userController.DeleteUser(userId);
                LoadUsers();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un utilisateur à supprimer.");
            }
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvUsers.Rows[e.RowIndex];

                txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
                txtLastName.Text = row.Cells["LastName"].Value.ToString();
                txtAge.Text = row.Cells["Age"].Value.ToString();
                txtUsername.Text = row.Cells["Username"].Value.ToString();
                txtPassword.Text = ""; // always hidden
                cmbRole.SelectedItem = row.Cells["Role"].Value.ToString();

                txtUsername.ReadOnly = true;
                txtPassword.ReadOnly = true;
                cmbRole.Enabled = false;
            }
        }

        private void ClearFields()
        {
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtAge.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "";
            cmbRole.SelectedIndex = -1;

            txtUsername.ReadOnly = false;
            txtPassword.ReadOnly = false;
            cmbRole.Enabled = true;
        }
    }
}
