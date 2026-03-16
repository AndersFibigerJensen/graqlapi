
namespace Tasks
{
    public class TaskQuery
    {
        private readonly List<Task> _tasks;

        public TaskQuery(List<Task> tasks)
        {
            _tasks = tasks;
        }

        public IEnumerable<Task> GetTasks() => _tasks;

        public Task? GetTaskById(int id) => _tasks.FirstOrDefault(t => t.Id == id);
    }
}