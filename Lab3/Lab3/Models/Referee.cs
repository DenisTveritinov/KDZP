using System;

namespace FootballScheduler.Models
{
    // Клас Referee також наслідує Person
    public class Referee : Person
    {
        public string Category { get; set; }

        public Referee(string name, DateTime dateOfBirth, string category)
            : base(name, dateOfBirth)
        {
            Category = category;
        }

        // Проста імітація перевірки зайнятості (в реальному житті тут був би запит до БД)
        public bool IsAvailable(DateTime date)
        {
            return true; // Для спрощення вважаємо, що арбітр завжди вільний
        }
    }
}