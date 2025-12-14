using System.ComponentModel.DataAnnotations;
using TodoApp2.enums;
using TodoApp2.Models;

namespace TodoApp2.ViewModels
{
    public class TodoReadVM
    {
        public String Libelle { get; set; }
        public String Description { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateLimit { get; set; }
        public TodoState Statut { get; set; }

      
    }
}
