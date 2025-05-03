using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kanban_App.Models
{
    public class ColumnModel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public int UserId { get; set; }
        public UserModel User { get; set; }

        public virtual ObservableCollection<TaskModel> Tasks { get; set; } = new();
    }
}
