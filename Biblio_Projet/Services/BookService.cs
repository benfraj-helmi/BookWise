using System;
using System.Linq;
using System.Windows.Forms;


namespace Biblio_Projet.Services
{
    public class BookService
    {
        private Biblio_ProjetEntities _context;

        public BookService()
        {
            _context = new Biblio_ProjetEntities();
        }

        // Create Book (Add a Book)
        public bool CreateBook(string title, string author, string genre, DateTime publishedDate)
        {
            var book = new Books
            {
                Title = title,
                Author = author,
                Genre = genre,
                PublishedDate = publishedDate,
                IsAvailable = true,
                AddedDate = DateTime.Now
            };
            _context.Books.Add(book);
            _context.SaveChanges();
            return true;
        }

        // Read Book (Get Book Details by Id)
        public Books GetBookById(int bookId)
        {
            return _context.Books.Find(bookId);
        }

        // Update Book (Update Book Details)
        public bool UpdateBook(int bookId, string title, string author, string genre, DateTime publishedDate)
        {
            var book = _context.Books.Find(bookId);
            if (book != null)
            {
                book.Title = title;
                book.Author = author;
                book.Genre = genre;
                book.PublishedDate = publishedDate;
                _context.SaveChanges();
                return true;
            }
            return false;
        }

        // Delete Book (Remove Book)
        public bool DeleteBook(int bookId)
        {
            var book = _context.Books.Find(bookId);
            if (book != null)
            {
                // Vérifie si le livre est utilisé dans une ou plusieurs transactions
                bool hasTransactions = _context.Transactions.Any(t => t.BookId == bookId);
                if (hasTransactions)
                {
                    MessageBox.Show("Ce livre ne peut pas être supprimé car il est associé à une transaction.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                _context.Books.Remove(book);
                _context.SaveChanges();
                return true;
            }
            return false;
        }


        // Get All Books
        public IQueryable<Books> GetAllBooks()
        {
            return _context.Books;
        }
        // In BookService.cs
        public bool MarkBookAsNotAvailable(int bookId)
        {
            var book = _context.Books.Find(bookId);
            if (book != null)
            {
                book.IsAvailable = false;
                _context.SaveChanges();
                return true;
            }
            return false;
        }
        // In BookService.cs
        public IQueryable<Books> GetAvailableBooks()
        {
            return _context.Books.Where(b => b.IsAvailable == true);
        }


    }
}
