using System;
using System.Windows.Forms;
using Biblio_Projet.Controllers;
using Biblio_Projet.Views.User;
using Biblio_Projet.Admin;
using Biblio_Projet.User;

namespace Biblio_Projet.Views.Index
{
    public partial class LoginForm : Form
    {
        private UserController _userController;

        public LoginForm()
        {
            InitializeComponent();
            _userController = new UserController();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            this.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string role;
            bool isLoggedIn = _userController.LoginUser(username, password, out role);

            if (isLoggedIn)
            {
                this.Hide();
                if (role == "Admin")
                {
                    new AdminDashboardForm().Show();
                }
                else if (role == "Client")
                {
                    new ClientDashboardForm(username).Show();
                }
            }
            else
            {
                MessageBox.Show("Échec de la connexion. Vérifiez vos identifiants.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            this.Hide();
            new RegistrationForm().Show();
        }
    }
}
