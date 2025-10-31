using System.Collections.Generic;
using System.Windows.Forms;
using Biblio_Projet.Services;

namespace Biblio_Projet.Controllers
{
    public class UserController
    {
        private UserService _userService;

        public UserController()
        {
            _userService = new UserService();
        }

        public void RegisterUser(string firstName, string lastName, int age, string username, string password, string role)
        {
            if (_userService.CreateUser(firstName, lastName, age, username, password, role))
            {
                MessageBox.Show("Utilisateur enregistré avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("L'enregistrement a échoué. Veuillez réessayer.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public Users GetUserByUsername(string username)
        {
            return _userService.GetUserByUsername(username);  // Assuming the method exists in UserService
        }

        public bool LoginUser(string username, string password, out string role)
        {
            var user = _userService.GetUserByUsernameAndPassword(username, password);
            if (user != null)
            {
                role = user.Role;
                MessageBox.Show("Connexion réussie.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            else
            {
                role = string.Empty;
                MessageBox.Show("Nom d'utilisateur ou mot de passe incorrect.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public void UpdateUser(int userId, string firstName, string lastName, int age, string username)
        {
            if (_userService.UpdateUser(userId, firstName, lastName, age, username))
            {
                MessageBox.Show("Profil mis à jour avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Échec de la mise à jour. Le nom d'utilisateur existe déjà ou l'utilisateur est introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void DeleteUser(int userId)
        {
            if (_userService.DeleteUser(userId))
            {
                MessageBox.Show("Compte supprimé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Échec de la suppression. Utilisateur introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public List<Users> GetAllUsers()
        {
            return _userService.GetAllUsers();
        }

        public string GetUserByUsernameById(int userId)
        {
            return _userService.GetUserById(userId); // Supposons que GetUserById existe dans le UserService
        }

        // New method to check if the username already exists
        public bool DoesUsernameExist(string username)
        {
            var user = _userService.GetUserByUsername(username);
            return user != null;  // Return true if the username exists, false otherwise
        }
    }
}
