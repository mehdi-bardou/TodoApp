using System.ComponentModel.DataAnnotations;
using TodoApp2.enums;

namespace TodoApp2.ViewModels
{
    public class TodoAddVM
    {

        [Required(ErrorMessage = "Le libellé est obligatoire")]
        public String Libelle { get; set; }
        [Required(ErrorMessage = "La description est obligatoire")]
        public String Description { get; set; }

        [Required(ErrorMessage = "La date limite est obligatoire")]
        [DataType(DataType.Date)]
        public DateTime DateLimit { get; set; }

        [Required(ErrorMessage = "Le statut est obligatoire")]
        public TodoState Statut { get; set; }
    }
}

