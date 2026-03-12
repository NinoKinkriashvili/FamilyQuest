// Copyright (C) FamQuest. All Rights Reserved.

namespace FamQuest.Core.Domain.Entities
{
    public class UserStats
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; } // Child ID

        public int Level { get; set; } = 1;
        public int ExperiencePoints { get; set; } = 0;

        public decimal TotalEarned { get; set; }
        public decimal TotalLost { get; set; }

        public int CompletedQuestsCount { get; set; }
        public int FailedQuestsCount { get; set; }
    }
}
