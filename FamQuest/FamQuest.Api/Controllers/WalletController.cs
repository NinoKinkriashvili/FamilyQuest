// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FamQuest.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class WalletController : ControllerBase
    {
        private readonly IWalletRepository _walletRepository;

        public WalletController(IWalletRepository walletRepository)
        {
            _walletRepository = walletRepository;
        }

        private Guid CurrentUserId => Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value!);

        [HttpGet("parent-wallet")]
        [Authorize(Roles = "Parent")]
        public async Task<IActionResult> GetParentWallet()
        {
            var wallet = await _walletRepository.GetByUserIdAsync(CurrentUserId);
            if (wallet == null) return NotFound("Wallet not found.");

            return Ok(new
            {
                wallet.Balance,
                wallet.LockedBalance,
                TotalAvailable = wallet.Balance + wallet.LockedBalance,
                wallet.UpdatedAt
            });
        }

        [HttpGet("child-wallet")]
        [Authorize(Roles = "Child")]
        public async Task<IActionResult> GetChildWallet()
        {
            var wallet = await _walletRepository.GetByUserIdAsync(CurrentUserId);
            if (wallet == null) return NotFound("Wallet not found.");

            var creditTransactions = wallet.Transactions
                .Where(t => string.Equals(t.Type, "Credit", StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(t => t.CreatedAt)
                .ToList();

            return Ok(new
            {
                wallet.Balance,
                TotalEarned = creditTransactions.Sum(t => t.Amount),
                EarningsHistory = creditTransactions.Select(t => new
                {
                    t.Amount,
                    t.Description,
                    t.CreatedAt
                })
            });
        }
    }
}
