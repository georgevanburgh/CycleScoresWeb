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
                new CycleEvent
                {
                    Id = 0,
                    Name = "South London Grand Prix",
                    StartDate = new DateOnly(2026, 5, 30),
                    EndDate = new DateOnly(2026, 5, 31),
                    Location = "Herne Hill Velodrome, London",
                    EventRaces = new List<Race>
                    {
                        // Omnium (start lists only)
                        new Race { Id = 0, Group = "Women Elite", Name = "Omnium", Phase = "Scratch", RaceDate = new DateOnly(2026, 5, 30), SortOrder = 1,
                            StartCommuniqueID = new Guid("c573941c-72ec-4fb3-9903-03d13116a333") },
                        new Race { Id = 0, Group = "Women Elite", Name = "Omnium", Phase = "Tempo", RaceDate = new DateOnly(2026, 5, 30), SortOrder = 2,
                            StartCommuniqueID = new Guid("095f2239-a8e2-4312-9f32-10c6451836ea") },
                        new Race { Id = 0, Group = "Women Elite", Name = "Omnium", Phase = "Elimination", RaceDate = new DateOnly(2026, 5, 30), SortOrder = 3,
                            StartCommuniqueID = new Guid("63a262b2-5b31-4073-87f7-e1d22b8eb24f") },
                        new Race { Id = 0, Group = "Women Elite", Name = "Omnium", Phase = "Points Race", RaceDate = new DateOnly(2026, 5, 30), SortOrder = 4,
                            StartCommuniqueID = new Guid("85656d18-1744-451a-824d-b335916ae9ea") },
                        // Sprint (start lists + results)
                        new Race { Id = 0, Group = "Women Elite", Name = "Sprint", Phase = "Qualifying", RaceDate = new DateOnly(2026, 5, 31), SortOrder = 1,
                            StartCommuniqueID = new Guid("8b386574-8bd0-48fb-96bb-1c0646c68a1b"),
                            ResultCommuniqueID = new Guid("9abaa819-5b3f-4504-86b1-566586a06765") },
                        new Race { Id = 0, Group = "Women Elite", Name = "Sprint", Phase = "Quarter Finals", RaceDate = new DateOnly(2026, 5, 31), SortOrder = 2,
                            StartCommuniqueID = new Guid("5aa54bc7-ff4f-40b8-a578-eb4ae8bdc07d"),
                            ResultCommuniqueID = new Guid("769aafbc-5184-491b-897e-de66b009d108") },
                        new Race { Id = 0, Group = "Women Elite", Name = "Sprint", Phase = "Semi Finals", RaceDate = new DateOnly(2026, 5, 31), SortOrder = 3,
                            StartCommuniqueID = new Guid("dec52458-208f-4007-9ba8-b694362e29a5"),
                            ResultCommuniqueID = new Guid("65f869c2-81b6-4dd1-997d-be45dbc3dcca") },
                        new Race { Id = 0, Group = "Women Elite", Name = "Sprint", Phase = "Finals", RaceDate = new DateOnly(2026, 5, 31), SortOrder = 4,
                            StartCommuniqueID = new Guid("932a6e6a-5ca7-4a73-ab64-2c4f2fe9576d"),
                            ResultCommuniqueID = new Guid("c0f8d69c-a806-4b5d-9b4d-21a47b580ca0") },
                    },
                    EventCommuniques = new List<CommuniqueSet>
                    {
                        new CommuniqueSet { Id = 0, CommuniqueTitle = "Race Notice - Severe Weather Protocol", CommuniqueID = new Guid("98ad97a4-b8d6-40d1-876f-003b5549dfcd") },
                        new CommuniqueSet { Id = 0, CommuniqueTitle = "Omnium Points Race - Start List", CommuniqueID = new Guid("85656d18-1744-451a-824d-b335916ae9ea") },
                        new CommuniqueSet { Id = 0, CommuniqueTitle = "Sprint Finals - Result", CommuniqueID = new Guid("c0f8d69c-a806-4b5d-9b4d-21a47b580ca0") },
                    },
                },
            };

            context.Events.AddRange(events);
            context.SaveChanges();
        }
    }
}
