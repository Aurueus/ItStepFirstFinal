using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace atm.models
{
    public class User
    {
        public int Id { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string PersonalId { get; set; }
        public string Pin { get; set; }
        public decimal Balance { get; set; }

        public User() { }

        public User(int id, string firstName, string lastName, string personalId, string pin, decimal balance)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            PersonalId = personalId;
            Pin = pin;
            Balance = balance;
        }
    }
}

