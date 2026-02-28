using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Property
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person p=new Person();
            p.Id = 100;

            Console.WriteLine(p.Name);

            p.Name = "Suaib Ahmmed Nafees";

            Console.WriteLine(p.Id);

            Console.WriteLine(p.Name);

            p.Cgpa = 3.82;
            Console.WriteLine(p.Cgpa);

            Console.WriteLine(p.Grade);



        }
    }
}
