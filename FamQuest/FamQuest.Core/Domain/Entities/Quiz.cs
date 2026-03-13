// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Domain.Enums;

namespace FamQuest.Core.Domain.Entities
{
    public class Quiz : BaseEntity
    {
        public Guid ChildId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }

        public decimal RewardAmount { get; set; }

        public Guid FamilyId { get; set; }
        public Guid ParentId { get; set; }

        public List<QuizQuestion> Questions { get; set; } = new();

        public int CorrectAnswers { get; set; }

        public int TotalQuestions { get; set; }

        public double ScorePercentage { get; set; }

        public QuestStatus Status { get; set; } = QuestStatus.Pending;

    }
}
