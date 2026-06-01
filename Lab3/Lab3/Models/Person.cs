using System;

namespace FootballScheduler.Models
{
    // Абстрактний клас: ми не можемо створити просто "Людину", 
    // але можемо наслідувати від неї Гравців та Арбітрів.
    public abstract class Person
    {
        public string Name { get; set; }
        public DateTime DateOfBirth { get; set; }

        protected Person(string name, DateTime dateOfBirth)
        {
            Name = name;
            DateOfBirth = dateOfBirth;
        }
    }
}