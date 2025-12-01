using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using atm.models;

namespace atm.services
{
    public class DataServices
    {
        private static readonly string UsersFile = Path.Combine("data", "users.json");
        private static readonly string LogsFile = Path.Combine("data", "logs.json");

        public static List<User> LoadUsers()
        {
            if (!File.Exists(UsersFile)) return new List<User>();
            string json = File.ReadAllText(UsersFile);
            try
            {
                return string.IsNullOrEmpty(json)
                    ? new List<User>()
                    : JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Failed to deserialize users: {ex.Message}");
                return new List<User>();
            }
        }

        public static void SaveUsers(List<User> users)
        {
            string json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(UsersFile, json);
        }

        public static void UpdateUser(User updatedUser)
        {
            List<User> users = LoadUsers();
            int index = users.FindIndex(u => u.Id == updatedUser.Id);
            if (index != -1)
            {
                users[index] = updatedUser;
                SaveUsers(users);
            }
        }

        public static List<LogOperation> LoadLogs()
        {
            if (!File.Exists(LogsFile)) return new List<LogOperation>();
            string json = File.ReadAllText(LogsFile);
            try
            {
                return string.IsNullOrEmpty(json)
                    ? new List<LogOperation>()
                    : JsonSerializer.Deserialize<List<LogOperation>>(json) ?? new List<LogOperation>();
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Failed to deserialize logs: {ex.Message}");
                return new List<LogOperation>();
            }
        }

        public static void SaveLogs(List<LogOperation> logs)
        {
            string json = JsonSerializer.Serialize(logs, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(LogsFile, json);
        }
    }
}