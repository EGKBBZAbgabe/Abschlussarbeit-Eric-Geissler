using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Kanban_App.Models;
using System.Collections.ObjectModel;

namespace Kanban_App.Services
{
    public static class FileService
    {
        private static readonly string SaveFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "KanbanApp");

        static FileService()
        {
            if (!Directory.Exists(SaveFolder))
                Directory.CreateDirectory(SaveFolder);
        }

        private static string BoardFilePath => Path.Combine(SaveFolder, "Board.json");

        public static async Task SaveBoardAsync(ObservableCollection<ColumnModel> columns)
        {
            var json = JsonSerializer.Serialize(columns, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(BoardFilePath, json);
        }

        public static async Task<ObservableCollection<ColumnModel>> LoadBoardAsync()
        {
            if (!File.Exists(BoardFilePath))
                return new ObservableCollection<ColumnModel>();

            var json = await File.ReadAllTextAsync(BoardFilePath);
            return JsonSerializer.Deserialize<ObservableCollection<ColumnModel>>(json);
        }
    }
}
