// Copyright (C) FamQuest. All Rights Reserved.

namespace FamQuest.Core.Application.DTOs
{
    public class SubmitQuizRequestDto
    {
        public Guid ChildId { get; set; } // ვინ აბარებს
        public List<SubmittedAnswerDto> Answers { get; set; } = new();
    }
}
