using Biblio_Projet.Controllers;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Biblio_Projet.Views
{
    public partial class Transaction : Form
    {
        private TransactionController _transactionController;
        private UserController _userController;
        private string _username;

        public Transaction(string username)
        {
            InitializeComponent();
            _transactionController = new TransactionController();
            _userController = new UserController();
            _username = username;
        }

        private void Transaction_Load(object sender, EventArgs e)
        {
            this.Text = $"Transactions de {_username}";
            LoadUserTransactions();
        }

        private void LoadUserTransactions()
        {
            var transactions = _transactionController.GetTransactionsByUsername(_username);
            if (transactions != null && transactions.Any())
            {
                DisplayTransactions(transactions);
            }
            else
            {
                MessageBox.Show("Aucune transaction trouvée.");
                dataGridViewTransactions.Rows.Clear();
            }
        }

        private void DisplayTransactions(IQueryable<Transactions> transactions)
        {
            dataGridViewTransactions.Rows.Clear();

            foreach (var transaction in transactions)
            {
                var book = _transactionController.GetBookById(transaction.BookId);

                dataGridViewTransactions.Rows.Add(
                    _username,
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
