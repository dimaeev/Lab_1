using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;

class Student
{
  public string LastName { get; set; }
  public string FirstName { get; set; }
  public int Group { get; set; }
  public int Grade { get; set; }
}

class Program
{
  static void Main()
  {
    string filePath = "students.json";

    // (а) Генерация данных
    var students = new List<Student>
        {
            new Student { LastName = "Иванов", FirstName = "Иван", Group = 1, Grade = 5 },
            new Student { LastName = "Петров", FirstName = "Петр", Group = 1, Grade = 4 },
            new Student { LastName = "Сидоров", FirstName = "Сидор", Group = 2, Grade = 5 },
            new Student { LastName = "Кузнецов", FirstName = "Никита", Group = 1, Grade = 3 },
            new Student { LastName = "Смирнова", FirstName = "Анна", Group = 2, Grade = 4 }
        };

    // Сохраняем в JSON
    File.WriteAllText(filePath, JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true }));

    Console.WriteLine("Данные сохранены в students.json");

    // (б) Считываем данные из файла
    string jsonData = File.ReadAllText(filePath);
    var loadedStudents = JsonSerializer.Deserialize<List<Student>>(jsonData);

    // Задаем условия поиска
    int group;
    while (true)
    {
      Console.Write("Введите группу(1 или 2): ");
      if (int.TryParse(Console.ReadLine(), out group) && group >= 1 && group <= 2)
        break;

      Console.WriteLine("Ошибка: есть только 1 и 2 группа");
    }

    int grade;
    while (true)
    {
      Console.Write("Введите оценку (от 1 до 5): ");
      if (int.TryParse(Console.ReadLine(), out grade) && grade >= 1 && grade <= 5)
        break;

      Console.WriteLine("Ошибка: введите число от 1 до 5.");
    }

    // Фильтруем
    var result = loadedStudents
        .Where(s => s.Group == group && s.Grade == grade)
        .ToList();

    // Вывод
    Console.WriteLine($"\nСтуденты из группы {group} с оценкой {grade}:");
    foreach (var student in result)
    {
      Console.WriteLine($"{student.LastName} {student.FirstName}");
    }

    if (result.Count == 0)
    {
      Console.WriteLine("Таких студентов нет.");
    }
  }
}