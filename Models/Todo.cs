using TodoApp2.enums;

namespace TodoApp2.Models
{
    public class Todo
    {
        public String Libelle { get; set; }
        public String Description { get; set; }

        public DateTime DateLimit { get; set; }
        public TodoState Statut { get; set; }

    }
}
