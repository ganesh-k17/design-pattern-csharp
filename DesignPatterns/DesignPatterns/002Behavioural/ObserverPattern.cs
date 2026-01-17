using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns._002Behavioural
{
    /*
     * Observer Pattern allows multiple objects to be notified automatically when another object’s state changes.
     * 
     * One → Many notification
     * 
     * one to many dependency between objects so that when one object changes state, all its dependents are notified and updated automatically.
     * 
     * eg:
     * 
     * Stock Market App
     *
     * A Stock changes price
     *
     * Many users want updates:
     *
     * Mobile App
     *
     * Email Service
     *
     * Dashboard Screen
     * 
     * Subject (Publisher)
     *   ├── Observer 1
     *   ├── Observer 2
     *   └── Observer 3
     *
     */

    public class ObserverPattern
    {
        public interface IObserver  // Observer
        {
            void Update(decimal price);
        }

        public interface IStock  // Subject
        {
            void Attach(IObserver observer);
            void Detach(IObserver observer);
            void Notify();
        }

        public class Stock : IStock // Concrete Subject
        {
            private readonly List<IObserver> _observers = new();
            private decimal _price;

            public void Attach(IObserver observer)
            {
                _observers.Add(observer);
            }

            public void Detach(IObserver observer)
            {
                _observers.Remove(observer);
            }

            public void SetPrice(decimal price)
            {
                _price = price;
                Notify();
            }

            public void Notify()
            {
                foreach (var observer in _observers)
                {
                    observer.Update(_price);
                }
            }
        }

        public class MobileApp : IObserver // Concrete Observer
        {
            public void Update(decimal price)
            {
                Console.WriteLine($"Mobile App notified: Stock price = {price}");
            }
        }

        public class EmailService : IObserver // Concrete Observer
        { 
            public void Update(decimal price)
            {
                Console.WriteLine($"Email sent: Stock price updated to {price}");
            }
        }

        public class StockClient // Client
        {
            public static void Run()
            {
                var stock = new Stock();

                var mobile = new MobileApp();
                var email = new EmailService();

                stock.Attach(mobile);
                stock.Attach(email);

                stock.SetPrice(120.50m); // this will notify all observers (mobile and email)
                stock.SetPrice(125.75m); // this will notify all observers (mobile and email)
            }
        }
    }
}
