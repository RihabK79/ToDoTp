namespace ToDoTp.Services
{
    public interface ISessionManagerService
    {
        public void Add(string key, object list, HttpContext context);
        public T Get<T>(string key, HttpContext context);
    }
}
