using System;
using System.Collections.Generic;

namespace FootballScheduler.Models
{
    public class Team
    {
        public string Name { get; set; }
        public string City { get; set; }

        // Агрегація: Команда містить список гравців
        private List<Player> _players;

        public Team(string name, string city)
        {
            Name = name;
            City = city;
            _players = new List<Player>();
        }

        // Методи для управління складом
        public void AddPlayer(Player p)
        {
            _players.Add(p);
        }

        public void RemovePlayer(Player p)
        {
            _players.Remove(p);
        }

        // Допоміжний метод для перевірки зайнятості команди
        public bool IsAvailable(DateTime date)
        {
            return true;
        }
    }
}