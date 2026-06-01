using System;
using System.Collections.Generic;
using FootballScheduler.Models;

namespace FootballScheduler.Managers
{
    public class ScheduleManager
    {
        // Композиція: Менеджер керує списком усіх матчів
        public List<Match> Matches { get; private set; }

        public ScheduleManager()
        {
            Matches = new List<Match>();
        }

        // Головний метод створення матчу (відповідає Sequence Diagram з ЛР-2)
        public Match GenerateMatch(Team team1, Team team2, Stadium stadium, Referee referee, DateTime date)
        {
            // 1. Перевірка доступності ресурсів
            if (!stadium.IsAvailable(date))
            {
                throw new Exception($"Стадіон {stadium.Name} зайнятий на цю дату!");
            }

            if (!referee.IsAvailable(date))
            {
                throw new Exception($"Арбітр {referee.Name} має інший матч!");
            }

            if (!team1.IsAvailable(date) || !team2.IsAvailable(date))
            {
                throw new Exception("Одна з команд має конфлікт у розкладі!");
            }

            // 2. Якщо всі перевірки пройдені, створюємо матч
            Match newMatch = new Match(team1, team2, stadium, referee, date);

            // 3. Змінюємо статус та зберігаємо
            newMatch.SetStatus("Scheduled");
            Matches.Add(newMatch);

            return newMatch;
        }
    }
}