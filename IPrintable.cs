using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Interfaces
{
    public interface IPrintable
    {
        public void Print();
    }

    public class Invoice : IPrintable
    {
        public void Print()
        {
            Console.WriteLine("Printing Invoice...");
        }
    }

    public class Report : IPrintable
    {
        public void Print()
        {
            Console.WriteLine("Printing Report...");
        }
    }

    public class Letter : IPrintable
    {
        public void Print()
        {
            Console.WriteLine("Printing Letter...");
        }
    }
}
