// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.DTOs;
using FamQuest.Core.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FamQuest.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class WalletController : ControllerBase
    {
        private readonly IWalletService _walletService;

        public WalletController(IWalletService walletService)
        {
            _walletService = walletService;
        }

        [HttpGet("dashboard")]
        public async Task<ActionResult<WalletDashboardDto>> GetDashboard()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return Unauthorized();

            Guid userId = Guid.Parse(userIdClaim);

            var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "";

            var familyIdClaim = User.FindFirst("FamilyId")?.Value;
            Guid.TryParse(familyIdClaim, out var familyId);

            var result = await _walletService.GetDashboardAsync(userId, role, familyId);

            return Ok(result);
        }
    }
}
