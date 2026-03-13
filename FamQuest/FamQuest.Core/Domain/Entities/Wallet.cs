// Copyright (C) FamQuest. All Rights Reserved.

using System.Transactions;

namespace FamQuest.Core.Domain.Entities
{
    public class Wallet
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public decimal Balance { get; set; }
        public decimal LockedBalance { get; set; } // Hold
        public DateTime UpdatedAt { get; set; }

        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
