// Copyright (C) FamQuest. All Rights Reserved.

namespace FamQuest.Core.Application.DTOs
{
    public class SubmitQuizRequestDto
    {
        public List<SubmittedAnswerDto> Answers { get; set; } = new();
    }
}
