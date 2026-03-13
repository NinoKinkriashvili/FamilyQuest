// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.DTOs;
using FamQuest.Core.Application.Interfaces;

namespace FamQuest.Core.Application.Services
{
    public class WalletService : IWalletService
    {
        private readonly IWalletRepository _walletRepository;

        public WalletService(IWalletRepository walletRepository)
        {
            _walletRepository = walletRepository;
        }

        public async Task<WalletDashboardDto> GetDashboardAsync(Guid userId, string role, Guid familyId)
        {
            var dashboard = new WalletDashboardDto { Role = role };
            var wallet = await _walletRepository.GetByUserIdAsync(userId);

            if (wallet == null) throw new Exception("Wallet not found");

            if (role == "Parent")
            {
                dashboard.ParentData = new ParentWalletDataDto
                {
                    Balance = wallet.Balance,
                    LockedBalance = wallet.LockedBalance,
                    Children = await _walletRepository.GetFamilyChildrenSummariesAsync(familyId)
                };
            }
            else if (role == "Child")
            {
                var history = wallet.Transactions
                    .Where(t => t.Type == "Credit")
                    .OrderByDescending(t => t.CreatedAt)
                    .Select(t => new EarningItemDto
                    {
                        Amount = t.Amount,
                        Source = t.Description ?? "Reward",
                        CreatedAt = t.CreatedAt
                    }).ToList();

                dashboard.ChildData = new ChildWalletDataDto
                {
                    Balance = wallet.Balance,
                    TotalEarned = history.Sum(h => h.Amount),
                    EarningsHistory = history
                };
            }

            return dashboard;
        }
    }
}
