using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Interfaces
{
    public interface IPayment
    {
        public void ProcessPayment(decimal amount);
    }

    public class CreditCardPayment : IPayment
    {
        public void ProcessPayment(decimal amount)
        {
            var culture = new System.Globalization.CultureInfo("da-DK");
            Console.WriteLine($"Processing credit card payment of {amount.ToString("C", culture)}");
        }
    }

    public class PayPalPayment : IPayment
    {
        public void ProcessPayment(decimal amount)
        {
            var culture = new System.Globalization.CultureInfo("da-DK");
            Console.WriteLine($"Processing PayPal payment of {amount.ToString("C", culture)}");
        }
    }
}
