using System;
using System.Windows.Forms;
using Biblio_Projet.Controllers;

namespace Biblio_Projet.Views.Index
{
    public partial class RegistrationForm : Form
    {
        private UserController _userController;

        public RegistrationForm()
        {
            InitializeComponent();
            _userController = new UserController();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            int age;
            string role = "Client"; // rôle fixé automatiquement

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) ||
                string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) ||
                !int.TryParse(txtAge.Text.Trim(), out age))
            {
                MessageBox.Show("Veuillez remplir tous les champs correctement.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _userController.RegisterUser(firstName, lastName, age, username, password, role);
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            this.Hide();
            var loginForm = new LoginForm();
            loginForm.Show();
        }
    }
}
