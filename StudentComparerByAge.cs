using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20260108_InterfacesDemo
{
    public class StudentComparerByAge: IComparer<Student>
    {
        public int Compare(Student? x, Student? y)
        {
            return -1 * x.Age.CompareTo(y.Age);
        }
    }
}
