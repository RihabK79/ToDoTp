using System.Collections.Generic;
using System.Text.Json;
using ToDoTp.Models;

namespace ToDoTp.Services
{
    public class SessionManagerService : ISessionManagerService
    {
        public void Add(string key, object list, HttpContext context)
        {
            String chaine = JsonSerializer.Serialize(list);
            context.Session.SetString(key, chaine);
        }
        public T Get<T>(string key, HttpContext context)
        {
            return JsonSerializer.Deserialize<T>(context.Session.GetString(key) ?? "[]");
        }
    }
}
