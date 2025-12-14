using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Operations;
using System.Text.Json;
using ToDoTp.Mappers;
using ToDoTp.Models;
using ToDoTp.Services;
using ToDoTp.ViewModels;

namespace ToDoTp.Controllers
{
    public class TodosController : Controller
    {
        ISessionManagerService session;
        public TodosController(ISessionManagerService session)
        {
            this.session = session;
        }
        public IActionResult Index()
        {
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);
            ViewBag.count = list.Count;
            return View();
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(ToDoAddVM vm)
        {
            if(!ModelState.IsValid)
            {
                return View(); //si le nom de la fct a ete confirm nous ajoutant le nom de la view return View("Add")
            }
            List<Todo> list;
            if(HttpContext.Session.GetString("todos") == null)
            {
                list = new List<Todo>();
            }
            else
            {
                list = session.Get<List<Todo>>("todos", HttpContext);
            }


            Todo todo = TodoMapper.GetTodoFromTodoAddVM(vm);
            
            
            list.Add(todo);

            
            session.Add("todos", list, HttpContext);


            return RedirectToAction(nameof(Index));
        }
    }
}
