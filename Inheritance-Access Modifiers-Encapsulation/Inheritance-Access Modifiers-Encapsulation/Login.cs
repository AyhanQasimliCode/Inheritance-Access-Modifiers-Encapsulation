using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance_Access_Modifiers_Encapsulation
{
    public class Login
    {
        public static void Check(string email, string password)
        {
            if (email == "emil@code.edu.az" && password == "12345")
            {
                Console.WriteLine("Girish olundu");
            }
            else
            {
                Console.WriteLine("Mail ve yaxud password sehvdir");
            }
        }
    }
}
