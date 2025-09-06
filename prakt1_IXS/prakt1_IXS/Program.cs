using prakt1_IXS;
using System.Linq;
using System;
public class Program
{
    public static void ListOfSudents()
    {
        var sorted = Student.students.OrderBy(s => s.Name).ToList(); //Сортирорвка
        for (int i = 0; i < sorted.Count; i++)
        {
            Console.WriteLine(1+i + ". " + sorted[i].Name + " " + Student.students[i].Age);
        }
    }
    public static void AddStudents(int count)
    {
        for (int i = 0; i < count; i++)
        {
            try
            {
                Console.WriteLine($"Введите имя студента №{1+i}: ");
                string name = Console.ReadLine();
                Console.WriteLine($"Введите возраст студента №{1+i}: ");
                int age = int.Parse(Console.ReadLine());
                if (Student.CheckStudent(name, age) == "")
                {
                    Student n = new Student(name, age);
                    Student.students.Add(n);
                }
                else
                {
                    Console.WriteLine(Student.CheckStudent(name, age));
                    --i;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                i = --i;
            }
        }
    }
    public static void AddStudents()
    {
        int i = 0;
        while (true)
        {
            try
            {
                Console.WriteLine($"Введите имя студента №{1+i}: ");
                string name = Console.ReadLine();
                if (name =="стоп"||name == "Стоп"||name=="СТОП"||name=="0")
                {
                    Console.WriteLine("Добавление завершено");
                    break;
                }
                Console.WriteLine($"Введите возраст студента №{1+i}: ");
                int age = int.Parse(Console.ReadLine());
                if (Student.CheckStudent(name, age) == "")
                {
                    Student n = new Student(name, age);
                    Student.students.Add(n);
                    i++;
                }
                else
                {
                    Console.WriteLine(Student.CheckStudent(name, age));
                    --i;
                }
            }
            catch
            {
                Console.WriteLine("Неверный формат данных!");
                i = --i;
            }
        }
    }
    private static void Main(string[] args)
    {
        AddStudents(3);
        
        while (true)
        {
            Console.Clear();
            try
            {
                Console.WriteLine($"Вы в меню:\n1. Показать список студентов\n2. Инфо(средний возраст, младший и старший)\n3. Добавить студентов\n4. Поиск студента");
                switch (int.Parse(Console.ReadLine()))
                {
                    case 1:
                        {
                            ListOfSudents();
                            break;
                        }
                    case 2: 
                        {
                            Console.WriteLine(Student.AVGstudents());
                            break;
                        }
                    case 3:
                        {
                            AddStudents();
                            break;
                        }
                    case 4: 
                        {
                            Console.WriteLine("Введите имя искомого студента");
                            string name = Console.ReadLine();
                            Student searched = Student.students.Find(s => s.Name == name);
                            if (searched != null)
                            {
                                Console.WriteLine($"Найден студент: {searched.Name} {searched.Age}");
                            }
                            else
                            {
                                Console.WriteLine("Студент не найден");
                            }
                            break;
                        }
                        default: break;
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine("Ошибка: "+ex);
            }
        }
    }
}