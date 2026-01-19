using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DesignPatterns._000Creational
{
    public class AbstractFactory
    {
        public interface IButton
        {
            void Render();
        }

        public interface ICheckbox
        {
            void Render();
        }

        public class LightButton : IButton
        {
            public void Render()
            {
                Console.WriteLine("☀️ Rendering Light Button");
            }
        }

        public class LightCheckbox : ICheckbox
        {
            public void Render()
            {
                Console.WriteLine("☀️ Rendering Light Checkbox");
            }
        }


        public class DarkButton : IButton
        {
            public void Render()
            {
                Console.WriteLine("🌙 Rendering Dark Button");
            }
        }

        public class DarkCheckbox : ICheckbox
        {
            public void Render()
            {
                Console.WriteLine("🌙 Rendering Dark Checkbox");
            }
        }

        public interface IUIFactory
        {
            IButton CreateButton();
            ICheckbox CreateCheckbox();
        }

        public class LightThemeFactory : IUIFactory
        {
            public IButton CreateButton() => new LightButton();
            public ICheckbox CreateCheckbox() => new LightCheckbox();
        }

        public class DarkThemeFactory : IUIFactory
        {
            public IButton CreateButton() => new DarkButton();
            public ICheckbox CreateCheckbox() => new DarkCheckbox();
        }

        class Application
        {
            private readonly IButton _button;
            private readonly ICheckbox _checkbox;

            public Application(IUIFactory factory)
            {
                _button = factory.CreateButton();
                _checkbox = factory.CreateCheckbox();
            }

            public void RenderUI()
            {
                _button.Render();
                _checkbox.Render();
            }
        }

        class ApplicationClient
        {
            public ApplicationClient()
            {
                IUIFactory factory = new DarkThemeFactory();
                // or new LightThemeFactory()

                var app = new Application(factory);
                app.RenderUI();

            }
        }
    }
}
