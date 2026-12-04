using System;
using System.Collections.Generic;

namespace TaskManager
{
     class Program
    {

        static void Main(string[] args)
        {
            TaskManager manager = new TaskManager();

            while (true)
            {
                Console.WriteLine("---> Менеждер Задач <---");
                Console.WriteLine("1. Посмотреть все задачи");
                Console.WriteLine("2. Создать задачу");
                Console.WriteLine("3. Удалить задачу");
                Console.WriteLine("9. Выход");
                string number = Console.ReadLine();
                if (number == "1")
                {
                    Console.Clear();
                    manager.CheckTasks();
                    Console.Clear();
                }
                if (number == "2")
                {
                    Console.Clear();
                    Console.WriteLine("Введите имя задачи:");
                    string title = Console.ReadLine();
                    manager.AddTask(title);
                    Console.WriteLine("Нажмите любую клавишу для продолжения:");
                    Console.ReadKey();
                    Console.Clear();
                }

                if (number == "3")
                {
                    Console.Clear();
                    Console.WriteLine("Введите ID задачи для её удаления");
                    var input = Console.ReadLine();
                    int id = int.Parse(input);
                    manager.RemoveTask(id);
                    Console.WriteLine($"Задача с ID:" + id + "успешно удалена");
                    Console.WriteLine("Введите любую клавишу для выхода:");
                    Console.ReadKey();
                    Console.Clear();
                }
                
                if (number == "9")
                {
                    Console.Clear();
                    Console.WriteLine("Нажмите любую клавишу для выхода:");
                    Console.ReadKey();
                    Console.Clear();
                    return;
                }
                if (number == null )
                {
                    Console.Clear();
                    Console.WriteLine("Ошибка. Попробуйте ввести другую цифру.");
                    Console.WriteLine("Нажмите любую клавишу для продолжения:");
                    Console.ReadKey();
                    Console.Clear();
                }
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
        private int nextId = 0;
        public void AddTask(string title)
        {
            TaskItem newTask = new TaskItem()
            {
                Name = title,
                Id = nextId,
                IsCompleted = false,
            };
            _tasks.Add(newTask);
            Console.WriteLine($"Задача '{title}' успешно добавлена с ID '{newTask.Id}' ");
            nextId++;
        }
        public void RemoveTask(int id)
        {
            Console.WriteLine("Введите ID выбранной задачи для её удаления.");
            int index = _tasks.FindIndex(t => t.Id == id);
            if (index == -1)
            {
                Console.WriteLine("Задача с ID" + id + "не найдена.");
                return;
            }
            _tasks.RemoveAt(index);
        }
        public void CheckTasks()
        {
            if (_tasks.Count == 0)
            {
                Console.Clear();
                Console.WriteLine("Задач пока нет.");
                Console.WriteLine("Нажмите любую клавишу для выхода:");
                Console.ReadKey();
                Console.Clear();
                return;
            }
            foreach (var item in _tasks)
            {
                Console.WriteLine("--------------------------------------------");
                Console.Write("Название задачи: ");
                Console.WriteLine(item.Name);
                Console.Write("ID задачи: ");
                Console.WriteLine(item.Id);
                Console.Write("Дата создания задачи: ");
                Console.WriteLine(item.CreatedAt);
                if (item.IsCompleted == false)
                {
                    Console.WriteLine("Задача невыполнена.");
                }
                else if (item.IsCompleted == true)
                {
                    Console.WriteLine("Задача выполнена.");
                }
                Console.WriteLine("--------------------------------------------");
                Console.WriteLine("");
            }
            Console.WriteLine("Нажмите любую клавишу для выхода:");
            Console.ReadKey();
        }
        public void ChangeTitle()
        {

        }
    }
}
