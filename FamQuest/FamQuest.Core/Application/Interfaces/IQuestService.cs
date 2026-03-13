// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.DTOs;

namespace FamQuest.Core.Application.Interfaces
{
    public interface IQuestService
    {
        Task<IEnumerable<QuestResponseDto>> GetAllQuestsAsync();

        Task<QuestResponseDto?> GetQuestByIdAsync(Guid id);

        Task<Guid> CreateQuestAsync(CreateQuestRequestDto request, Guid parentId);

        Task<bool> SubmitQuestForReviewAsync(Guid questId, Guid childId);

        Task<bool> DeleteQuestAsync(Guid id);
        Task<bool> ApproveQuestAsync(Guid questId, Guid parentId);
        Task<bool> RejectQuestAsync(Guid questId, Guid parentId);
    }
}
