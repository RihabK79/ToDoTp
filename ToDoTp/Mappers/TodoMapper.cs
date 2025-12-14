using System.Security.Cryptography.X509Certificates;
using ToDoTp.Models;
using ToDoTp.ViewModels;

namespace ToDoTp.Mappers
{
    public class TodoMapper
    {
        public static Todo GetTodoFromTodoAddVM(ToDoAddVM vm)
        {
            //Todo todo  = new Todo();
            //todo.Libelle = vm.Libelle;
            //todo.Description = vm.Description;
            //todo.DateLimite = vm.DateLimite;
            //todo.Statut = vm.Statut;

            //return todo;

            return new Todo
            {
                Libelle = vm.Libelle,
                Description = vm.Description,
                DateLimite = vm.DateLimite,
                Statut = vm.Statut
            };
        }

            
    }
}
