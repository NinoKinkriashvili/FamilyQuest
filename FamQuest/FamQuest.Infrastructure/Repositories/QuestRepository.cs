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
                // .AsNoTracking() წავშალეთ, რომ Update-ზე "თვალი ეჭიროს" EF-ს
                .Include(q => q.QuizQuestions)
                .ThenInclude(o => o.Options)
                // ვამატებთ ფილტრს, რომ წაშლილი ქვესტი არ ამოაგდოს
                .FirstOrDefaultAsync(q => q.Id == id && !q.IsDeleted);
        }

        public async Task<IEnumerable<QuestItem>> GetAllAsync()
        {
            return await _context.Quests
                .AsNoTracking()
                .Where(q => !q.IsDeleted) // მხოლოდ აქტიურებს ვაბრუნებთ
                .ToListAsync();
        }

        public async Task AddAsync(QuestItem quest)
        {
            await _context.Quests.AddAsync(quest);
        }

        public async Task UpdateAsync(QuestItem quest)
        {
            _context.Quests.Update(quest);
            await Task.CompletedTask;
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
