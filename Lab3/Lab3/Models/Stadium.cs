using System;

namespace FootballScheduler.Models
{
    public class Stadium
    {
        public string Name { get; set; }
        public int Capacity { get; set; }
        public string City { get; set; }

        public Stadium(string name, int capacity, string city)
        {
            Name = name;
            Capacity = capacity;
            City = city;
        }

        // Перевірка, чи вільний стадіон на вказану дату
        public bool IsAvailable(DateTime date)
        {
            return true;
        }
    }
}