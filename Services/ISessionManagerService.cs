namespace TodoApp2.Services
{
    public interface ISessionManagerService
    {
        public void Add<T>(string key, T obj, HttpContext context);
        public T Get<T>(string v, HttpContext httpContext);
    }
}
