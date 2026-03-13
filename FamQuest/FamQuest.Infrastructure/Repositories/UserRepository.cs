// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.Interfaces;
using FamQuest.Core.Domain.Entities;
using FamQuest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FamQuest.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context) => _context = context;

        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<UserStats?> GetUserStatsAsync(Guid userId)
        {
            return await _context.UserStats.FirstOrDefaultAsync(s => s.UserId == userId);
        }

        public async Task UpdateUserStatsAsync(UserStats stats)
        {
            _context.UserStats.Update(stats);
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}
