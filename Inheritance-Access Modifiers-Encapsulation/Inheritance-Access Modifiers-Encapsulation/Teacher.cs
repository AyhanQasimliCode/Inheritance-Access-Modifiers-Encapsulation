using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance_Access_Modifiers_Encapsulation
{
    public class Teacher : Person
    {
        public decimal Salary { get; set; }


        public Teacher(string name, string surname) : base(name, surname)
        {
        }
    }
}
