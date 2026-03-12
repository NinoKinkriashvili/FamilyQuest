// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Domain.Entities;

namespace FamQuest.Core.Application.Interfaces
{
    public interface IQuestRepository
    {
        Task<QuestItem?> GetByIdAsync(Guid id);
        Task<IEnumerable<QuestItem>> GetAllAsync();
        Task AddAsync(QuestItem quest);
        Task UpdateAsync(QuestItem quest); // მხოლოდ ეს დავიტოვოთ
        Task<bool> SaveChangesAsync();
    }
}
