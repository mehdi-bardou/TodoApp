using TodoApp2.Models;
using TodoApp2.ViewModels;

namespace TodoApp2.Mappers
{
    public class TodoMapper
    {
        public static Todo GetTodoFromTodoAddVM(TodoAddVM mv)
        {
            return new Todo
            {
                Libelle = mv.Libelle,
                Description = mv.Description,
                DateLimit = mv.DateLimit,
                Statut = mv.Statut
            };
        }
        public static Todo GetTodoFromTodoReadVM(TodoReadVM mv)
        {
            return new Todo
            {
                Libelle = mv.Libelle,
                Description = mv.Description,
                DateLimit = mv.DateLimit,
                Statut = mv.Statut
            };
        }

        public static TodoReadVM GetTodoReadVMFromTodo(Todo vm)
        {
           return new TodoReadVM
            {
                Libelle = vm.Libelle,
                Description = vm.Description,
                DateLimit = vm.DateLimit,
                Statut = vm.Statut
            };
        }

    }
}

