using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Interfaces
{
    public interface IDrivable
    {
        public void Start();
        public void Stop();
    }

    public class Vehicle : IDrivable
    {
        // Properties
        public string? Brand { get; set; }
        public void Start()
        {
            Console.WriteLine("Vehicle started.");
        }
        public void Stop()
        {
            Console.WriteLine("Vehicle stopped.");
        }
    }

    public class Car : IDrivable
    {
        public void Start()
        {
            Console.WriteLine("Car started.");
        }
        public void Stop()
        {
            Console.WriteLine("Car stopped.");
        }
    }

    public class Motorcycle : IDrivable
    {
        public void Start()
        {
            Console.WriteLine("Motorcycle started.");
        }
        public void Stop()
        {
            Console.WriteLine("Motorcycle stopped.");
        }
    }
}
