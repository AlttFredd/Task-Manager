using System;
using System.Collections.Generic;

namespace TaskManager
{
     class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1. Посмотреть все задачи");
            Console.WriteLine("9. Выход");
            string number = Console.ReadLine(); 
            if (number == "1")
            {
              
            } 
        }
    }
    class TaskItem
    {
        public int Id { get; init; }
        public required string Name { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; init; } = DateTime.Now;
    }
    public class TaskManager
    {
        List<TaskItem> _tasks = new List<TaskItem>();
        private int nextId = 1;
        public void AddTask(string title)
        {
            TaskItem newTask = new TaskItem()
            {
                Name = title,
                Id = nextId,
                IsCompleted = false,
            };
            title = Console.ReadLine();
            _tasks.Add(newTask);
            Console.WriteLine($"Задача '{title}' успешно добавлена с ID '{nextId}' ");
            nextId++;
        }
        public void RemoveTask(string title)
        {
            TaskItem ReTask = new TaskItem()
            {
               Name = title,
               Id =nextId,
               IsCompleted =false,
            };
            Console.WriteLine("Введите ID выбранной задачи для её удаления.");
            var idCheck = Console.ReadLine();
            _tasks.Remove(ReTask);
        }
        public void CheckTasks()
        {
            foreach (var item in _tasks)
            {
                Console.WriteLine(item.Name);
            }
        }
    }
}
