// Copyright (C) FamQuest. All Rights Reserved.

namespace FamQuest.Core.Domain.Entities
{
    public class QuizQuestion : BaseEntity
    {
        public Guid QuizId { get; set; }
        public Quiz Quiz { get; set; } = null!;

        public string QuestionText { get; set; } = string.Empty;
        public List<QuizOption> Options { get; set; } = new();
    }
}
