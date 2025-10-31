using System;
using System.Collections.Generic;
using System.Linq;
using Biblio_Projet;

namespace Biblio_Projet.Services
{
    public class TransactionService
    {
        private Biblio_ProjetEntities _context;

        public TransactionService()
        {
            _context = new Biblio_ProjetEntities();
        }

        // Create Transaction (Borrow a Book)
        // In TransactionService.cs
        public bool CreateTransaction(int userId, int bookId, DateTime borrowedDate)
        {
            var transaction = new Transactions
            {
                UserId = userId,
                BookId = bookId,
                BorrowedDate = borrowedDate
                // Pas de ReturnDate
            };
            _context.Transactions.Add(transaction);
            _context.SaveChanges();
            return true;
        }

        public List<Transactions> GetUnreturnedBooksByUser(int userId)
        {
            return _context.Transactions
                .Where(t => t.UserId == userId && t.ReturnDate == null)
                .ToList();
        }

        public bool ReturnBook(int transactionId)
        {
            var transaction = _context.Transactions.Find(transactionId);
            if (transaction != null && transaction.ReturnDate == null)
            {
                transaction.ReturnDate = DateTime.Now;

                var book = _context.Books.Find(transaction.BookId);
                if (book != null)
                    book.IsAvailable = true;

                _context.SaveChanges();
                return true;
            }
            return false;
        }

        // Read Transaction (Get Transaction Details by UserId)
        public IQueryable<Transactions> GetTransactionsByUserId(int userId)
        {
            return _context.Transactions.Where(t => t.UserId == userId);
        }

        // Update Transaction (Return Book)
        public bool UpdateTransaction(int transactionId, DateTime returnDate)
        {
            var transaction = _context.Transactions.Find(transactionId);
            if (transaction != null)
            {
                transaction.ReturnDate = returnDate;
                _context.SaveChanges();
                return true;
            }
            return false;
        }

        // Delete Transaction (Cancel a Transaction)
        public bool DeleteTransaction(int transactionId)
        {
            var transaction = _context.Transactions.Find(transactionId);
            if (transaction != null)
            {
                _context.Transactions.Remove(transaction);
                _context.SaveChanges();
                return true;
            }
            return false;
        }

        // Get All Transactions
        public IQueryable<Transactions> GetAllTransactions()
        {
            return _context.Transactions;
        }
    }
}
