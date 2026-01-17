using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns._000Creational
{
    public class Factory
    {
        public interface IPayment
        {
            void Pay(decimal amount);
        }

        public class CardPayment : IPayment
        {
            public void Pay(decimal amount)
            {
                Console.WriteLine($"Paid {amount} using Card");
            }
        }

        public class UpiPayment : IPayment
        {
            public void Pay(decimal amount)
            {
                Console.WriteLine($"Paid {amount} using UPI");
            }
        }

        public static class PaymentFactory
        {
            public static IPayment Create(string type)
            {
                return type switch
                {
                    "Card" => new CardPayment(),
                    "UPI" => new UpiPayment(),
                    _ => throw new NotSupportedException("Payment type not supported")
                };
            }
        }

        public static class FactoryClient
        {
            public static void MakePayment()
            {
                IPayment payment = PaymentFactory.Create("Card");
                payment.Pay(100.0m);
                payment = PaymentFactory.Create("UPI");
                payment.Pay(200.0m);
            }
        }

    }
}
