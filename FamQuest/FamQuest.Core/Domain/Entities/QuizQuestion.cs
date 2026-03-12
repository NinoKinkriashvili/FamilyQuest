// Copyright (C) FamQuest. All Rights Reserved.

namespace FamQuest.Core.Domain.Entities
{
    public class QuizQuestion
    {
        public Guid Id { get; set; }
        public Guid QuestItemId { get; set; }

        public QuestItem QuestItem { get; set; } = null!;

        public string QuestionText { get; set; } = string.Empty;

        public List<QuizOption> Options { get; set; } = new();
    }
}
