// Copyright (C) FamQuest. All Rights Reserved.

namespace FamQuest.Core.Domain.Entities
{
    public class QuizOption : BaseEntity
    {
        public Guid QuestionId { get; set; }
        public QuizQuestion Question { get; set; } = null!;

        public string OptionText { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
    }
}
