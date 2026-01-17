using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns.Structural
{
    /*
     * Adapter Pattern
     * 
     * Adapter pattern works as a bridge between two incompatible interfaces.
     * 
     */

    // Adapter pattern using payment systems as an example

    public interface IPaymentProcessor // Target interface (legacy payment processor)
    {
        void ProcessPayment(decimal amount);
    }

    public interface IPaypalPaymentProcessor  // new payment processor interface
    {
        void MakePayment(decimal amount);
    }

    public class PayPalPaymentProcessor : IPaypalPaymentProcessor // new payment processor implementation
    {
        public void MakePayment(decimal amount)
        {
            Console.WriteLine($"Processing payment of ${amount} through PayPal.");
        }

    }

    public class PayPalAdapter : IPaymentProcessor // Adapter class should implement the target interface (here it is legacy payment processor)
    {
        private readonly IPaypalPaymentProcessor _payPalPaymentProcessor;
        public PayPalAdapter(IPaypalPaymentProcessor payPalPaymentProcessor) // Adapter class takes an instance of the new service to be adapted to use in the legacy system 
        {
            _payPalPaymentProcessor = payPalPaymentProcessor;
        }
        public void ProcessPayment(decimal amount)
        {
            _payPalPaymentProcessor.MakePayment(amount);
        }
    }

   public class AdapterPaymentClient
   {
        public static void MakePayment()
        {
            IPaymentProcessor paymentProcessor = new PayPalAdapter(new PayPalPaymentProcessor());
            paymentProcessor.ProcessPayment(100.0m);
        }
    }


}