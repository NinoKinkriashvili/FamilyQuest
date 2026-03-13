// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.Interfaces;
using FamQuest.Core.Domain.Entities;
using FamQuest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FamQuest.Infrastructure.Repositories
{
    public class QuestRepository : IQuestRepository
    {
        private readonly AppDbContext _context;

        public QuestRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<QuestItem?> GetByIdAsync(Guid id)
        {
            return await _context.Quests
                .FirstOrDefaultAsync(q => q.Id == id && !q.IsDeleted);
        }

        public async Task<IEnumerable<QuestItem>> GetAllAsync()
        {
            return await _context.Quests
                .AsNoTracking()
                .Where(q => !q.IsDeleted)
                .ToListAsync();
        }

        public async Task<IEnumerable<QuestItem>> GetAllByParentAsync(Guid parentId)
        {
            return await _context.Quests
                .AsNoTracking()
                .Where(q => q.ParentId == parentId && !q.IsDeleted)
                .ToListAsync();
        }

        public async Task<IEnumerable<QuestItem>> GetAllByChildAsync(Guid childId)
        {
            return await _context.Quests
                .AsNoTracking()
                .Where(q => q.ChildId == childId && !q.IsDeleted)
                .ToListAsync();
        }

        public async Task AddAsync(QuestItem quest)
        {
            await _context.Quests.AddAsync(quest);
        }

        public Task UpdateAsync(QuestItem quest)
        {
            _context.Quests.Update(quest);
            return Task.CompletedTask;
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
