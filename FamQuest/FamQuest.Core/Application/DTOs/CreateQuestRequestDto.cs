// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Domain.Enums;

namespace FamQuest.Core.Application.DTOs
{
    public class CreateQuestRequestDto
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public decimal RewardAmount { get; set; }
        public QuestType Type { get; set; }
        public Guid ChildId { get; set; }
        public DateTime? Deadline { get; set; }
    }
}
