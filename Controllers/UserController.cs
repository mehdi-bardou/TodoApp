using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using TodoApp2.Services;
using TodoApp2.Service;
using TodoApp2.ViewModels;
using TodoApp2.Filters;
using TodoApp2.ViewModel;

namespace TodoSRP.Controllers
{
    

    public class UserController : Controller
    {
        IAuthService auth;
        ISessionManagerService session;

        public UserController(IAuthService authService, ISessionManagerService sessionManagerService)
        {
            auth = authService;
            session = sessionManagerService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }
        
        
        [HttpPost]
        public IActionResult Login(UserLoginVm log)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            if (!auth.LoginIsValid(log.name, log.password, HttpContext))
            {
                return View();
            }
            session.Add("user", log.name, HttpContext);

            return RedirectToAction("Index", "todos");

        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            Response.Cookies.Append(
                "LastTimeLogout",
                DateTime.UtcNow.ToString("o"),
                new CookieOptions
                {
                    Expires = DateTime.UtcNow.AddDays(30),
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict
                }
            ); return RedirectToAction("Login");
        }
    }
}