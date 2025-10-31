using System;
using System.Linq;
using System.Windows.Forms;
using Biblio_Projet.Controllers;

namespace Biblio_Projet
{
    public partial class BorrowBookForm : Form
    {
        private string _username; // Username passed as a parameter
        private UserController _userController;
        private BookController _bookController;
        private TransactionController _transactionController;

        public BorrowBookForm(string username)
        {
            InitializeComponent();
            _username = username;
            _userController = new UserController();
            _bookController = new BookController();
            _transactionController = new TransactionController();
        }

        private void BorrowBookForm_Load(object sender, EventArgs e)
        {
            // Load user information based on the username
            var user = _userController.GetUserByUsername(_username);
            if (user != null)
            {
                lblUserName.Text = $"User: {user.FirstName} {user.LastName}";
            }
            else
            {
                MessageBox.Show("User not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close(); // Close form if user is not found
            }

            // Load available books in a DataGridView
            _bookController.DisplayAvailableBooks(dgvBooks);
        }

        private void btnBorrowBook_Click(object sender, EventArgs e)
        {
            // Get the selected book ID from the DataGridView
            if (dgvBooks.SelectedRows.Count > 0)
            {
                int bookId = Convert.ToInt32(dgvBooks.SelectedRows[0].Cells["BookId"].Value);
                var user = _userController.GetUserByUsername(_username);
                if (user != null)
                {
                    // Create a transaction for borrowing the book
                    DateTime borrowedDate = DateTime.Now;
                    

                    _transactionController.CreateTransaction(user.UserId, bookId, DateTime.Now);


                    // After borrowing, mark the book as not available
                   

                    // Refresh the DataGridView to remove the borrowed book
                 

                    MessageBox.Show("Book borrowed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _bookController.MarkBookAsNotAvailable(bookId);
                    _bookController.DisplayAvailableBooks(dgvBooks);
                }
                else
                {
                    MessageBox.Show("User not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a book to borrow.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
