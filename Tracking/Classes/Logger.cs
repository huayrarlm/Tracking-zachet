using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Tracking.Classes
{
    public class Logger
    {
        private const string LogFile = "log.txt";

        public static void Log(string message)
        {
            try
            {
                string logLine = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}";
                File.AppendAllText(LogFile, logLine);
            }
            catch { /* Игнорируем ошибки логгера, чтобы приложение не падало */ }
        }
    }
}
