// Copyright (C) FamQuest. All Rights Reserved.

namespace FamQuest.Core.Application.DTOs
{
    public class WalletResponseDto
    {
        public Guid Id { get; set; }
        public decimal Balance { get; set; }
        public decimal LockedBalance { get; set; }
        public decimal TotalAmount => Balance + LockedBalance;
    }
}
