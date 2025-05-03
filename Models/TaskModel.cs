using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kanban_App.Models
{
    public class TaskModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Priority { get; set; }
        public DateTime? Deadline { get; set; }
        public string Status { get; set; } = "To-Do";

        public string CustomColor { get; set; } = "#FFBDBDBD";  

        public int ColumnModelId { get; set; }
        public ColumnModel Column { get; set; }
    }
}
