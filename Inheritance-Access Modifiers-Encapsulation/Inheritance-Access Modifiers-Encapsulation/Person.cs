using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance_Access_Modifiers_Encapsulation
{
    public class Person
    {
        public string Name { get; set; }
        public  string Surname { get; set; }
        public byte Age { get; set; }

        public Person(string name, string surname)
        {
            Name = name;
            Surname = surname;
        }
    }
}
