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

        public QuestService(IQuestRepository questRepository, IUserRepository userRepository)
        {
            _questRepository = questRepository;
            _userRepository = userRepository;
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
            var quest = request.Adapt<QuestItem>();
            quest.Id = Guid.NewGuid();
            quest.ParentId = parentId;
            quest.Status = QuestStatus.Pending;

            quest.CreatedAt = DateTime.UtcNow;

            await _questRepository.AddAsync(quest);
            await _questRepository.SaveChangesAsync();

            return quest.Id;
        }

        public async Task<bool> SubmitQuestForReviewAsync(Guid questId, Guid childId)
        {
            var quest = await _questRepository.GetByIdAsync(questId);
            if (quest == null || quest.ChildId != childId) return false;

            quest.Status = QuestStatus.Submitted;

            await _questRepository.UpdateAsync(quest);
            await _questRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ApproveQuestAsync(Guid questId, Guid parentId)
        {
            var quest = await _questRepository.GetByIdAsync(questId);

            if (quest == null || quest.ParentId != parentId || quest.Status != QuestStatus.Submitted)
                return false;

            quest.Status = QuestStatus.Completed;
            quest.ResolvedAt = DateTime.UtcNow;

            var stats = await _userRepository.GetUserStatsAsync(quest.ChildId);
            if (stats != null)
            {
                stats.TotalEarned += quest.RewardAmount;
                await _userRepository.UpdateUserStatsAsync(stats);
            }

            await _questRepository.UpdateAsync(quest);
            await _questRepository.SaveChangesAsync();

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
    }
}
