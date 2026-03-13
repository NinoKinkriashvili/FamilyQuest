// Copyright (C) FamQuest. All Rights Reserved.

namespace FamQuest.Core.Application.DTOs
{
    public class ParentWalletDataDto
    {
        public decimal Balance { get; set; }
        public decimal LockedBalance { get; set; }
        public List<ChildSummaryDto> Children { get; set; } = new();
    }
}
