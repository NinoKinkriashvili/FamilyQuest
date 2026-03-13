// Copyright (C) FamQuest. All Rights Reserved.

namespace FamQuest.Core.Application.DTOs
{
    public class EarningItemDto
    {
        public decimal Amount { get; set; }
        public string Source { get; set; } = string.Empty; // მაგ: "Quiz: Math", "Quest: Cleaning"
        public DateTime CreatedAt { get; set; }
    }
}
