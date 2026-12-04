using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace CET2007_Assignment
{
    public class BookingLogger
    {
        private static BookingLogger instance;
        private static string logFile = "logs.txt";
        private BookingLogger() { }

        public static BookingLogger GetInstance()
        {
            if (instance == null)
                instance = new BookingLogger();
            return instance;
        }
        public void Log(string message)
        {
            string entry = "[LOG - " + DateTime.Now.ToString("hh:mm:ss") + "] " + message;
            Console.WriteLine(entry);
            File.AppendAllText(logFile, entry + "\n");
        }
    }
}
