using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace TodoApp2.ViewModel
{
    public class UserLoginVm
    {
        [Required(ErrorMessage = "Username required")]
        public String name { get; set; }
        [DataType(DataType.Password)]
        public String password { get; set; }
    }
}