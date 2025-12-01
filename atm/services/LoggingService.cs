using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using atm.models;

namespace atm.services
{
    public class LoggingService
    {
        public static void addLog(User user, OperationType operationType, string message)
        {
            try
            {
                List<LogOperation> logs = DataServices.LoadLogs();
                LogOperation logEntry = new LogOperation(operationType,
                    $"User named: {user.FirstName} {user.LastName} with id: {user.Id} - {message}");
                logs.Add(logEntry);
                DataServices.SaveLogs(logs);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Logging failed: {ex.Message}");
            }
        }

        public static void viewLogs()
        {
            try
            {
                List<LogOperation> logs = DataServices.LoadLogs();
                if (logs.Count == 0)
                {
                    Console.WriteLine("No logs available");
                    return;
                }

                foreach (var log in logs)
                {
                    Console.WriteLine($"[{log.Timestamp}] {log.OperationType}: {log.Message}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to load logs: {ex.Message}");
            }
        }
    }
}