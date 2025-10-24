using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoLibrary
{
    public class TaskItem
    {
        private int _taskId;
        private string _title;
        private string _description;
        private DateTime _dueDate;
        private bool _isCompleted;

        // Public Properties (Encapsulation)
        public int TaskId
        {
            get { return _taskId; }
            set { _taskId = value; }
        }

        public string Title
        {
            get { return _title; }
            set { _title = value ?? ""; }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value ?? ""; }
        }

        public DateTime DueDate
        {
            get { return _dueDate; }
            set { _dueDate = value; }
        }

        public bool IsCompleted
        {
            get { return _isCompleted; }
            set { _isCompleted = value; }
        }
    }
}
