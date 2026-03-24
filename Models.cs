using System;
using System.Collections.Generic;

namespace Judge.Models
{
    public class Case
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<Evidence> Evidences { get; set; } = new();
        public List<Participant> Participants { get; set; } = new();
        public List<Verdict> Verdicts { get; set; } = new();
        public bool IsCompleted { get; set; }
    }

    public class Evidence
    {
        public string Text { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
    }

    public class Participant
    {
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    public class Verdict
    {
        public string Text { get; set; } = string.Empty;
        public int ReputationChange { get; set; }
        public int MoneyChange { get; set; }
        public int TrustChange { get; set; }
        public string Consequence { get; set; } = string.Empty;
    }

    public class WorldState
    {
        public int Day { get; private set; } = 1;
        public int Reputation { get; private set; } = 50;
        public int PeoplesTrust { get; private set; } = 50;
        public int Money { get; private set; } = 1000;

        public void Apply(Verdict verdict, string caseTitle)
        {
            Reputation = Math.Clamp(Reputation + verdict.ReputationChange, 0, 100);
            PeoplesTrust = Math.Clamp(PeoplesTrust + verdict.TrustChange, 0, 100);
            Money += verdict.MoneyChange;
            Day++;
        }

        public string GetReputationTitle()
        {
            return Reputation switch
            {
                >= 90 => "Великий судья",
                >= 70 => "Уважаемый судья",
                >= 50 => "Обычный судья",
                >= 30 => "Спорный судья",
                _ => "Опозоренный судья"
            };
        }
    }
}