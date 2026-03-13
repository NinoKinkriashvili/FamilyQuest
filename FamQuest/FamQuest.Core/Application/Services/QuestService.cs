// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.DTOs;
using FamQuest.Core.Application.Interfaces;
using FamQuest.Core.Domain.Entities;
using FamQuest.Core.Domain.Enums;
using Mapster;

namespace FamQuest.Core.Application.Services
{
public class QuestService : IQuestService
    {
        private readonly IQuestRepository _questRepository;
        private readonly IUserRepository _userRepository;
        private readonly IWalletRepository _walletRepository;

        public QuestService(IQuestRepository questRepository, IUserRepository userRepository, IWalletRepository walletRepository)
        {
            _questRepository = questRepository;
            _userRepository = userRepository;
            _walletRepository = walletRepository;
        }

        public async Task<IEnumerable<QuestResponseDto>> GetAllQuestsAsync()
        {
            var quests = await _questRepository.GetAllAsync();
            return quests.Adapt<IEnumerable<QuestResponseDto>>();
        }

        public async Task<QuestResponseDto?> GetQuestByIdAsync(Guid id)
        {
            var quest = await _questRepository.GetByIdAsync(id);
            return quest?.Adapt<QuestResponseDto>();
        }


        public async Task<Guid> CreateQuestAsync(CreateQuestRequestDto request, Guid parentId)
        {
            var wallet = await _walletRepository.GetByUserIdAsync(parentId);
            if (wallet == null) throw new Exception("Wallet not found!");

            var parent = await _userRepository.GetByIdAsync(parentId);
            if (parent == null) throw new Exception("Parent not found!");

            if (wallet.Balance < request.RewardAmount) throw new Exception("Insufficient funds!");

            var quest = request.Adapt<QuestItem>();
            quest.Id = Guid.NewGuid();
            quest.ParentId = parentId;
            quest.FamilyId = parent.FamilyId;
            quest.Status = QuestStatus.Pending;
            quest.RewardAmount = request.RewardAmount;
            quest.CreatedAt = DateTime.UtcNow;

            wallet.Balance -= quest.RewardAmount;
            wallet.LockedBalance += quest.RewardAmount;

            await CreateTransactionAsync(wallet.Id, quest.Id, quest.RewardAmount, "Debit", $"Hold for quest: {quest.Title}");

            await _walletRepository.UpdateAsync(wallet);
            await _questRepository.AddAsync(quest);
            await _walletRepository.SaveChangesAsync();

            return quest.Id;
        }

        public async Task<bool> SubmitQuestForReviewAsync(Guid questId, Guid childId)
        {
            var quest = await _questRepository.GetByIdAsync(questId);
            if (quest == null || quest.ChildId != childId) return false;

            if (quest.Type == QuestType.AutoApproved)
            {
                quest.Status = QuestStatus.Completed;
                quest.ResolvedAt = DateTime.UtcNow;

                var parentWallet = await _walletRepository.GetByUserIdAsync(quest.ParentId);
                var childWallet = await _walletRepository.GetByUserIdAsync(childId);

                if (parentWallet != null && childWallet != null)
                {
                    parentWallet.LockedBalance -= quest.RewardAmount;
                    childWallet.Balance += quest.RewardAmount;

                    await CreateTransactionAsync(childWallet.Id, quest.Id, quest.RewardAmount, "Credit", $"Auto-reward: {quest.Title}");

                    var stats = await _userRepository.GetUserStatsAsync(childId);
                    if (stats != null)
                    {
                        stats.TotalEarned += quest.RewardAmount;
                        await _userRepository.UpdateUserStatsAsync(stats);
                    }

                    await _walletRepository.UpdateAsync(parentWallet);
                    await _walletRepository.UpdateAsync(childWallet);
                }
            }
            else
            {
                quest.Status = QuestStatus.Submitted;
            }

            await _questRepository.UpdateAsync(quest);
            await _questRepository.SaveChangesAsync();
            await _walletRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ApproveQuestAsync(Guid questId, Guid parentId)
        {
            var quest = await _questRepository.GetByIdAsync(questId);
            if (quest == null || quest.ParentId != parentId || quest.Status != QuestStatus.Submitted)
                return false;

            var parentWallet = await _walletRepository.GetByUserIdAsync(parentId);
            var childWallet = await _walletRepository.GetByUserIdAsync(quest.ChildId);

            if (parentWallet == null || childWallet == null) return false;

            parentWallet.LockedBalance -= quest.RewardAmount;
            childWallet.Balance += quest.RewardAmount;

            await CreateTransactionAsync(childWallet.Id, quest.Id, quest.RewardAmount, "Credit", $"Reward for: {quest.Title}");

            var stats = await _userRepository.GetUserStatsAsync(quest.ChildId);
            if (stats != null)
            {
                stats.TotalEarned += quest.RewardAmount;
                await _userRepository.UpdateUserStatsAsync(stats);
            }

            await _walletRepository.UpdateAsync(parentWallet);
            await _walletRepository.UpdateAsync(childWallet);

            quest.Status = QuestStatus.Completed;
            quest.ResolvedAt = DateTime.UtcNow;

            await _questRepository.UpdateAsync(quest);
            await _walletRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RejectQuestAsync(Guid questId, Guid parentId)
        {
            var quest = await _questRepository.GetByIdAsync(questId);
            if (quest == null || quest.ParentId != parentId || quest.Status != QuestStatus.Submitted)
                return false;

            var wallet = await _walletRepository.GetByUserIdAsync(parentId);
            if (wallet != null)
            {
                wallet.LockedBalance -= quest.RewardAmount;
                wallet.Balance += quest.RewardAmount;

                await CreateTransactionAsync(wallet.Id, quest.Id, quest.RewardAmount, "Credit", $"Refund for: {quest.Title}");

                await _walletRepository.UpdateAsync(wallet);
            }

            quest.Status = QuestStatus.Pending;
            await _questRepository.UpdateAsync(quest);
            await _walletRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteQuestAsync(Guid id)
        {
            var quest = await _questRepository.GetByIdAsync(id);
            if (quest == null) return false;

            quest.IsDeleted = true;

            await _questRepository.UpdateAsync(quest);
            return await _questRepository.SaveChangesAsync();
        }

        public async Task<bool> CompleteQuizQuestAsync(Guid questId, Guid childId, int score)
        {
            var quest = await _questRepository.GetByIdAsync(questId);

            if (quest == null || quest.ChildId != childId || quest.Type != QuestType.Quiz)
                return false;
            quest.Status = QuestStatus.Submitted;

            quest.Description += $"\n[Quiz Result: {score}%]";

            await _questRepository.UpdateAsync(quest);
            await _questRepository.SaveChangesAsync();

            return true;
        }

        private async Task CreateTransactionAsync(Guid walletId, Guid questId, decimal amount, string type, string description)
        {
            await _walletRepository.AddTransactionAsync(new Transaction
            {
                Id = Guid.NewGuid(),
                WalletId = walletId,
                QuestId = questId,
                Amount = amount,
                Type = type,
                Status = TransactionStatus.Completed,
                Description = description,
                CreatedAt = DateTime.UtcNow
            });
        }
    }
}
