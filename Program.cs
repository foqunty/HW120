using System;
using System.Collections.Generic;
using System.Globalization;

class Student
{
    public string Name { get; set; }
    private List<int> grades = new List<int>();

    public Student(string name)
    {
        Name = name;
    }

    public void AddGrade(int grade)
    {
        if (grade < 0 || grade > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(grade), "Grade must be between 0 and 100.");
        }
        grades.Add(grade);
    }

    public double GetAverage()
    {
        if (grades.Count == 0) return 0;

        int sum = 0;
        foreach (int grade in grades)
        {
            sum += grade;
        }
        return (double)sum / grades.Count;
    }
}

class Program
{
    static void Main()
    {
        string name;
        while (true)
        {
            Console.Write("Name: ");
            name = (Console.ReadLine() ?? "").Trim();

            if (!string.IsNullOrEmpty(name))
                break;

            Console.WriteLine("Name cannot be empty, again.");
        }

        Student student = new Student(name);

        int count = 1;
        while (count <= 3)
        {
            Console.Write($"Grade {count}: ");
            try
            {
                int grade = int.Parse(Console.ReadLine() ?? "");
                student.AddGrade(grade);
                count++;
            }
            catch (FormatException)
            {
                Console.WriteLine("Not a number, again.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Must be 0-100, again.");
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("Must be 0-100, again.");
            }
        }

        Console.WriteLine();
        string formattedAverage = student.GetAverage().ToString("F1", CultureInfo.InvariantCulture);
        string today = DateTime.Now.ToString("dd.MM.yyyy");

        Console.WriteLine($"{student.Name.ToUpper()}  {formattedAverage}  {today}");
    }
}
