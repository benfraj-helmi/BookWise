using System;
using System.Windows.Forms;
using Biblio_Projet.Controllers;

namespace Biblio_Projet.Views
{
    public partial class ManageBooksForm : Form
    {
        private BookController _bookController;

        public ManageBooksForm()
        {
            InitializeComponent();
            _bookController = new BookController();
            LoadBooks();
        }

        private void LoadBooks()
        {
            _bookController.DisplayAllBooks(dgvBooks);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text;
            string author = txtAuthor.Text;
            string genre = txtGenre.Text;
            DateTime publishedDate = dtpPublishedDate.Value;

            _bookController.AddBook(title, author, genre, publishedDate);
            LoadBooks();
            ClearInputs();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtBookId.Text, out int bookId))
            {
                string title = txtTitle.Text;
                string author = txtAuthor.Text;
                string genre = txtGenre.Text;
                DateTime publishedDate = dtpPublishedDate.Value;

                _bookController.UpdateBook(bookId, title, author, genre, publishedDate);
                LoadBooks();
                ClearInputs();
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un livre à mettre à jour.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtBookId.Text, out int bookId))
            {
                _bookController.DeleteBook(bookId);
                LoadBooks();
                ClearInputs();
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un livre à supprimer.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBooks.Rows[e.RowIndex];
                txtBookId.Text = row.Cells["BookId"].Value.ToString();
                txtTitle.Text = row.Cells["Title"].Value.ToString();
                txtAuthor.Text = row.Cells["Author"].Value.ToString();
                txtGenre.Text = row.Cells["Genre"].Value.ToString();

                if (row.Cells["PublishedDate"].Value != DBNull.Value)
                {
                    dtpPublishedDate.Value = Convert.ToDateTime(row.Cells["PublishedDate"].Value);
                }
            }
        }

        private void ClearInputs()
        {
            txtBookId.Text = "";
            txtTitle.Text = "";
            txtAuthor.Text = "";
            txtGenre.Text = "";
            dtpPublishedDate.Value = DateTime.Now;
        }
    }
}
