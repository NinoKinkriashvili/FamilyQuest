// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.DTOs;

namespace FamQuest.Core.Application.Interfaces
{
    public interface IWalletService
    {
        Task<WalletDashboardDto> GetDashboardAsync(Guid userId, string role, Guid familyId);
    }
}
