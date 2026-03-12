// Copyright (C) FamQuest. All Rights Reserved.

namespace FamQuest.Core.Application.DTOs;

public class UpdateQuestRequestDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal RewardAmount { get; set; }

    // აქ ვამატებთ იმ ველებს, რომელთა განახლებაც გვინდა
    public DateTime? Deadline { get; set; }
}
