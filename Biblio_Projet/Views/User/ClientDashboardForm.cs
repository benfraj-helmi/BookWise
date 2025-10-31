using System;
using System.Windows.Forms;
using Biblio_Projet.Controllers;
using Biblio_Projet.Views;
using Biblio_Projet.Views.Index;
using Biblio_Projet.Views.User;

namespace Biblio_Projet.User
{
    public partial class ClientDashboardForm : Form
    {
        private TransactionController _transactionController;
        private UserController _userController;
        private string _username;

        public ClientDashboardForm(string username)
        {
            InitializeComponent();
            _transactionController = new TransactionController();
            _userController = new UserController();
            _username = username;

            lblWelcome.Text = $"Welcome, {_username}!";
        }

        private void btnViewTransactions_Click(object sender, EventArgs e)
        {
            Transaction transaction= new Transaction(_username);
            transaction.Show();
        }

        private void btnEditProfile_Click(object sender, EventArgs e)
        {
            MyProfileForm profileForm = new MyProfileForm(_username);
            profileForm.Show();
        }

        private void btnBorrowBook_Click(object sender, EventArgs e)
        {
            BorrowBookForm borrowForm = new BorrowBookForm(_username);
            borrowForm.Show();
        }

        private void btnReturnBook_Click(object sender, EventArgs e)
        {
            ReturnBookForm returnForm = new ReturnBookForm(_username);
            returnForm.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("You have logged out.", "Logout", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoginForm login = new LoginForm();
            this.Hide();
            login.Show();
        }
    }
}
