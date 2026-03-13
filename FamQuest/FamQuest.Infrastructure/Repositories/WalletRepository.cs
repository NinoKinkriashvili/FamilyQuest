// Copyright (C) FamQuest. All Rights Reserved.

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
    }
}
