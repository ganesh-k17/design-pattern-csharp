using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns.Structural
{
    /*
     * Decorator Pattern
     * 
     * Decorator pattern allows behavior to be added to an individual object, either statically or dynamically, 
     * without affecting the behavior of other objects from the same class.
     * 
     */

    public interface ICoffee
    {
        string GetDescription();
        double GetCost();
    }

    public class SimpleCoffee : ICoffee
    {
        public string GetDescription() => "Simple Coffee";
        public double GetCost() => 2.0;
    }

    public class MilkCoffeeDecorator : ICoffee   // Decorator and the Component share the same interface
    {
        private readonly ICoffee _coffee;
        public MilkCoffeeDecorator(ICoffee coffee) // Decorator takes a Component instance to get it decorated
        {
            _coffee = coffee;
        }
        public string GetDescription() => _coffee.GetDescription() + ", Milk";
        public double GetCost() => _coffee.GetCost() + 0.5;
    }

    public class SugarCoffeeDecorator : ICoffee
    {
        private readonly ICoffee _coffee;
        public SugarCoffeeDecorator(ICoffee coffee)
        {
            _coffee = coffee;
        }
        public string GetDescription() => _coffee.GetDescription() + ", Sugar";
        public double GetCost() => _coffee.GetCost() + 0.2;
    }

    public class DecoratorCoffeeClient
    {
        public static void CreateCoffee()
        {
            ICoffee coffee = new SimpleCoffee();
            Console.WriteLine($"{coffee.GetDescription()} : ${coffee.GetCost()}");
            coffee = new MilkCoffeeDecorator(coffee);
            Console.WriteLine($"{coffee.GetDescription()} : ${coffee.GetCost()}");
            coffee = new SugarCoffeeDecorator(coffee);
            Console.WriteLine($"{coffee.GetDescription()} : ${coffee.GetCost()}");
        }
    }
}
