

namespace TaskManager
{
    class Program
    {

        static void Main(string[] args)
        {
            TaskManager manager = new TaskManager();   

            while (true)
            {
                Console.WriteLine("---> Менеджер Задач <---");
                Console.WriteLine("1. Посмотреть все задачи");
                Console.WriteLine("2. Создать задачу");
                Console.WriteLine("3. Удалить задачу");
                Console.WriteLine("4. Изменить название задачи");
                Console.WriteLine("5. Сделать задачу выполненной");
                Console.WriteLine("9. Выход");
                string number = Console.ReadLine();
                if (number == "1")
                {
                    Console.Clear();
                    manager.CheckTasks();
                    Console.Clear();
                }
                else if (number == "2")
                {
                    Console.Clear();
                    Console.WriteLine("Введите имя задачи:");
                    string title = Console.ReadLine();
                    manager.AddTask(title);
                    Console.WriteLine("Нажмите любую клавишу для продолжения:");
                    Console.ReadKey();
                    Console.Clear();
                }

                else if (number == "3")
                {
                    Console.Clear();
                    Console.Write("Введите ID задачи для её удаления: ");
                    var input = Console.ReadLine();
                    int id = int.Parse(input);

                    manager.RemoveTask(id);
                    Console.WriteLine(string.Empty);
                    Console.WriteLine("Введите любую клавишу для выхода:");
                    Console.ReadKey();
                    Console.Clear();
                }
                else if (number == "4")
                {
                    manager.FullChangeTitle();
                }
                else if (number == "5")
                {
                    manager.FullChangeMark();
                }

                else if (number == "9")
                {
                    Console.Clear();
                    Console.WriteLine("Нажмите любую клавишу для выхода:");
                    Console.ReadKey();
                    Console.Clear();
                    Console.WriteLine("Спасибо за использование!");
                    return;
                }
                else if (number == null)
                {
                    Console.Clear();
                    Console.WriteLine("Ошибка. Попробуйте ввести другую цифру.");
                    Console.WriteLine("Нажмите любую клавишу для продолжения:");
                    Console.ReadKey();
                    Console.Clear();
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Можно вводить только указанные числа. Нажмите любую клавишу для продолжения:");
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
            Console.WriteLine($"Задача '{title}' успешно добавлена с ID {newTask.Id} ");
            nextId++;
        }
        public void RemoveTask(int id)
        {
            int index = _tasks.FindIndex(t => t.Id == id);
            if (index == -1)
            {
                Console.WriteLine("Задача с ID " + id + " не найдена.");
                return;
            }
            _tasks.RemoveAt(index);
            Console.WriteLine($"Задача с ID: " + id + " успешно удалена");
        }
        public void CheckTasks()
        {
            int numbers = 1;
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
                Console.WriteLine($"==================Задача № {numbers}================");
                Console.WriteLine("--------------------------------------------");
                Console.Write("Название задачи: ");
                Console.WriteLine(item.Name);
                Console.Write("ID задачи: ");
                Console.WriteLine(item.Id);
                Console.Write("Дата создания задачи: ");
                Console.WriteLine(item.CreatedAt);
                if (item.IsCompleted == false)
                {
                    Console.WriteLine("Статус: задача не выполнена");
                }
                else if (item.IsCompleted == true)
                {
                    Console.WriteLine("Статус: задача выполнена");
                }
                Console.WriteLine("--------------------------------------------");
                numbers++;
                Console.WriteLine(string.Empty);
            }
            Console.WriteLine("Нажмите любую клавишу для выхода:");
            Console.ReadKey();
        }
        public void ChangeTitle(int id, string newTask)
        {
            Console.Clear();
            int index = _tasks.FindIndex(t => t.Id == id);
            if (index == -1)
            {
                Console.WriteLine("Задача с ID " + id + " не найдена. Нажмите любую клавишу для продолжения:");
                Console.ReadKey();
                Console.Clear();
                return;
            }
            if (string.IsNullOrWhiteSpace(newTask))
            {
                Console.WriteLine("Имя для задачи обязательно. Нажмите любую клавишу для продолжения:");
                Console.ReadKey();
                Console.Clear();
                return;
            }
            else
            {
                Console.WriteLine("Имя задачи с ID " + id + " успешно заменено на: " + newTask);
            }
            _tasks[index].Name = newTask.Trim();
        }
        public void FullChangeTitle()
        {
            Console.Clear();
            if (_tasks.Count == 0)
            {
                Console.WriteLine("У вас сейчас нет задач, которые можно бы было изменить. Нажмите любую клавишу для продолжения.");
                Console.ReadKey();
                Console.Clear();
                return;
            }
            Console.Write("Введите ID задачи, у которой хотите изменить название: ");
            string _id = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(_id))
            {
                Console.WriteLine("Ошибка. Нажмите любую клавишу для продолжения:");
                Console.ReadKey();
                Console.Clear();
                return;
            }
            var id = int.Parse(_id);
            Console.WriteLine("Введите новое название задачи: ");
            string newTask = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(newTask))
            {
                Console.WriteLine("Ошибка. Нажмите любую клавишу для продолжения:");
                Console.ReadKey();
                Console.Clear();
                return;
            }
            ChangeTitle(id, newTask);
            Console.WriteLine("Нажмите любую клавишу для продолжения:");
            Console.ReadKey();
            Console.Clear();
        }
        public void ChangeMark(int id)
        {
            Console.Clear();
            int index = _tasks.FindIndex(t => t.Id == id);
            if (index == -1)
            {
                Console.WriteLine("Задача с ID " + id + " не найдена. Нажмите любую клавишу для продолжения:");
                Console.ReadKey();
                Console.Clear();
                return;
            }
            if (_tasks[index].IsCompleted == true)
            {
                Console.WriteLine("Задача уже выполнена. Нажмите любую клавишу для продолжения:");
                Console.ReadKey();
                Console.Clear();
                return;
            }
            _tasks[index].IsCompleted = true;
            Console.WriteLine("Задача получила статус выполненной. Нажмите любую клавишу для продолжения:");
            Console.ReadKey();
            Console.Clear();
            return;
        }
        public void FullChangeMark()
        {
            Console.Clear();
            if (_tasks.Count == 0)
            {
                Console.WriteLine("У вас нет задач, которым можно изменить статус. Нажмите любую клавишу для продолжения:");
                Console.ReadKey();
                Console.Clear();
                return;
            }
            Console.Write("Введите ID задачи, которую хотите отметить выполненной: ");
            string id = Console.ReadLine();
            if (int.TryParse(id, out int _id))
            {
                ChangeMark(_id);
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Можно ввести только ID задачи. Нажмите любую клавишу для продолжения:");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
