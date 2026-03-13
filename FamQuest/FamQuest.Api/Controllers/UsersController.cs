// Copyright (C) FamQuest. All Rights Reserved.

using System.Security.Claims;
using FamQuest.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FamQuest.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        [HttpGet("me")]
        public IActionResult GetCurrentUser()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = User.FindFirst(ClaimTypes.Name)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var familyId = User.Claims.FirstOrDefault(c => c.Type == "FamilyId")?.Value;

            return Ok(new
            {
                Id = userId,
                Username = userName,
                Role = role,
                FamilyId = familyId
            });
        }

        [HttpGet("family-members")]
        public async Task<IActionResult> GetFamilyMembers([FromServices] AppDbContext dbContext)
        {
            var familyIdClaim = User.Claims.FirstOrDefault(c => c.Type == "FamilyId")?.Value;
            if (!Guid.TryParse(familyIdClaim, out var familyId)) return BadRequest();

            var members = await dbContext.Users
                .Where(u => u.FamilyId == familyId)
                .Select(u => new { u.Id, u.Username, u.Role })
                .ToListAsync();

            return Ok(members);
        }


    }
}
