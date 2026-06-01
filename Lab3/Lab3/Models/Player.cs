using System;

namespace FootballScheduler.Models
{
    // Клас Player наслідує (розширює) Person
    public class Player : Person
    {
        public string Position { get; set; }
        public int SquadNumber { get; set; }

        public Player(string name, DateTime dateOfBirth, string position, int squadNumber)
            : base(name, dateOfBirth) // Виклик конструктора базового класу
        {
            Position = position;
            SquadNumber = squadNumber;
        }
    }
}