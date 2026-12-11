using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FinalTasks
{
    public class Student
    {
        public string Name { get; set; }
        public string Group { get; set; }
        public int EventsCount { get; set; }

        public Student(string name, string group)
        {
            Name = name;
            Group = group;
            EventsCount = 0;
        }
    }

    public class Person
    {
        public string Name { get; set; }
        public string Hobby { get; set; }

        public Person(string name, string hobby)
        {
            Name = name;
            Hobby = hobby;
        }

        public void React(string eventName)
        {
            Console.WriteLine($"-> {Name} (хобби: {Hobby}) рад событию '{eventName}'!");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== ЗАДАЧА 1: МЕРОПРИЯТИЯ ===");
            SolveTask1();

            Console.WriteLine("\n========================================\n");

            Console.WriteLine("=== ЗАДАЧА 2: ХОББИ ===");
            SolveTask2();

            Console.ReadKey();
        }

        static void SolveTask1()
        {
            string studentsFile = @"C:\Users\Влад\Downloads\students.txt";
            string eventsFile = @"C:\Users\Влад\Downloads\events.txt";

            if (!File.Exists(studentsFile))
            {
                Console.WriteLine($"Ошибка: Файл {studentsFile} не найден!");
                return;
            }

            List<Student> students = new List<Student>();
            foreach (string line in File.ReadAllLines(studentsFile))
            {
                string[] parts = line.Split(';');
                if (parts.Length == 2)
                {
                    students.Add(new Student(parts[0].Trim(), parts[1].Trim()));
                }
            }

            if (students.Count == 0)
            {
                Console.WriteLine("Файл со студентами пуст.");
                return;
            }

            Console.WriteLine("Введите название мероприятия:");
            string eventName = Console.ReadLine();

            Console.WriteLine("Сколько человек нужно от каждой группы?");
            if (!int.TryParse(Console.ReadLine(), out int countPerGroup) || countPerGroup <= 0)
            {
                Console.WriteLine("Введено неверное число.");
                return;
            }

            var groups = students.GroupBy(s => s.Group);
            List<Student> selected = new List<Student>();

            foreach (var group in groups)
            {
                var sortedGroup = group.OrderBy(s => s.EventsCount).ToList();

                for (int i = 0; i < countPerGroup && i < sortedGroup.Count; i++)
                {
                    selected.Add(sortedGroup[i]);
                    sortedGroup[i].EventsCount++;
                }
            }

            
            string eventInfo = $"Мероприятие: {eventName} | Дата: {DateTime.Now.ToShortDateString()}\n";
            foreach (var s in selected)
            {
                eventInfo += $"   {s.Name} (группа: {s.Group})\n";
            }
            eventInfo += "\n"; 

            
            File.AppendAllText(eventsFile, eventInfo);

            Console.WriteLine($"\nУспешно! Выбрано {selected.Count} студентов. Записано в {eventsFile}");
        }

        static void SolveTask2()
        {
            List<Person> people = new List<Person>
            {
                new Person("Иван", "Сериалы"),
                new Person("Анна", "Концерты"),
                new Person("Олег", "Книги"),
                new Person("Мария", "Сериалы")
            };

            Console.WriteLine("Введите событие (например: Сериал, Концерт или Книга):");
            string eventName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(eventName))
            {
                Console.WriteLine("Событие не введено.");
                return;
            }

            Console.WriteLine("\nРеакции людей:");
            bool found = false;

            foreach (var person in people)
            {
                string searchHobby = person.Hobby.ToLower().TrimEnd('ы');
                if (eventName.ToLower().Contains(searchHobby))
                {
                    person.React(eventName);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Никто не заинтересовался этим событием.");
            }
        }
    }
}