// Copyright (C) FamQuest. All Rights Reserved.

namespace FamQuest.Core.Application.DTOs
{
    public class WalletDashboardDto
    {
        public string Role { get; set; } = string.Empty;
        public ParentWalletDataDto? ParentData { get; set; }
        public ChildWalletDataDto? ChildData { get; set; }
    }
}
