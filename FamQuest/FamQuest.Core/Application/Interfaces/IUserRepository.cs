// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Domain.Entities;

namespace FamQuest.Core.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<UserStats?> GetUserStatsAsync(Guid userId);
        Task UpdateUserStatsAsync(UserStats stats);
        Task SaveChangesAsync();
    }
}
