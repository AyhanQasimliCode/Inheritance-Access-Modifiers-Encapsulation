using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance_Access_Modifiers_Encapsulation
{
    public class Car
    {
        private int _horsePower;

        public int HorsePower
        {
            get
            {
                if (_horsePower < 50)
                {
                    Console.WriteLine("100-den cox olmalidi");
                }
                return _horsePower;
            }
            set
            {
                _horsePower = value;
            }
        }
    }
}
