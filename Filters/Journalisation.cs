using Microsoft.AspNetCore.Mvc.Filters;

namespace TodoApp2.Filters
{
    public class Journalisation : ActionFilterAttribute
    {
        private readonly string _logFilePath;

        public Journalisation()
        {
            // Create a logs file in the current directory
            _logFilePath = Path.Combine(Directory.GetCurrentDirectory(), "logs.txt");
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var controllerName = context.RouteData.Values["controller"];
            var actionName = context.RouteData.Values["action"];
            var method = context.HttpContext.Request.Method;
            var time = DateTime.Now;

            // Build the log message
            string log = $"[{time}] Controller: {controllerName}, Action: {actionName}, Method: {method}\n";

            // Append the log to the file
            File.AppendAllText(_logFilePath, log);
        }
    }
}