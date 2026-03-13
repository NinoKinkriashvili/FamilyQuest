// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.DTOs;
using FamQuest.Core.Application.Interfaces;
using FamQuest.Core.Domain.Entities;
using FamQuest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FamQuest.Infrastructure.Repositories
{
    public class WalletRepository : IWalletRepository
    {
        private readonly AppDbContext _context;

        public WalletRepository(AppDbContext context) => _context = context;

        public async Task<Wallet?> GetByUserIdAsync(Guid userId)
            => await _context.Wallets
                .Include(w => w.Transactions)
                .FirstOrDefaultAsync(w => w.UserId == userId);

        public async Task UpdateAsync(Wallet wallet) => _context.Wallets.Update(wallet);

        public async Task AddTransactionAsync(Transaction transaction) => await _context.Transactions.AddAsync(transaction);

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
        public async Task<List<ChildSummaryDto>> GetFamilyChildrenSummariesAsync(Guid familyId)
        {
            return await _context.Users
                .Where(u => u.FamilyId == familyId && u.Role == "Child")
                .Select(u => new ChildSummaryDto
                {
                    ChildId = u.Id,
                    ChildName = u.Username,
                    CurrentBalance = _context.Wallets
                        .Where(w => w.UserId == u.Id)
                        .Select(w => w.Balance)
                        .FirstOrDefault(),
                    TotalEarned = _context.Transactions
                        .Where(t => _context.Wallets.Any(w => w.UserId == u.Id && w.Id == t.WalletId) && t.Type == "Credit")
                        .Sum(t => (decimal?)t.Amount) ?? 0,

                    EarningsHistory = _context.Transactions
                        .Where(t => _context.Wallets.Any(w => w.UserId == u.Id && w.Id == t.WalletId) && t.Type == "Credit")
                        .OrderByDescending(t => t.CreatedAt)
                        .Select(t => new EarningItemDto
                        {
                            Amount = t.Amount,
                            Source = t.Description,
                            CreatedAt = t.CreatedAt
                        }).ToList()
                })
                .ToListAsync();
        }
    }
}
