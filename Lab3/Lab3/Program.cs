using System;
using System.Text;
using FootballScheduler.Models;
using FootballScheduler.Managers;

namespace FootballScheduler
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("--- Система планування футбольних матчів ---");

            // 1. Створюємо стадіон
            Stadium olympic = new Stadium("НСК Олімпійський", 70050, "Київ");

            // 2. Створюємо команди
            Team dynamo = new Team("Динамо", "Київ");
            Team shakhtar = new Team("Шахтар", "Донецьк");

            // 3. Створюємо арбітра
            Referee monzul = new Referee("Катерина Монзуль", new DateTime(1981, 7, 5), "FIFA");

            // 4. Створюємо менеджера розкладу
            ScheduleManager manager = new ScheduleManager();

            try
            {
                // Намагаємося згенерувати матч
                DateTime matchDate = new DateTime(2026, 6, 15, 19, 0, 0);
                Match upcomingMatch = manager.GenerateMatch(dynamo, shakhtar, olympic, monzul, matchDate);

                // Виводимо результат
                Console.WriteLine("\nМатч успішно заплановано!");
                Console.WriteLine($"Гра: {upcomingMatch.HomeTeam.Name} - {upcomingMatch.AwayTeam.Name}");
                Console.WriteLine($"Дата: {upcomingMatch.MatchDate}");
                Console.WriteLine($"Стадіон: {upcomingMatch.PlayedAt.Name}");
                Console.WriteLine($"Арбітр: {upcomingMatch.ReffedBy.Name}");
                Console.WriteLine($"Статус: {upcomingMatch.Status}");
            }
            catch (Exception ex)
            {
                // Якщо якась із перевірок зайнятості не пройде, програма виведе помилку
                Console.WriteLine($"Помилка планування: {ex.Message}");
            }

            Console.ReadLine();
        }
    }
}