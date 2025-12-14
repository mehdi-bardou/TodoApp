using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using TodoApp2.Filters;
using TodoApp2.Mappers;
using TodoApp2.Models;
using TodoApp2.Services;
using TodoApp2.ViewModels;

namespace TodoApp2.Controllers
{

    [IsAuthFilter]
    public class TodosController : Controller
    {
        ISessionManagerService session;
        
        public TodosController(ISessionManagerService session)
        {
            this.session = session;
        }
        public ActionResult Index()
        {
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);
            ViewBag.count = list.Count;
            ViewBag.LastTimeLogout = Request.Cookies["LastTimeLogout"];

            string theme = "bg-light"; // default

            if (Request.Cookies.ContainsKey("Theme"))
            {
                theme = Request.Cookies["Theme"];
            }

            ViewBag.Theme = theme; // pass to view
            return View();
        }
        public ActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Add(TodoAddVM mv)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }


            List<Todo> list;

            if(HttpContext.Session.GetString("todos") == null)
            {
                list = new List<Todo>();
            }

            else{

                list = session.Get<List<Todo>>("todos", HttpContext);
            }

                Todo todo = TodoMapper.GetTodoFromTodoAddVM(mv);
                list.Add(todo);

            session.Add("todos", list, HttpContext);

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Read()
        {
            var todos = session.Get<List<Todo>>("todos", HttpContext)
                        ?? new List<Todo>();


            var todoReadVMs = todos
                .Select(t => TodoMapper.GetTodoReadVMFromTodo(t))
                .ToList();

            return View(todoReadVMs);
        }




    }
}
