// Copyright (C) FamQuest. All Rights Reserved.

namespace FamQuest.Core.Application.DTOs
{
    public class QuestResponseDto
    {
        public Guid Id { get; set; }
        public Guid ChildId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public decimal RewardAmount { get; set; }
        public string Type { get; set; } = null!;
        public string Status { get; set; } = null!;
        public DateTime? Deadline { get; set; }
        public bool IsActive => Status == "Pending" || Status == "Submitted";
    }
}
