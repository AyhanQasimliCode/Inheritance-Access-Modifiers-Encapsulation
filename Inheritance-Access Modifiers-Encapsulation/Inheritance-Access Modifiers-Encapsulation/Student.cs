using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance_Access_Modifiers_Encapsulation
{
    public class Student : Person
    {
        public string Address { get; set; }

        public Student(string name, string surname) : base(name, surname)
        {
            
        }
    }
}
