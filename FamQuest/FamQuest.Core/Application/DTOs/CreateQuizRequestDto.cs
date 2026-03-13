// Copyright (C) FamQuest. All Rights Reserved.

namespace FamQuest.Core.Application.DTOs
{
    public class CreateQuizRequestDto
    {
        public Guid ChildId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public decimal RewardAmount { get; set; }

        public List<CreateQuizQuestionDto> Questions { get; set; } = new();
    }
}
