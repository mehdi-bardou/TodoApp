using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace TodoApp2.Services
{
    public class SessionManagerService : ISessionManagerService
    {
        public void Add<T>(string key, T obj, HttpContext context)
        {
            var json = JsonSerializer.Serialize(obj);
            context.Session.SetString(key, json);
        }

        public T? Get<T>(string key, HttpContext context)
        {
            var json = context.Session.GetString(key);


            return JsonSerializer.Deserialize<T>(json ?? "[]") ;
        }
    }
}
