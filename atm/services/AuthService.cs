using System;
using System.Collections.Generic;
using System.Linq;
using atm.models;

namespace atm.services
{
    public class AuthService
    {
        public static User? Login()
        {
            List<User> users = DataServices.LoadUsers();

            string pid = InputAnalyzer.ReadPersonalId("Enter personal ID (11 digits): ");
            if (InputAnalyzer.IsExitCommand(pid))
            {
                Console.WriteLine("Exiting login...");
                return null;
            }

            string pin = InputAnalyzer.ReadPin("Enter PIN (4 digits): ");
            if (InputAnalyzer.IsExitCommand(pin))
            {
                Console.WriteLine("Exiting login...");
                return null;
            }

            User? user = users.FirstOrDefault(u => u.PersonalId == pid && u.Pin == pin);
            if (user == null)
            {
                Console.WriteLine("Invalid personal ID or PIN!");
            }

            return user;
        }

        public static void Register()
        {
            List<User> users = DataServices.LoadUsers();

            string name = InputAnalyzer.ReadString("Enter first name: ");
            if (InputAnalyzer.IsExitCommand(name))
            {
                Console.WriteLine("Exiting registration...");
                return;
            }

            string lastname = InputAnalyzer.ReadString("Enter last name: ");
            if (InputAnalyzer.IsExitCommand(lastname))
            {
                Console.WriteLine("Exiting registration...");
                return;
            }

            string pid;
            while (true)
            {
                pid = InputAnalyzer.ReadPersonalId("Enter personal ID (11 digits): ");
                if (InputAnalyzer.IsExitCommand(pid))
                {
                    Console.WriteLine("Exiting registration...");
                    return;
                }

                if (users.Any(u => u.PersonalId == pid))
                {
                    Console.WriteLine("User with this personal ID already exists!");
                    continue;
                }

                break;
            }

            Random rand = new Random();
            string pin;
            do
            {
                pin = rand.Next(1000, 9999).ToString();
            } while (users.Any(u => u.Pin == pin));

            int newId = users.Count > 0 ? users.Max(u => u.Id) + 1 : 1;
            User newUser = new User(newId, name, lastname, pid, pin , 0m)
            {
                FirstName = name,
                LastName = lastname,
                PersonalId = pid
            };
            users.Add(newUser);
            DataServices.SaveUsers(users);

            Console.WriteLine($"User registered! Your PIN is: {pin}");
        }
    }
}
