using Kanban_App.Data;
using Kanban_App.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Kanban_App.Views
{
    /// <summary>
    /// Interaktionslogik für RegisterView.xaml
    /// </summary>
    public partial class RegisterView : Window
    {
        public RegisterView()
        {
            InitializeComponent();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text.Trim();
            string pass1 = PasswordBox.Password;
            string pass2 = RepeatBox.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(pass1))
            {
                MessageBox.Show("Bitte alle Felder ausfüllen.");
                return;
            }

            if (pass1 != pass2)
            {
                MessageBox.Show("Passwörter stimmen nicht überein.");
                return;
            }

            using var db = new AppDbContext();
            if (db.Users.Any(u => u.Username == username))
            {
                MessageBox.Show("Benutzername bereits vergeben.");
                return;
            }

            var newUser = new UserModel
            {
                Username = username,
                PasswordHash = DbInitializer.HashPassword(pass1)
            };

            db.Users.Add(newUser);
            db.SaveChanges();

            MessageBox.Show("Registrierung erfolgreich!", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }
        private void Close(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
