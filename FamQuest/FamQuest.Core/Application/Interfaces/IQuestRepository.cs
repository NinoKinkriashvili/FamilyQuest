// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Domain.Entities;

namespace FamQuest.Core.Application.Interfaces
{
    public interface IQuestRepository
    {
        Task<QuestItem?> GetByIdAsync(Guid id);
        Task<IEnumerable<QuestItem>> GetAllAsync();
        Task<IEnumerable<QuestItem>> GetAllByParentAsync(Guid parentId);
        Task<IEnumerable<QuestItem>> GetAllByChildAsync(Guid childId);

        Task AddAsync(QuestItem quest);
        Task UpdateAsync(QuestItem quest);

        Task<bool> SaveChangesAsync();
    }
}
