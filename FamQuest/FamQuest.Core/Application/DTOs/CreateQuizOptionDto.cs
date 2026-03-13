// Copyright (C) FamQuest. All Rights Reserved.

namespace FamQuest.Core.Application.DTOs
{
    public class CreateQuizOptionDto
    {
        public string OptionText { get; set; } = null!;
        public bool IsCorrect { get; set; }
    }
}
