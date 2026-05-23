using System;
using System.Collections.Generic;
using System.Linq;
using CycleScoresWeb.Models;

namespace CycleScoresWeb.Data
{
    public static class SeedData
    {
        public static void Initialize(CycleScoresWebContext context)
        {
            if (context.Events.Any())
            {
                return;
            }

            // Id values only satisfy the `required` modifier; SQL Server generates the real
            // identity values on insert.
            var events = new List<CycleEvent>
            {
                new CycleEvent
                {
                    Id = 0,
                    Name = "Spring Track Series",
                    StartDate = new DateOnly(2026, 6, 1),
                    EndDate = new DateOnly(2026, 6, 3),
                    Location = "Lee Valley VeloPark, London",
                    EventRaces = new List<Race>
                    {
                        new Race { Id = 0, Group = "Elite Men", Name = "Sprint Qualifying", Phase = "Qualifying", RaceDate = new DateOnly(2026, 6, 1), SortOrder = 1 },
                        new Race { Id = 0, Group = "Elite Women", Name = "Keirin", Phase = "First Round", RaceDate = new DateOnly(2026, 6, 2), SortOrder = 2 },
                        new Race { Id = 0, Group = "Elite Men", Name = "Team Pursuit", Phase = "Qualifying", RaceDate = new DateOnly(2026, 6, 2), SortOrder = 3 },
                        new Race { Id = 0, Group = "Elite Women", Name = "Points Race", Phase = "Final", RaceDate = new DateOnly(2026, 6, 3), SortOrder = 4 },
                        new Race { Id = 0, Group = "Elite Men", Name = "Madison", Phase = "Final", RaceDate = new DateOnly(2026, 6, 3), SortOrder = 5 },
                    },
                },
                new CycleEvent
                {
                    Id = 0,
                    Name = "Alpine Road Classic",
                    StartDate = new DateOnly(2026, 7, 11),
                    EndDate = new DateOnly(2026, 7, 12),
                    Location = "Innsbruck, Austria",
                    EventRaces = new List<Race>
                    {
                        new Race { Id = 0, Group = "Elite Men", Name = "Individual Time Trial", Phase = "Stage 1", RaceDate = new DateOnly(2026, 7, 11), SortOrder = 1 },
                        new Race { Id = 0, Group = "Elite Women", Name = "Individual Time Trial", Phase = "Stage 1", RaceDate = new DateOnly(2026, 7, 11), SortOrder = 2 },
                        new Race { Id = 0, Group = "Elite Men", Name = "Mountain Road Race", Phase = "Stage 2", RaceDate = new DateOnly(2026, 7, 12), SortOrder = 3 },
                        new Race { Id = 0, Group = "Elite Women", Name = "Mountain Road Race", Phase = "Stage 2", RaceDate = new DateOnly(2026, 7, 12), SortOrder = 4 },
                    },
                },
                new CycleEvent
                {
                    Id = 0,
                    Name = "City Centre Crit Night",
                    StartDate = new DateOnly(2026, 8, 22),
                    EndDate = new DateOnly(2026, 8, 22),
                    Location = "Manchester City Centre",
                    EventRaces = new List<Race>
                    {
                        new Race { Id = 0, Group = "Junior", Name = "Criterium", Phase = "Final", RaceDate = new DateOnly(2026, 8, 22), SortOrder = 1 },
                        new Race { Id = 0, Group = "Elite Women", Name = "Criterium", Phase = "Final", RaceDate = new DateOnly(2026, 8, 22), SortOrder = 2 },
                        new Race { Id = 0, Group = "Elite Men", Name = "Criterium", Phase = "Final", RaceDate = new DateOnly(2026, 8, 22), SortOrder = 3 },
                    },
                },
            };

            context.Events.AddRange(events);
            context.SaveChanges();
        }
    }
}
