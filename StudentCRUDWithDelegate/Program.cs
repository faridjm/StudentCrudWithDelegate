namespace StudentCRUDWithDelegate
{
    internal class Program
    {
        private static readonly List<Student> _students =
        [
            new Student(1, "Alice", 20),
            new Student(2, "Bob", 22),
            new Student(3, "Charlie", 21)
        ];



        static void Main(string[] args)
        {
            var commandDictionary = new Dictionary<string, Action>
            {
                { "1", Add },
                { "2", Update },
                { "3", Delete },
                { "4", Print }
            };
            string command; 
            while (true)
            {
                PrintMenu();
                command = Console.ReadLine();
                if(string.IsNullOrEmpty(command))
                {
                    Console.WriteLine("Invalid command. Please try again.");
                    continue;
                }

                //if (commandDictionary.ContainsKey(command))
                //{
                //    var commandMethod = commandDictionary[command];
                //    commandMethod.Invoke();

                //}

                if (commandDictionary.TryGetValue(command, out Action commandAction))
                {
                    commandAction.Invoke();
                }
                else
                {
                    Console.WriteLine("Invalid command. Please try again.");
                }
            }
        }

        static void Add()
        {
            Console.WriteLine("Current students: ");
            foreach (var item in _students)
            {
                
                Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Age: {item.Age}");
            }
            Console.WriteLine("Enter student ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
            {
                Console.WriteLine("Invalid ID. Please try again.");
                return;
            }

            if (_students.Any(s => s.Id == id))
            {
                Console.WriteLine("A student with this ID already exists.");
                return;
            }

            Console.WriteLine("Enter student name: ");
            var name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be empty. Please try again.");
                return;
            }

            Console.WriteLine("Enter student age: ");
            if (!int.TryParse(Console.ReadLine(), out int age) || age <= 0)
            {
                Console.WriteLine("Invalid age. Please try again.");
                return;
            }

            var student = new Student(id, name, age);
            _students.Add(student);
            Console.WriteLine("Student added successfully."); 
        }

        static void Delete()
        {
            Console.WriteLine("Current students: ");
            foreach (var item in _students)
            {

                Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Age: {item.Age}");
            }
            Console.WriteLine("Enter student ID to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
            {
                Console.WriteLine("Invalid ID. Please try again.");
                return;
            }

            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                Console.WriteLine("Student not found.");
                return;
            }

            _students.Remove(student);
            Console.WriteLine("Student deleted successfully.");
        }

        static void Update()
        {
            Console.WriteLine("Current students: ");
            foreach (var item in _students)
            {

                Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Age: {item.Age}");
            }
            Console.WriteLine("Enter student ID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
            {
                Console.WriteLine("Invalid ID. Please try again.");
                return;
            }

            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                Console.WriteLine("Student not found.");
                return;
            }

            Console.WriteLine($"Enter new name (current: {student.Name}, leave empty to keep current): ");
            var name = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name))
            {
                student.Name = name;
            }

            Console.WriteLine($"Enter new age (current: {student.Age}, leave empty to keep current): ");
            var ageInput = Console.ReadLine();
            if (int.TryParse(ageInput, out int age) && age > 0)
            {
                student.Age = age;
            }

            Console.WriteLine("Student updated successfully.");
        }

        static void Print()
        {
            foreach (var student in _students)
            {
                Console.WriteLine($"ID: {student.Id}, Name: {student.Name}, Age: {student.Age}");
            }
        }

        static void PrintMenu()
        {
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Update Student");
            Console.WriteLine("3. Delete Student");
            Console.WriteLine("4. Print Students");
            Console.Write("Please enter a command: ");
        }
    }
}
