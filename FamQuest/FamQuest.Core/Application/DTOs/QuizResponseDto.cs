// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Domain.Enums;

namespace FamQuest.Core.Application.DTOs
{
    public class QuizResponseDto
    {
        public Guid Id { get; set; }
        public Guid ChildId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal RewardAmount { get; set; }
        public QuestStatus Status { get; set; }

        public List<QuizQuestionResponseDto> Questions { get; set; } = new();
    }
}
