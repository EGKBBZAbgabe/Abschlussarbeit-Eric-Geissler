using Kanban_App.Models;
using Kanban_App.ViewModels;
using Kanban_App.Data;
using Microsoft.EntityFrameworkCore;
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
using MaterialDesignThemes.Wpf;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System.Diagnostics;
using Microsoft.Win32;
using System.IO;
using System.Collections.ObjectModel;
namespace Kanban_App.Views
{
    public partial class BoardView : Window
    {
        public BoardView()
        {
            InitializeComponent();
        }

        private void Task_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                if (sender is Border border && border.DataContext is TaskModel task)
                {
                    DragDrop.DoDragDrop(border, task, DragDropEffects.Move);
                }
            }
        }

        private void Column_Drop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(typeof(TaskModel))) return;

            var task = e.Data.GetData(typeof(TaskModel)) as TaskModel;
            if (task == null) return;

            if (sender is Border border && border.DataContext is ColumnModel targetColumn)
            {
                if (DataContext is BoardViewModel vm)
                {
                    foreach (var column in vm.Columns)
                    {
                        if (column.Tasks.Contains(task))
                        {
                            column.Tasks.Remove(task);
                            break;
                        }
                    }

                    if (!targetColumn.Tasks.Contains(task))
                    {
                        targetColumn.Tasks.Add(task);
                    }

                    if (App.Current.Properties["User"] is UserModel user)
                    {
                        vm.SaveBoard(user.Id);
                        vm.LoadBoard(user.Id);
                    }
                }
            }
        }

        private void Task_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                if (sender is Border border && border.DataContext is TaskModel task)
                {
                    var editWindow = new TaskEditView(task);
                    if (editWindow.ShowDialog() == true)
                    {
                        if (App.Current.Properties["User"] is UserModel user && DataContext is BoardViewModel vm)
                        {
                            vm.SaveBoard(user.Id);
                            vm.LoadBoard(user.Id);
                        }
                    }
                }
            }
        }

        private void AddColumn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NewColumnNameBox.Text))
            {
                NewColumnNameBox.BorderBrush = Brushes.Red;
                NewColumnNameBox.BorderThickness = new Thickness(2);

                MessageBox.Show("Bitte gib einen Spaltennamen ein.",
                                "Fehlender Name",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);

                return;
            }

            if (DataContext is BoardViewModel vm)
            {
                vm.AddColumn(NewColumnNameBox.Text.Trim());
                NewColumnNameBox.Clear();

                // Rücksetzen der roten Umrandung
                NewColumnNameBox.ClearValue(TextBox.BorderBrushProperty);
                NewColumnNameBox.ClearValue(TextBox.BorderThicknessProperty);

                if (App.Current.Properties["User"] is UserModel user)
                {
                    vm.SaveBoard(user.Id);
                    vm.LoadBoard(user.Id);
                }
            }
        }


        //public void SaveBoard_Click(object sender, RoutedEventArgs e)
        //{
        //    if (App.Current.Properties["User"] is UserModel user && DataContext is BoardViewModel vm)
        //   {
        //        vm.SaveBoard(user.Id);
        //        vm.LoadBoard(user.Id);
        //       MessageBox.Show("Board gespeichert!");
        //    }
        //}

        //private void LoadBoard_Click(object sender, RoutedEventArgs e)
        //{
        //    if (App.Current.Properties["User"] is UserModel user && DataContext is BoardViewModel vm)
        //    {
        //        vm.LoadBoard(user.Id);
        //        MessageBox.Show("Board geladen!");
        //    }
        //}

        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is TaskModel taskToDelete)
            {
                var result = MessageBox.Show($"Willst du den Task '{taskToDelete.Title}' wirklich löschen?",
                    "Task löschen", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    if (DataContext is BoardViewModel vm)
                    {
                        foreach (var column in vm.Columns)
                        {
                            if (column.Tasks.Contains(taskToDelete))
                            {
                                column.Tasks.Remove(taskToDelete);
                                break;
                            }
                        }

                        if (App.Current.Properties["User"] is UserModel user)
                        {
                            vm.SaveBoard(user.Id);
                            vm.LoadBoard(user.Id);
                        }
                    }
                }
            }
        }

        private void DeleteColumn_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is ColumnModel columnToDelete)
            {
                var result = MessageBox.Show($"Willst du die Spalte '{columnToDelete.Name}' und alle Aufgaben darin wirklich löschen?",
                    "Spalte löschen", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes && DataContext is BoardViewModel vm)
                {
                    vm.RemoveColumn(columnToDelete);

                    if (App.Current.Properties["User"] is UserModel user)
                    {
                        vm.SaveBoard(user.Id);
                        vm.LoadBoard(user.Id);
                    }
                }
            }
        }

        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is ColumnModel column)
            {
                TaskModel newTask = new TaskModel
                {
                    Status = column.Name
                };

                TaskEditView editWindow = new TaskEditView(newTask);
                if (editWindow.ShowDialog() == true)
                {
                    column.Tasks.Add(newTask);

                    if (App.Current.Properties["User"] is UserModel user && DataContext is BoardViewModel vm)
                    {
                        vm.SaveBoard(user.Id);
                        vm.LoadBoard(user.Id);
                    }
                }
            }
        }

        private void ThemeToggle_Checked(object sender, RoutedEventArgs e)
        {
            var paletteHelper = new MaterialDesignThemes.Wpf.PaletteHelper();
            var theme = paletteHelper.GetTheme();
            theme.SetBaseTheme(MaterialDesignThemes.Wpf.BaseTheme.Dark);
            paletteHelper.SetTheme(theme);
        }

        private void ThemeToggle_Unchecked(object sender, RoutedEventArgs e)
        {
            var paletteHelper = new MaterialDesignThemes.Wpf.PaletteHelper();
            var theme = paletteHelper.GetTheme();
            theme.SetBaseTheme(MaterialDesignThemes.Wpf.BaseTheme.Light);
            paletteHelper.SetTheme(theme);
        }
        private void ExportPdf_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is Kanban_App.ViewModels.BoardViewModel vm)
            {
                var document = new PdfDocument();
                document.Info.Title = "Kanban Board Export";

                var page = document.AddPage();
                var gfx = XGraphics.FromPdfPage(page);
                var font = new XFont("Arial", 12);

                double y = 40;
                foreach (var column in vm.Columns)
                {
                    gfx.DrawString($"Spalte: {column.Name}", font, XBrushes.Black, new XPoint(40, y));
                    y += 20;

                    foreach (var task in column.Tasks)
                    {
                        gfx.DrawString($"• {task.Title} | {task.Priority} | {task.Deadline:dd.MM.yyyy}", font, XBrushes.Black, new XPoint(60, y));
                        y += 18;

                        if (!string.IsNullOrWhiteSpace(task.Description))
                        {
                            gfx.DrawString($"  → {task.Description}", font, XBrushes.Gray, new XPoint(70, y));
                            y += 18;
                        }
                        else
                        {
                            y += 4; // etwas weniger Abstand, wenn keine Beschreibung
                        }
                    }


                    y += 10;
                }

                var dialog = new Microsoft.Win32.SaveFileDialog
                {
                    FileName = $"KanbanBoard_{DateTime.Now:yyyyMMdd_HHmm}",
                    DefaultExt = ".pdf",
                    Filter = "PDF-Dateien (*.pdf)|*.pdf"
                };

                if (dialog.ShowDialog() == true)
                {
                    document.Save(dialog.FileName);
                    Process.Start("explorer.exe", dialog.FileName);
                }

            }
        }
        private void ExportCsv_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is BoardViewModel vm)
            {
                var dialog = new Microsoft.Win32.SaveFileDialog
                {
                    FileName = $"KanbanBoard_{DateTime.Now:yyyyMMdd_HHmm}",
                    DefaultExt = ".csv",
                    Filter = "CSV-Dateien (*.csv)|*.csv"
                };

                if (dialog.ShowDialog() == true)
                {
                    var sb = new StringBuilder();
                    var columns = vm.Columns.ToList();

                    // 1. Kopfzeile: Spaltennamen
                    sb.AppendLine(string.Join("\t", columns.Select(c => c.Name)));

                    // 2. Maximale Zeilenanzahl pro Spalte (für gleichmäßiges Layout)
                    int maxTasks = columns.Max(c => c.Tasks.Count);

                    // 3. Pro Task: jeweils 4 Zeilen (Title, Desc, Prio, Date, Color)
                    for (int i = 0; i < maxTasks * 5; i++)
                    {
                        var row = new List<string>();

                        foreach (var column in columns)
                        {
                            int taskIndex = i / 5;
                            int lineInTask = i % 5;

                            if (taskIndex < column.Tasks.Count)
                            {
                                var task = column.Tasks[taskIndex];
                                string value = lineInTask switch
                                {
                                    0 => task.Title.Replace("Deadline drüber: ", "").Trim(),
                                    1 => task.Description,
                                    2 => task.Priority,
                                    3 => task.Deadline?.ToString("dd.MM.yyyy") ?? "",
                                    4 => task.CustomColor ?? "",
                                    _ => ""
                                };
                                row.Add(value.Replace("\t", " "));
                            }
                            else
                            {
                                row.Add(""); // Leere Zelle wenn kein Task an dieser Stelle
                            }
                        }

                        sb.AppendLine(string.Join("\t", row));
                    }

                    File.WriteAllText(dialog.FileName, sb.ToString(), Encoding.UTF8);
                    System.Diagnostics.Process.Start("explorer.exe", dialog.FileName);
                }
            }
        }


        //private string EscapeCsv(string input)
        //{
        //    if (string.IsNullOrWhiteSpace(input)) return "\"\"";
        //    return $"\"{input.Replace("\"", "\"\"")}\"";
        //}
        private void ImportCsv_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is BoardViewModel vm)
            {
                // 🔍 Prüfen ob das aktuelle Board Inhalte hat
                bool boardHasContent = vm.Columns.Any(c => c.Tasks.Any());

                if (boardHasContent)
                {
                    var result = MessageBox.Show(
                        "Das aktuelle Board enthält bereits Daten.\nMöchtest du es vor dem Import als CSV sichern?",
                        "Board sichern?",
                        MessageBoxButton.YesNoCancel,
                        MessageBoxImage.Question
                    );

                    if (result == MessageBoxResult.Cancel)
                        return;

                    if (result == MessageBoxResult.Yes)
                    {
                        ExportCsv_Click(null, null); // Export vorher aufrufen
                    }
                }

                var dialog = new Microsoft.Win32.OpenFileDialog
                {
                    Filter = "CSV-Dateien (*.csv)|*.csv"
                };

                if (dialog.ShowDialog() == true)
                {
                    var lines = File.ReadAllLines(dialog.FileName);
                    if (lines.Length < 6) return; // mindestens eine Spalte + ein vollständiger Taskblock

                    var headers = lines[0].Split('\t');
                    int numColumns = headers.Length;

                    var newColumns = new List<ColumnModel>();
                    for (int i = 0; i < numColumns; i++)
                    {
                        newColumns.Add(new ColumnModel
                        {
                            Name = headers[i],
                            Tasks = new ObservableCollection<TaskModel>()
                        });
                    }

                    // ab Zeile 1: Blöcke à 5 Zeilen (je ein Task)
                    for (int row = 1; row < lines.Length - 4; row += 5)
                    {
                        for (int col = 0; col < numColumns; col++)
                        {
                            string title = GetSafe(lines, row, col);
                            if (string.IsNullOrWhiteSpace(title)) continue;

                            var task = new TaskModel
                            {
                                Title = title,
                                Description = GetSafe(lines, row + 1, col),
                                Priority = GetSafe(lines, row + 2, col),
                                Deadline = DateTime.TryParse(GetSafe(lines, row + 3, col), out var d) ? d : null,
                                CustomColor = GetSafe(lines, row + 4, col) ?? "#FFBDBDBD"
                            };

                            newColumns[col].Tasks.Add(task);
                        }
                    }

                    vm.Columns.Clear();
                    foreach (var col in newColumns)
                        vm.Columns.Add(col);

                    MessageBox.Show("CSV erfolgreich importiert!", "Import", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        

        static string GetSafe(string[] lines, int row, int col)
            {
                if (row >= lines.Length) return "";
                var columns = lines[row].Split('\t');
                return col < columns.Length ? columns[col] : "";
            }
        }
        public void SaveBoard(int userId)
        {
            if (DataContext is Kanban_App.ViewModels.BoardViewModel vm)
            {
                vm.SaveBoard(userId);
            }
        }

        private void ClearBoard_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is BoardViewModel vm)
            {
                bool boardHasContent = vm.Columns.Any(c => c.Tasks.Any());

                if (!boardHasContent && !vm.Columns.Any())
                {
                    MessageBox.Show("Das Board ist bereits leer.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var result = MessageBox.Show(
                    "Möchtest du das aktuelle Board als CSV exportieren, bevor es gelöscht wird?",
                    "Board leeren?",
                    MessageBoxButton.YesNoCancel,
                    MessageBoxImage.Warning
                );

                if (result == MessageBoxResult.Cancel)
                    return;

                if (result == MessageBoxResult.Yes)
                {
                    ExportCsv_Click(null, null);
                }

                vm.Columns.Clear();
                MessageBox.Show("Board wurde geleert.", "Erledigt", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        private void ColumnName_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2 && sender is TextBlock tb && tb.DataContext is ColumnModel column)
            {
                var renameWindow = new RenameColumnView(column, this);  // <--- übergebe this als Owner
                renameWindow.ShowDialog();
            }
        }


    }
}
