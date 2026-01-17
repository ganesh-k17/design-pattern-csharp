using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns._000Creational
{
    public class Singleton
    {
        public sealed class Logger
        {
            private static readonly Lazy<Logger> _instance =
                new Lazy<Logger>(() => new Logger());

            private Logger()
            {
            }

            public static Logger Instance => _instance.Value;

            public void Log(string message)
            {
                Console.WriteLine(message);
            }
        }

        public static class LoggerClient
        {
            public static void LogMessage(string message)
            {
                Logger.Instance.Log(message);
            }
        }

    }
}
