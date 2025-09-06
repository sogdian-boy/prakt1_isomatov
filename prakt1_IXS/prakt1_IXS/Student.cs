using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prakt1_IXS
{
    class Student
    {
        public static List<Student> students = new List<Student>();
        private string name;
        private int age;
       
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Age
        {
            get { return age; }
            set { age = value; }
        }
        public Student(string n, int a)
        {
            name = n;
            age = a;
        }
        
        public static string CheckStudent(string name, int age)//Проверка корректности
        {
            if (name.Length >=3)
            {
                for(int i = 0; i< name.Length;i++)
                {
                    if (!char.IsLetter(name[i]))
                    {
                        return "Недействительное имя \n";
                    }
                }
            }
            if (age<14)
            {
                return "Студент слишком молод";
            }
            return "";
        }
        public static string AVGstudents() //Нахожение мин макс и среднего
        {
            double avgAge = students.Average(s => s.Age);
            int minAge = students.Min(s => s.Age);
            int maxAge = students.Max(s => s.Age);
            return $"Cредний возраст: {Math.Round(avgAge)}\n" +
                $"Минимальный возраст: {minAge}\n" +
                $"Максимальный возраст: {maxAge}\n" +
                $"Количество студентов: {students.Count}\n";
        }
    }
}
