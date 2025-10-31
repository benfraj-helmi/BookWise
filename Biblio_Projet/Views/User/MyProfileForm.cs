using System;
using System.Windows.Forms;
using Biblio_Projet.Controllers;
using Biblio_Projet.Services;

namespace Biblio_Projet.Views.User
{
    public partial class MyProfileForm : Form
    {
        private UserController _userController;
        private Users _currentUser;  // To store the current user

        // Constructor modified to accept only username
        public MyProfileForm(string username)
        {
            InitializeComponent();
            _userController = new UserController();

            // Fetch the user by username
            _currentUser = _userController.GetUserByUsername(username);

            if (_currentUser != null)
            {
                // Display the user info
                txtFirstName.Text = _currentUser.FirstName;
                txtLastName.Text = _currentUser.LastName;
                txtAge.Text = _currentUser.Age.ToString();
                txtUsername.Text = _currentUser.Username;
                txtRole.Text = _currentUser.Role;  // Role is read-only
            }
            else
            {
                MessageBox.Show("Utilisateur non trouvé.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();  // Close the form if user is not found
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Validate the input fields
            if (string.IsNullOrEmpty(txtFirstName.Text) || string.IsNullOrEmpty(txtLastName.Text) || string.IsNullOrEmpty(txtAge.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Parse age
            if (!int.TryParse(txtAge.Text, out int age))
            {
                MessageBox.Show("L'âge doit être un nombre entier.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Check if the username already exists
            if (_userController.DoesUsernameExist(txtUsername.Text) && txtUsername.Text != _currentUser.Username)
            {
                MessageBox.Show("Le nom d'utilisateur existe déjà. Veuillez en choisir un autre.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Update user
            _userController.UpdateUser(_currentUser.UserId, txtFirstName.Text, txtLastName.Text, age, txtUsername.Text);
        }
    }
}
