using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Biblio_Projet; // Assurez-vous d'importer le bon espace de noms

namespace Biblio_Projet.Services
{
    public class UserService
    {
        private Biblio_ProjetEntities _context; // Remplacer Biblio_Projet par Biblio_ProjetEntities

        public UserService()
        {
            _context = new Biblio_ProjetEntities(); // Utilisation correcte de Biblio_ProjetEntities
        }

        public bool CreateUser(string firstName, string lastName, int age, string username, string password, string role)
        {
            // Vérifier si le nom d'utilisateur existe déjà
            if (_context.Users.Any(u => u.Username == username))
            {
                MessageBox.Show("Nom d'utilisateur déjà utilisé.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Créer un nouvel utilisateur
            var user = new Users
            {
                FirstName = firstName,
                LastName = lastName,
                Age = age,
                Username = username,
                Password = password,
                Role = role,
                CreatedDate = DateTime.Now
            };

            _context.Users.Add(user);
            _context.SaveChanges();
            return true;
        }


        // Récupérer un utilisateur par son nom d'utilisateur et mot de passe
        public Users GetUserByUsernameAndPassword(string username, string password)
        {
            return _context.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
        }

        // Mettre à jour les informations d'un utilisateur
        public bool UpdateUser(int userId, string firstName, string lastName, int age, string username)
        {
            var existingUser = _context.Users.FirstOrDefault(u => u.Username == username && u.UserId != userId);
            if (existingUser != null)
            {
                return false; // Le username est déjà utilisé par un autre utilisateur
            }

            var user = _context.Users.Find(userId);
            if (user != null)
            {
                user.FirstName = firstName;
                user.LastName = lastName;
                user.Age = age;
                user.Username = username;
                _context.SaveChanges();
                return true;
            }
            return false;
        }


        // Récupérer un utilisateur par son nom d'utilisateur
        public Users GetUserByUsername(string username)
        {
            return _context.Users.FirstOrDefault(u => u.Username == username);
        }

        // Supprimer un utilisateur
        public bool DeleteUser(int userId)
        {
            var user = _context.Users.Find(userId);
            if (user != null)
            {
                // Vérifie si l'utilisateur est impliqué dans une transaction
                bool hasTransactions = _context.Transactions.Any(t => t.UserId == userId);
                if (hasTransactions)
                {
                    MessageBox.Show("Cet utilisateur ne peut pas être supprimé car il est associé à une transaction.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                _context.Users.Remove(user);
                _context.SaveChanges();
                return true;
            }
            return false;
        }



        // Récupérer tous les utilisateurs
        public List<Users> GetAllUsers()
        {
            return _context.Users.ToList();
        }
        public string GetUserById(int userId)
        {
            var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
            if (user != null)
            {
                return user.Username; // Retourne le username de l'utilisateur
            }
            return null; // Retourne null si l'utilisateur n'est pas trouvé
        }
    }
}
