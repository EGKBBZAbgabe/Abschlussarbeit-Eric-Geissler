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
    /// Interaktionslogik für RenameColumnView.xaml
    /// </summary>
    public partial class RenameColumnView : Window
    {
        public RenameColumnView(ColumnModel column, Window owner)
        {
            InitializeComponent();
            DataContext = column;

            Owner = owner;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
        }


        private void Save_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
