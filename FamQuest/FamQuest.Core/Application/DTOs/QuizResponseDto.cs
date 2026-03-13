// Copyright (C) FamQuest. All Rights Reserved.

namespace FamQuest.Core.Application.DTOs
{
    public class QuizResponseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal RewardAmount { get; set; }

        // კითხვების სია
        public List<QuizQuestionResponseDto> Questions { get; set; } = new();
    }
}
