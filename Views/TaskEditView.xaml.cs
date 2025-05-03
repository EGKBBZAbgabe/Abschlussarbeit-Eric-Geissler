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
    /// Interaktionslogik für TaskEditView.xaml
    /// </summary>
    public partial class TaskEditView : Window
    {
        public TaskModel Task { get; private set; }

        public TaskEditView(TaskModel task)
        {
            InitializeComponent();
            Task = task;
            this.DataContext = Task;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Task.Title) ||
                string.IsNullOrWhiteSpace(Task.Priority) ||
                Task.Deadline == default)
            {
                MessageBox.Show("Bitte fülle alle Pflichtfelder aus (Titel, Priorität, Prioritä,Deadline).",
                                "Ungültige Eingabe",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            this.DialogResult = true;
            this.Close();
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
