// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.DTOs;

namespace FamQuest.Core.Application.Interfaces
{
    public interface IQuizService
    {
        Task<Guid> CreateQuizAsync(CreateQuizRequestDto request, Guid parentId);
        Task<QuizResponseDto?> GetQuizByIdAsync(Guid quizId);
        Task<bool> UpdateQuizAsync(Guid quizId, UpdateQuizRequestDto request, Guid parentId);

        Task<bool> DeleteQuizAsync(Guid quizId, Guid parentId);
        Task<QuizResultDto> SubmitQuizAsync(Guid quizId, SubmitQuizRequestDto request, Guid childId);
    }
}
