using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Z_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student1 = new Student();
            student1.PrintInfo();

            Student student2 = new Student("Иван");
            student2.PrintInfo();

            Student student3 = new Student("Мария", 20);
            student3.PrintInfo();

            Student student4 = new Student("Саша", 19, "444", 4.5);
            student4.PrintInfo();

            Console.WriteLine($"Общее количество студентов: {Student.GetTotalStudents()}");
        }
    }
    class Student
    {
        public string Name;
        public int Age;
        public string Group;
        public double AverageGrade;
        public static int totalStudents;
        public Student() 
        {
            Name = "Неизвестно";
            Age = 18;
            Group = "Не определена";
            AverageGrade = 0;
            totalStudents++;
        }
        public Student(string name) : this(name, 18, "Не определена", 0)
        {
        }
        public Student(string name, int age) : this(name,age, "Не определена",0)
        {
        }
        public Student(string name, int age, string group, double averageGrade)
        {
            Name = name;
            Age = age;
            Group = group;
            AverageGrade = averageGrade;
            totalStudents++;
        }
        public static int GetTotalStudents()
        {
            return totalStudents;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Имя: {Name}");
            Console.WriteLine($"Возраст: {Age}");
            Console.WriteLine($"Группа: {Group}");
            Console.WriteLine($"Средний бал: {AverageGrade}");
            Console.WriteLine();
        }
    }
}
