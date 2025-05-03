using Kanban_App.Data;
using Kanban_App.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;

namespace Kanban_App.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private string _username;
        private string _password;

        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(); }
        }

        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        public ICommand LoginCommand { get; }

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(Login);
        }

        private void Login(object parameter)
        {
            using var db = new AppDbContext();
            var user = db.Users.FirstOrDefault(u => u.Username == Username);

            if (user != null && DbInitializer.VerifyPassword(Password, user.PasswordHash))
            {
                // Login erfolgreich
                var board = new BoardView();
                board.Show();

                // Aktuelles Login-Fenster schließen
                Application.Current.Windows[0]?.Close();
            }
            else
            {
                MessageBox.Show("Login fehlgeschlagen", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public void TryLogin(string password)
        {
            using var db = new AppDbContext();
            var user = db.Users.FirstOrDefault(u => u.Username == Username);

            if (user != null && DbInitializer.VerifyPassword(password, user.PasswordHash))
            {
                var board = new BoardView();
                board.Show();
                Application.Current.Windows[0]?.Close();
            }
            else
            {
                MessageBox.Show("Login fehlgeschlagen", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
