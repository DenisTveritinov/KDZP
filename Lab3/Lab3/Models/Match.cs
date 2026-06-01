using System;

namespace FootballScheduler.Models
{
    public class Match
    {
        public DateTime MatchDate { get; set; }
        public string Score { get; private set; } // Рахунок можна змінити тільки через спеціальний метод
        public string Status { get; private set; }

        // Асоціація: Матч знає про команди, стадіон та арбітра
        public Team HomeTeam { get; set; }
        public Team AwayTeam { get; set; }
        public Stadium PlayedAt { get; set; }
        public Referee ReffedBy { get; set; }

        public Match(Team homeTeam, Team awayTeam, Stadium stadium, Referee referee, DateTime date)
        {
            HomeTeam = homeTeam;
            AwayTeam = awayTeam;
            PlayedAt = stadium;
            ReffedBy = referee;
            MatchDate = date;
            Score = "0:0"; // Початковий рахунок
            Status = "Created";
        }

        public void SetStatus(string newStatus)
        {
            Status = newStatus;
        }

        public void SetScore(string newScore)
        {
            Score = newScore;
            Status = "Completed";
        }
    }
}