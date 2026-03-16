using Tasks;

namespace  TaskMutations
{
    
    public class TaskMutation
    {
        private readonly List<Tasks.Task> _tasks;

        public TaskMutation(List<Tasks.Task> tasks)
        {
            _tasks = tasks;
        }

        public Tasks.Task AddTask(string title)
        {
            var task = new Tasks.Task
            {
                Id = _tasks.Count + 1,
                Title = title,
                IsCompleted = false
            };
            _tasks.Add(task);
            return task;
        }

        public Tasks.Task UpdateTask(int id, string title, bool isCompleted)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                task.Title = title;
                task.IsCompleted = isCompleted;
            }
            return task;
        }

        public bool DeleteTask(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                _tasks.Remove(task);
                return true;
            }
            return false;
        }
    }
}