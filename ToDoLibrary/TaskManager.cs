using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoLibrary
{
    public class TaskManager
    {
        private List<TaskItem> _tasks = new List<TaskItem>();
        private int _nextId = 1;

        // Add new task
        public void AddTask(TaskItem task)
        {
            task.TaskId = _nextId++;
            _tasks.Add(task);
        }

        // Update existing task
        public bool UpdateTask(int id, TaskItem updatedTask)
        {
            var task = _tasks.FirstOrDefault(t => t.TaskId == id);
            if (task == null) return false;

            task.Title = updatedTask.Title;
            task.Description = updatedTask.Description;
            task.DueDate = updatedTask.DueDate;
            task.IsCompleted = updatedTask.IsCompleted;
            return true;
        }

        // Delete task by ID
        public bool DeleteTask(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.TaskId == id);
            if (task == null) return false;

            _tasks.Remove(task);
            return true;
        }

        // Mark as completed
        public bool MarkAsCompleted(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.TaskId == id);
            if (task == null) return false;

            task.IsCompleted = true;
            return true;
        }

        // Get all tasks
        public List<TaskItem> GetAllTasks()
        {
            return new List<TaskItem>(_tasks);
        }

        // Get completed tasks
        public List<TaskItem> GetCompletedTasks()
        {
            return _tasks.Where(t => t.IsCompleted).ToList();
        }

        // Get pending tasks
        public List<TaskItem> GetPendingTasks()
        {
            return _tasks.Where(t => !t.IsCompleted).ToList();
        }
    }
}
