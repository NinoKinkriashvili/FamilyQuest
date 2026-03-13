// Copyright (C) FamQuest. All Rights Reserved.

namespace FamQuest.Core.Application.DTOs
{
    public class ChildWalletDataDto
    {
        public decimal Balance { get; set; }
        public decimal TotalEarned { get; set; }
        public List<EarningItemDto> EarningsHistory { get; set; } = new();
    }
}
