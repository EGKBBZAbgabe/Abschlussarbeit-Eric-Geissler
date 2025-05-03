using Kanban_App.Data;
using Kanban_App.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kanban_App.ViewModels
{
    public class BoardViewModel
    {
        public ObservableCollection<ColumnModel> Columns { get; set; } = new();

        public BoardViewModel()
        {
            
        }

        public void AddColumn(string name)
        {
            Columns.Add(new ColumnModel { Name = name });
        }

        public void RemoveColumn(ColumnModel column)
        {
            Columns.Remove(column);
        }
        public void SaveBoard(int userId)
        {
            using var db = new AppDbContext();

            // Lösche alte Einträge des Users
            var oldCols = db.Columns.Where(c => c.UserId == userId).ToList();
            db.Columns.RemoveRange(oldCols);

            db.SaveChanges();

            foreach (var column in Columns)
            {
                column.UserId = userId;

                foreach (var task in column.Tasks)
                {
                    task.Column = column;
                }

                db.Columns.Add(column);
            }

            db.SaveChanges();
        }
        public void LoadBoard(int userId)
        {
            using var db = new AppDbContext();

            var columns = db.Columns
                .Include(c => c.Tasks)
                .Where(c => c.UserId == userId)
                .ToList();

            Columns.Clear();

            foreach (var col in columns)
            {
                // Fallback für Tasks ohne gesetzte Farbe
                foreach (var task in col.Tasks)
                {
                    if (string.IsNullOrWhiteSpace(task.CustomColor))
                        task.CustomColor = "#FFBDBDBD"; // hellgrau
                }

                Columns.Add(col);
            }
        }



    }
}
