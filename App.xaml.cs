using Kanban_App.Views;
using Kanban_App.Data;
using Kanban_App.Models;
using System.Configuration;
using System.Data;
using System.Windows;
using MaterialDesignThemes.Wpf;
using System.Linq;
using Kanban_App.ViewModels;


namespace Kanban_App
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            Kanban_App.Data.DbInitializer.Initialize();
            var paletteHelper = new PaletteHelper();
            var theme = paletteHelper.GetTheme();
            theme.SetBaseTheme(BaseTheme.Light); // oder Theme.Dark für Start im Dark Mode
            paletteHelper.SetTheme(theme);


        }
        protected override void OnExit(ExitEventArgs e)
        {
            base.OnExit(e);

            // Automatisch speichern, falls Benutzer und BoardViewModel gesetzt sind
            if (Current.Properties["User"] is UserModel user &&
                Current.Properties["BoardViewModel"] is BoardViewModel vm)
            {
                vm.SaveBoard(user.Id);
            }
        }

    }

}
