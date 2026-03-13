// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Domain.Entities;

namespace FamQuest.Core.Application.Interfaces
{
    public interface IQuizRepository
    {
        Task AddAsync(Quiz quiz);
        Task<Quiz?> GetByIdAsync(Guid quizId);
        Task<IEnumerable<Quiz>> GetAllAsync();
        Task<Quiz?> GetQuizWithQuestionsAsync(Guid quizId);
        Task UpdateAsync(Quiz quiz);
        Task<bool> SaveChangesAsync();
    }
}
