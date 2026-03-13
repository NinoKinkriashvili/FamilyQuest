// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.DTOs;
using FamQuest.Core.Application.Helpers;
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
                var children = await _walletRepository.GetFamilyChildrenSummariesAsync(familyId);

                foreach (var child in children)
                {
                    var levelInfo = LevelCalculator.GetLevelInfo(child.TotalEarned);
                    child.Level = levelInfo.Level;
                    child.NextLevelXp = levelInfo.NextLevelXp;
                }

                dashboard.ParentData = new ParentWalletDataDto
                {
                    Balance = wallet.Balance,
                    LockedBalance = wallet.LockedBalance,
                    Children = children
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

                var totalEarned = history.Sum(h => h.Amount);

                var levelInfo = LevelCalculator.GetLevelInfo(totalEarned);

                dashboard.ChildData = new ChildWalletDataDto
                {
                    Balance = wallet.Balance,
                    TotalEarned = totalEarned,
                    EarningsHistory = history,
                    Level = levelInfo.Level,
                    NextLevelXp = levelInfo.NextLevelXp
                };
            }

            return dashboard;
        }
    }
}
