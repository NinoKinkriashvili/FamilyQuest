// Copyright (C) FamQuest. All Rights Reserved.

namespace FamQuest.Core.Application.DTOs
{
    public class ChildSummaryDto
    {
        public Guid ChildId { get; set; }
        public string ChildName { get; set; } = string.Empty;
        public decimal CurrentBalance { get; set; }
        public decimal TotalEarned { get; set; }

        public int Level { get; set; }
        public decimal NextLevelXp { get; set; }

        public List<EarningItemDto> EarningsHistory { get; set; } = new();
    }
}
