using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns._000Creational
{
    public class BuilderPattern
    {
        public class Burger
        {
            public string Bun { get; set; }
            public string Patty { get; set; }
            public bool Cheese { get; set; }
            public bool Lettuce { get; set; }
            public string Sauce { get; set; }
        }

        public interface IBurgerBuilder
        {
            IBurgerBuilder AddBun(string bun);
            IBurgerBuilder AddPatty(string patty);
            IBurgerBuilder AddCheese();
            IBurgerBuilder AddLettuce();
            IBurgerBuilder AddSauce(string sauce);
            Burger Build();
        }

        public class BurgerBuilder : IBurgerBuilder
        {
            private readonly Burger _burger = new Burger();

            public IBurgerBuilder AddBun(string bun)
            {
                _burger.Bun = bun;
                return this;
            }

            public IBurgerBuilder AddPatty(string patty)
            {
                _burger.Patty = patty;
                return this;
            }

            public IBurgerBuilder AddCheese()
            {
                _burger.Cheese = true;
                return this;
            }

            public IBurgerBuilder AddLettuce()
            {
                _burger.Lettuce = true;
                return this;
            }

            public IBurgerBuilder AddSauce(string sauce)
            {
                _burger.Sauce = sauce;
                return this;
            }

            public Burger Build()
            {
                return _burger;
            }
        }

        public class BurgerClient
        {
            public BurgerClient()
            {
                var burger = new BurgerBuilder()
                .AddBun("Wheat")
                .AddPatty("Chicken")
                .AddCheese()
                .AddSauce("Mayo")
                .Build();

            }
        }



    }
}
