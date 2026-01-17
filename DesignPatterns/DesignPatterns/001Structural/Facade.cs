using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns._001Structural
{
    /*
     * Facade Pattern provides a simple interface to a complex subsystem.
     * 
     * means Hide complexity behind one clean entry point.
     * 
     * eg:
     * 
     * Hotel Reception Desk
     *
     * Guest talks to one person (reception)
     *
     * Reception internally talks to:
     *
     * Room service
     * Housekeeping
     * Billing
     * Concierge
     *
     * Guest doesn’t care about internal complexity.
     * 
     */
    public class Facade
    {
        public class PaymentService
        {
            public void MakePayment()
            {
                Console.WriteLine("💳 Payment processed");
            }
        }

        public class InventoryService
        {
            public void ReserveStock()
            {
                Console.WriteLine("📦 Stock reserved");
            }
        }

        public class ShippingService
        {
            public void ShipOrder()
            {
                Console.WriteLine("🚚 Order shipped");
            }
        }

        public class NotificationService
        {
            public void SendEmail()
            {
                Console.WriteLine("📧 Order confirmation email sent");
            }
        }

        public class OrderFacade
        {
            private readonly PaymentService _paymentService;
            private readonly InventoryService _inventoryService;
            private readonly ShippingService _shippingService;
            private readonly NotificationService _notificationService;

            public OrderFacade()
            {
                _paymentService = new PaymentService();
                _inventoryService = new InventoryService();
                _shippingService = new ShippingService();
                _notificationService = new NotificationService();
            }

            public void PlaceOrder()
            {
                _paymentService.MakePayment();
                _inventoryService.ReserveStock();
                _shippingService.ShipOrder();
                _notificationService.SendEmail();
            }
        }

        public class FacadeClient
        {
            public static void run()
            {
                var orderFacade = new OrderFacade();
                orderFacade.PlaceOrder();
                // Client interacts with the Facade only  otherwise client would have to interact
                // with all subsystems directly (all the services)
                // which increases complexity and coupling. (the client need to concern about which order they should be called, etc)
            }
        }

    }
}
