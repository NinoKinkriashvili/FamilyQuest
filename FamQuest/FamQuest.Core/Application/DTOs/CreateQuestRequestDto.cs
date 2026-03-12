// Copyright (C) FamQuest. All Rights Reserved.

namespace FamQuest.Core.Application.DTOs
{
    public class CreateQuestRequestDto
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public decimal RewardAmount { get; set; }
        public int Type { get; set; } // აქ შეიძლება Enum-ის ინტი გამოვიყენოთ
        public Guid ParentId { get; set; }
        public Guid ChildId { get; set; }
        public DateTime? Deadline { get; set; }
    }
}
