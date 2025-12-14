namespace TodoApp2.Service
{
    public interface IAuthService
    {

        public bool LoginIsValid(string username, string password, HttpContext context);
    }
}