// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Domain.Enums;

namespace FamQuest.Core.Domain.Entities
{
    public class Transaction
    {
        public Guid Id { get; set; }
        public Guid WalletId { get; set; }
        public Guid? QuestId { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; }
        public TransactionStatus Status { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
