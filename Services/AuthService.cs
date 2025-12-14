using TodoApp2.Services;

namespace TodoApp2.Service
{
    public class AuthService : IAuthService
    {
        ISessionManagerService session;
        public AuthService(ISessionManagerService sessionManagerService)
        {
            session = sessionManagerService;
        }
        public bool LoginIsValid(string username, string password, HttpContext context)
        {

            if (username == "admin" && password == "admin")
            {
                session.Add("user", username, context);
                return true;
            }
            return false;
        }
    }
}