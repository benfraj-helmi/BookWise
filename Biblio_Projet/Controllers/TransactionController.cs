using System;
using System.Collections.Generic;
using System.Linq;
using Biblio_Projet.Services;

namespace Biblio_Projet.Controllers
{
    public class TransactionController
    {
        private TransactionService _transactionService;
        private UserService _userService;
        private BookService _bookService;

        public TransactionController()
        {
            _transactionService = new TransactionService();
            _userService = new UserService();
            _bookService = new BookService();
        }

        // In TransactionController.cs
        public bool CreateTransaction(int userId, int bookId, DateTime borrowedDate)
        {
            return _transactionService.CreateTransaction(userId, bookId, borrowedDate);
        }
        public bool ReturnBook(int transactionId)
        {
            return _transactionService.ReturnBook(transactionId);
        }


        public List<Transactions> GetUnreturnedBooksByUser(int userId)
        {
            return _transactionService.GetUnreturnedBooksByUser(userId);
        }

        public IQueryable<Transactions> GetTransactionsByUserId(int userId)
        {
            return _transactionService.GetTransactionsByUserId(userId);
        }

        public bool UpdateTransaction(int transactionId, DateTime returnDate)
        {
            return _transactionService.UpdateTransaction(transactionId, returnDate);
        }

        public bool DeleteTransaction(int transactionId)
        {
            return _transactionService.DeleteTransaction(transactionId);
        }

        public IQueryable<Transactions> GetAllTransactions()
        {
            return _transactionService.GetAllTransactions();
        }

        public IQueryable<Transactions> GetTransactionsByUsername(string username)
        {
            var user = _userService.GetUserByUsername(username);
            if (user != null)
            {
                return _transactionService.GetTransactionsByUserId(user.UserId);
            }
            return Enumerable.Empty<Transactions>().AsQueryable();
        }

        public Books GetBookById(int bookId)
        {
            return _bookService.GetBookById(bookId);
        }
    }
}
