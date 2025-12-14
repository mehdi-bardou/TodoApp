using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Mvc.Filters;

using TodoApp2.Services;



namespace TodoApp2.Filters

{

    public class IsAuthFilter : ActionFilterAttribute

    {

        public override void OnActionExecuting(ActionExecutingContext context)

        {



            if (context.HttpContext.Session.GetString("user") == null)

            {

                context.Result = new RedirectResult("/User/Login");

            }

        }



    }

}