// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Domain.Enums;

namespace FamQuest.Core.Domain.Entities
{
    public class QuestItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal RewardAmount { get; set; }

        public QuestType Type { get; set; }
        public QuestStatus Status { get; set; } = QuestStatus.Pending;

        public Guid FamilyId { get; set; }
        public bool IsDeleted { get; set; } = false; // Soft Delete

        public Guid ParentId { get; set; }
        public Guid ChildId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? Deadline { get; set; }
        public DateTime? ResolvedAt { get; set; }

        public List<QuizQuestion> QuizQuestions { get; set; } = new();
    }
}
