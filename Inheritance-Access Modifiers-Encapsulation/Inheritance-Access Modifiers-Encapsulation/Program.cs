using System.Reflection;

namespace Inheritance_Access_Modifiers_Encapsulation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //Car car = new();
            //car.HorsePower = 200;
            //Console.WriteLine(car.HorsePower);
            //Teacher teacher = new("Seid","Nuraliyev");

            //typeof(Teacher).GetProperty("Salary", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(teacher, 10000m);


            //var teacherSalary = typeof(Teacher).GetProperty("Salary", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(teacher);

            //Console.WriteLine(teacherSalary);
            //Student student = new("Gulare","Abbasova");


            //Console.WriteLine(teacher.Name + ","+ teacher.Surname);

            //2

            //Console.Write("Bir eded daxil edin: ");
            //int number = Convert.ToInt32(Console.ReadLine());

            //int result = Factorial.FindFactorial(number);
            //Console.WriteLine($"{number}! = {result}");

            //3

            Console.Write("Mail daxil edin: ");
            string email = Console.ReadLine();

            Console.Write("Sifre daxil edin: ");
            string password = Console.ReadLine();

            Login.Check(email, password);

        }
    }
}
