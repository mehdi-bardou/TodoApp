using Microsoft.AspNetCore.Mvc;

namespace TodoApp2.Controllers
{
    public class ThemeController : Controller
    {
        public IActionResult Switch()
        {
            string theme = "bg-light text-dark";

            if (Request.Cookies.ContainsKey("Theme"))
            {
                theme = Request.Cookies["Theme"] == "bg-light text-dark" ? "bg-dark text-light" : "bg-light text-dark";
            }

            Response.Cookies.Append(
                "Theme",
                theme,
                new CookieOptions
                {
                    Expires = DateTime.UtcNow.AddDays(30),
                    HttpOnly = false
                }
            );

            return RedirectToAction("Index", "Todos");
        }

    }
}
