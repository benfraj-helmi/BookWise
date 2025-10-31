using Biblio_Projet.Controllers;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Biblio_Projet.Views
{
    public partial class ViewTransactionsForm : Form
    {
        private TransactionController _transactionController;
        private UserController _userController;

        public ViewTransactionsForm()
        {
            InitializeComponent();
            _transactionController = new TransactionController();
            _userController = new UserController();
        }

        private void ViewTransactionsForm_Load(object sender, EventArgs e)
        {
            LoadUsernames();
            LoadAllTransactions(); // Affiche tout au chargement
        }

        private void LoadUsernames()
        {
            var users = _userController.GetAllUsers();
            cmbUsername.Items.Clear();
            foreach (var user in users)
            {
                cmbUsername.Items.Add(user.Username);
            }
        }

        private void LoadAllTransactions()
        {
            var transactions = _transactionController.GetAllTransactions();
            DisplayTransactions(transactions);
        }
        private void btnAfficherTout_Click(object sender, EventArgs e)
        {
            LoadAllTransactions();
        }

        private void btnAfficherTransactions_Click(object sender, EventArgs e)
        {
            if (cmbUsername.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un utilisateur.");
                return;
            }

            string username = cmbUsername.SelectedItem.ToString();
            var transactions = _transactionController.GetTransactionsByUsername(username);
            if (transactions != null && transactions.Any())
            {
                DisplayTransactions(transactions);
            }
            else
            {
                MessageBox.Show("Aucune transaction trouvée pour cet utilisateur.");
                dataGridViewTransactions.Rows.Clear();
            }
        }

        private void DisplayTransactions(IQueryable<Transactions> transactions)
        {
            dataGridViewTransactions.Rows.Clear();

            foreach (var transaction in transactions)
            {
                string username = _userController.GetUserByUsernameById(transaction.UserId);
                var book = _transactionController.GetBookById(transaction.BookId);

                dataGridViewTransactions.Rows.Add(
    username,
    book.Title,
    transaction.TransactionId,
    transaction.BookId,
    transaction.BorrowedDate?.ToShortDateString() ?? "Inconnue",
    transaction.ReturnDate?.ToShortDateString() ?? "Non retourné"
);

            }
        }
    }
}
