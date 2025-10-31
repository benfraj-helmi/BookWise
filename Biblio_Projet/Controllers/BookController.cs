using System;
using System.Linq;
using System.Windows.Forms;
using Biblio_Projet.Services;
using Biblio_Projet;

namespace Biblio_Projet.Controllers
{
    public class BookController
    {
        private BookService _bookService;

        public BookController()
        {
            _bookService = new BookService();
        }

        // Ajouter un livre
        public void AddBook(string title, string author, string genre, DateTime publishedDate)
        {
            if (_bookService.CreateBook(title, author, genre, publishedDate))
            {
                MessageBox.Show("Livre ajouté avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("L'ajout du livre a échoué. Veuillez réessayer.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Mettre à jour les informations d'un livre
        public void UpdateBook(int bookId, string title, string author, string genre, DateTime publishedDate)
        {
            if (_bookService.UpdateBook(bookId, title, author, genre, publishedDate))
            {
                MessageBox.Show("Livre mis à jour avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Échec de la mise à jour. Livre introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Supprimer un livre
        public void DeleteBook(int bookId)
        {
            if (_bookService.DeleteBook(bookId))
            {
                MessageBox.Show("Livre supprimé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Échec de la suppression. Livre introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Afficher les détails d'un livre par son Id
        public void DisplayBookDetails(int bookId)
        {
            var book = _bookService.GetBookById(bookId);
            if (book != null)
            {
                // Vérifier si la date de publication est non nulle
                string publishedDate = book.PublishedDate.HasValue
                    ? book.PublishedDate.Value.ToShortDateString()
                    : "Date inconnue"; // Vous pouvez afficher un texte alternatif si la date est nulle

                MessageBox.Show($"Titre: {book.Title}\nAuteur: {book.Author}\nGenre: {book.Genre}\nDate de Publication: {publishedDate}",
                    "Détails du Livre", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Livre introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Afficher tous les livres
        public void DisplayAllBooks(DataGridView dgv)
        {
            var books = _bookService.GetAllBooks().ToList();
            dgv.DataSource = books;
        }
        // In BookController.cs
        public void MarkBookAsNotAvailable(int bookId)
        {
            if (_bookService.MarkBookAsNotAvailable(bookId))
            {
                MessageBox.Show("Livre marqué comme non disponible.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Échec de la mise à jour. Livre introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Display only available books in DataGridView
        public void DisplayAvailableBooks(DataGridView dgv)
        {
            var books = _bookService.GetAvailableBooks().ToList();
            dgv.DataSource = books;
        }

    }
}
