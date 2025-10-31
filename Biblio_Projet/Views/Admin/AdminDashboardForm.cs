using Biblio_Projet.Views;
using Biblio_Projet.Views.Index;
using System;
using System.Windows.Forms;

namespace Biblio_Projet.Admin
{
    public partial class AdminDashboardForm : Form
    {
        public AdminDashboardForm()
        {
            InitializeComponent();
        }

        private void btnManageUsers_Click(object sender, EventArgs e)
        {
            ManageUsersForm manageUsersForm = new ManageUsersForm();
            manageUsersForm.ShowDialog();
        }

        private void btnManageBooks_Click(object sender, EventArgs e)
        {
            ManageBooksForm manageBooksForm = new ManageBooksForm();
            manageBooksForm.ShowDialog();
        }

        private void btnViewTransactions_Click(object sender, EventArgs e)
        {
            ViewTransactionsForm viewTransactionsForm = new ViewTransactionsForm();
            viewTransactionsForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm loginform = new LoginForm();
            this.Hide();
            loginform.ShowDialog();
        }
    }
}
