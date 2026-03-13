// Copyright (C) FamQuest. All Rights Reserved.

namespace FamQuest.Core.Application.DTOs
{
    public class CreateQuizQuestionDto
    {
        public string QuestionText { get; set; } = null!;
        public List<CreateQuizOptionDto> Options { get; set; } = new();

    }
}
