using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Interfaces
{
    public interface IMakeSound
    {
        public void MakeSound();
    }

    public class Dog : IMakeSound
    {
        public void MakeSound()
        {
            Console.WriteLine("Woof! Woof!");
        }
    }

    public class Cat : IMakeSound
    {
        public void MakeSound()
        {
            Console.WriteLine("Meow! Meow!");
        }
    }

    public class Cow : IMakeSound
    {
        public void MakeSound()
        {
            Console.WriteLine("Moo! Moo!");
        }
    }
}
