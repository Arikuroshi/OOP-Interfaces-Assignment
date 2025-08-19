using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Interfaces
{
    public interface IWeapon
    {
        public int Attack();
    }

    public class Sword : IWeapon
    {
        public int Attack()
        {
            Console.WriteLine("Swinging the sword!");
            return 10; // Example damage value
        }
    }
    public class Bow : IWeapon
    {
        public int Attack()
        {
            Console.WriteLine("Shooting an arrow!");
            Random random = new Random();
            return random.Next(5, 15); // Example damage value between 5 and 15
        }
    }
    public class Staff : IWeapon
    {
        public int Attack()
        {
            Console.WriteLine("Casting a spell!");
            int magicDamageScale = 2;
            Random random = new Random();
            return random.Next(1, 10) * magicDamageScale; // Example damage value scaled by magic
        }
    }
}
