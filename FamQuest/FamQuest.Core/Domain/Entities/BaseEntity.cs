// Copyright (C) FamQuest. All Rights Reserved.

namespace FamQuest.Core.Domain.Entities
{
    public abstract class BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        public DateTime? UpdatedAt { get; set; }
    }
}
