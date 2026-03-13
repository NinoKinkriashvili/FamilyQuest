// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.DTOs;
using FamQuest.Core.Domain.Entities;

namespace FamQuest.Core.Application.Interfaces
{
    public interface IWalletRepository
    {
        Task<Wallet?> GetByUserIdAsync(Guid userId);
        Task UpdateAsync(Wallet wallet);
        Task AddTransactionAsync(Transaction transaction);
        Task SaveChangesAsync();
        Task<List<ChildSummaryDto>> GetFamilyChildrenSummariesAsync(Guid familyId);
    }
}
