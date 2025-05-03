using Kanban_App.Data;
using Kanban_App.ViewModels;
using Kanban_App.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Kanban_App.Views
{
    public partial class LoginView : Window
    {
        public LoginView()
        {
            InitializeComponent();
            DataContext = new LoginViewModel();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            var board = new BoardView();
            board.Show();
            this.Close();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var vm = DataContext as LoginViewModel;
            if (vm != null)
            {
                TryLogin(vm.Username, PasswordBox.Password);
            }
        }

        private void TryLogin(string username, string password)
        {
            using var db = new AppDbContext();
            var user = db.Users.FirstOrDefault(u => u.Username == username);

            if (user != null && DbInitializer.VerifyPassword(password, user.PasswordHash))
            {
                // Benutzer global speichern
                App.Current.Properties["User"] = user;

                var board = new BoardView();

                // 🔽 Board automatisch laden für eingeloggten User
                if (board.DataContext is BoardViewModel vm)
                {
                    vm.LoadBoard(user.Id); // Funktion aus BoardViewModel aufrufen
                    App.Current.Properties["BoardViewModel"] = vm; // ⬅️ Diese Zeile hinzufügen
                }

                board.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Login fehlgeschlagen", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenRegister_Click(object sender, RoutedEventArgs e)
        {
            var register = new RegisterView();
            register.ShowDialog();
        }
    }
}
