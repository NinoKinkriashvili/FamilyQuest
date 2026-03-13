// Copyright (C) FamQuest. All Rights Reserved.

namespace FamQuest.Core.Application.DTOs
{
    public class QuizQuestionResponseDto
    {
        public Guid Id { get; set; }
        public string QuestionText { get; set; } = string.Empty;

        // პასუხების სია
        public List<QuizOptionResponseDto> Options { get; set; } = new();
    }
}
