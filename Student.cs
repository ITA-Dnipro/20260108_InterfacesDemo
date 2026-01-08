using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20260108_InterfacesDemo
{
    public class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Student(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public override string ToString()
        {
            return string.Format("Student(Name: {0}, Age: {1})", Name, Age);
        }

        //public override string ToString()
        //{
        //    return $"Student(Name: {Name}, Age: {Age})";
        //}
    }
}
