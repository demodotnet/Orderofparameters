using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orderofparameters
{
    class myclass
    {
        internal void Print(int a, string s)
        {
            Console.WriteLine("A VALUE IS " + a + "value of s is  " + s);
        }
        internal void Print(string a, int s)
        {
            Console.WriteLine("s VALUE IS " + s + "value of a is  " + a);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass obj=new myclass();
            obj.Print(10, "ABC");
            obj.Print("XYZ", 20);
            Console.WriteLine("Enter a number");
            int a=Convert.ToInt32(Console.ReadLine());

        }
    }
}
