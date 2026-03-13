// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.DTOs;
using FamQuest.Core.Application.Interfaces;
using FamQuest.Core.Domain.Entities;
using FamQuest.Core.Domain.Enums;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FamQuest.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class QuestsController : ControllerBase
    {
        private readonly IQuestRepository _repository;

        public QuestsController(IQuestRepository repository) => _repository = repository;

        #region Helpers (Private)

        private Guid UserId => Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value!);
        private Guid FamilyId => Guid.Parse(User.Claims.FirstOrDefault(c => c.Type == "FamilyId")?.Value!);
        private string UserRole => User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value!;

        private async Task<QuestItem?> GetOwnedQuest(Guid id)
        {
            var quest = await _repository.GetByIdAsync(id);
            if (quest == null || quest.IsDeleted || quest.ParentId != UserId) return null;
            return quest;
        }

        #endregion

        #region COMMON ACTIONS

        [HttpGet]
        public async Task<ActionResult<IEnumerable<QuestResponseDto>>> GetAll([FromQuery] bool? activeOnly = null)
        {
            var allQuests = await _repository.GetAllAsync();

            var query = allQuests.Where(q => q.FamilyId == FamilyId && !q.IsDeleted);

            if (UserRole == "Child")
                query = query.Where(q => q.ChildId == UserId);

            var response = query.Adapt<IEnumerable<QuestResponseDto>>();

            if (activeOnly.HasValue)
                response = response.Where(q => q.IsActive == activeOnly.Value);

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<QuestResponseDto>> GetById(Guid id)
        {
            var quest = await _repository.GetByIdAsync(id);

            if (quest == null || quest.IsDeleted)
                return NotFound();

            if (quest.FamilyId != FamilyId)
                return Forbid();

            if (UserRole == "Child" && quest.ChildId != UserId)
                return Forbid();

            return Ok(quest.Adapt<QuestResponseDto>());
        }

        #endregion

        #region PARENT ACTIONS

        [HttpPost]
        [Authorize(Roles = "Parent")]
        public async Task<ActionResult<QuestResponseDto>> Create(CreateQuestRequestDto request)
        {
            var quest = request.Adapt<QuestItem>();
            quest.ParentId = UserId;
            quest.FamilyId = FamilyId;

            await _repository.AddAsync(quest);
            await _repository.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = quest.Id }, quest.Adapt<QuestResponseDto>());
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Parent")]
        public async Task<IActionResult> Update(Guid id, UpdateQuestRequestDto request)
        {
            var quest = await GetOwnedQuest(id);
            if (quest == null) return NotFound();

            request.Adapt(quest);
            await _repository.UpdateAsync(quest);
            await _repository.SaveChangesAsync();

            return NoContent();
        }

        [HttpPatch("{id}/resolve")]
        [Authorize(Roles = "Parent")]
        public async Task<IActionResult> Resolve(Guid id, [FromQuery] bool approve)
        {
            var quest = await GetOwnedQuest(id);
            if (quest == null) return NotFound("Quest not found or access denied.");

            if (quest.Status != QuestStatus.Submitted)
                return BadRequest("Only submitted quests can be resolved.");

            quest.Status = approve ? QuestStatus.Completed : QuestStatus.Rejected;
            quest.ResolvedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(quest);
            await _repository.SaveChangesAsync();

            return Ok(new { Message = $"Quest {(approve ? "approved" : "rejected")}!", Status = quest.Status.ToString() });
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = "Parent")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var quest = await GetOwnedQuest(id);
            if (quest == null) return NotFound();

            quest.IsDeleted = true;
            await _repository.UpdateAsync(quest);
            await _repository.SaveChangesAsync();
            return NoContent();
        }

        #endregion

        #region CHILD ACTIONS

        [HttpPatch("{id}/complete")]
        [Authorize(Roles = "Child")]
        public async Task<IActionResult> Complete(Guid id)
        {
            var quest = await _repository.GetByIdAsync(id);
            if (quest == null || quest.IsDeleted || quest.ChildId != UserId) return NotFound();

            if (quest.Status != QuestStatus.Pending && quest.Status != QuestStatus.Rejected)
                return BadRequest("Quest is already closed or submitted.");

            quest.Status = (quest.Type == QuestType.AutoApproved) ? QuestStatus.Completed : QuestStatus.Submitted;

            await _repository.UpdateAsync(quest);
            await _repository.SaveChangesAsync();

            return Ok(new { Message = "Quest submitted!", NewStatus = quest.Status.ToString() });
        }

        #endregion
    }
}
