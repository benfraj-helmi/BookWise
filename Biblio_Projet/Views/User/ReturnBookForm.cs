using System;
using System.Linq;
using System.Windows.Forms;
using Biblio_Projet.Controllers;
using Biblio_Projet;

namespace Biblio_Projet.Views
{
    public partial class ReturnBookForm : Form
    {
        private TransactionController _transactionController;
        private UserController _userController;
        private BookController _bookController;
        private string _username;
        private Users _user;

        public ReturnBookForm(string username)
        {
            InitializeComponent();
            _transactionController = new TransactionController();
            _userController = new UserController();
            _bookController = new BookController();
            _username = username;
        }

        private void ReturnBookForm_Load(object sender, EventArgs e)
        {
            _user = _userController.GetUserByUsername(_username);
            if (_user == null)
            {
                MessageBox.Show("Utilisateur introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            // Clear any existing columns
            dgvUnreturnedBooks.Columns.Clear();

            // Add required columns for the DataGridView
            dgvUnreturnedBooks.Columns.Add("Username", "Nom d'utilisateur");
            dgvUnreturnedBooks.Columns.Add("Title", "Titre");
            dgvUnreturnedBooks.Columns.Add("TransactionId", "ID Transaction");
            dgvUnreturnedBooks.Columns.Add("BookId", "ID Livre");
            dgvUnreturnedBooks.Columns.Add("BorrowedDate", "Date d'emprunt");
            dgvUnreturnedBooks.Columns.Add("ReturnDate", "Date de retour");

            LoadUnreturnedBooks();
        }

        private void LoadUnreturnedBooks()
        {
            dgvUnreturnedBooks.Rows.Clear(); // Vide la grille avant de remplir

            var unreturned = _transactionController.GetUnreturnedBooksByUser(_user.UserId).ToList();

            foreach (var transaction in unreturned)
            {
                var book = _transactionController.GetBookById(transaction.BookId);

                dgvUnreturnedBooks.Rows.Add(
                    _user.Username,
                    book?.Title ?? "Titre inconnu",
                    transaction.TransactionId,
                    transaction.BookId,
                    transaction.BorrowedDate?.ToShortDateString() ?? "Inconnue",
                    transaction.ReturnDate?.ToShortDateString() ?? "Non retourné"
                );
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dgvUnreturnedBooks.SelectedRows.Count > 0)
            {
                int transactionId = (int)dgvUnreturnedBooks.SelectedRows[0].Cells["TransactionId"].Value;

                if (_transactionController.ReturnBook(transactionId))
                {
                    MessageBox.Show("Livre retourné avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUnreturnedBooks();
                }
                else
                {
                    MessageBox.Show("Erreur lors du retour du livre.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
