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

        public QuestsController(IQuestRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<QuestResponseDto>>> GetAll()
        {
            var quests = await _repository.GetAllAsync();

            return Ok(quests.Adapt<IEnumerable<QuestResponseDto>>());
        }

        [HttpPost]
        [Authorize(Roles = "Parent")]
        public async Task<ActionResult<QuestResponseDto>> Create(CreateQuestRequestDto request)
        {
            var quest = request.Adapt<QuestItem>();

            var parentIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var familyIdClaim = User.Claims.FirstOrDefault(c => c.Type == "FamilyId")?.Value;

            if (Guid.TryParse(parentIdClaim, out var pId)) quest.ParentId = pId;
            if (Guid.TryParse(familyIdClaim, out var fId)) quest.FamilyId = fId;

            await _repository.AddAsync(quest);
            await _repository.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = quest.Id }, quest.Adapt<QuestResponseDto>());
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Parent")]
        public async Task<IActionResult> Update(Guid id, UpdateQuestRequestDto request)
        {
            var quest = await _repository.GetByIdAsync(id);
            if (quest == null) return NotFound();

            request.Adapt(quest);

            await _repository.UpdateAsync(quest);
            await _repository.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Parent")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var quest = await _repository.GetByIdAsync(id);
            if (quest == null) return NotFound();

            quest.IsDeleted = true;

            await _repository.UpdateAsync(quest);
            await _repository.SaveChangesAsync();

            return NoContent();
        }

        [HttpPatch("{id}/complete")]
        [Authorize(Roles = "Child")]
        public async Task<IActionResult> Complete(Guid id)
        {
            var quest = await _repository.GetByIdAsync(id);

            if (quest == null || quest.IsDeleted)
                return NotFound("Quest not found.");

            if (quest.Status == QuestStatus.Completed || quest.Status == QuestStatus.Submitted)
            {
                return BadRequest("Quest is already completed or submitted for approval.");
            }

            var childIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (Guid.TryParse(childIdClaim, out var cId) && quest.ChildId != cId)
                return Forbid();

            if (quest.Type == QuestType.AutoApproved)
            {
                quest.Status = QuestStatus.Completed;
            }
            else
            {
                quest.Status = QuestStatus.Submitted;
            }

            await _repository.UpdateAsync(quest);
            await _repository.SaveChangesAsync();

            return Ok(new { Message = "Quest status updated", NewStatus = quest.Status.ToString() });
        }

        [HttpPatch("{id}/approve")]
        [Authorize(Roles = "Parent")]
        public async Task<IActionResult> Approve(Guid id)
        {
            var quest = await _repository.GetByIdAsync(id);

            if (quest == null || quest.IsDeleted)
                return NotFound("Quest not found.");

            if (quest.Status != QuestStatus.Submitted)
            {
                return BadRequest("Only submitted quests can be approved.");
            }

            var familyIdClaim = User.Claims.FirstOrDefault(c => c.Type == "FamilyId")?.Value;
            if (Guid.TryParse(familyIdClaim, out var fId) && quest.FamilyId != fId)
                return Forbid();

            quest.Status = QuestStatus.Completed;

            await _repository.UpdateAsync(quest);
            await _repository.SaveChangesAsync();

            return Ok(new { Message = "Quest approved! Reward granted.", Status = quest.Status.ToString() });
        }

        [HttpPatch("{id}/reject")]
        [Authorize(Roles = "Parent")]
        public async Task<IActionResult> Reject(Guid id)
        {
            var quest = await _repository.GetByIdAsync(id);

            if (quest == null || quest.IsDeleted)
                return NotFound("Quest not found.");

            if (quest.Status != QuestStatus.Submitted)
            {
                return BadRequest("Only submitted quests can be rejected.");
            }


            var familyIdClaim = User.Claims.FirstOrDefault(c => c.Type == "FamilyId")?.Value;
            if (Guid.TryParse(familyIdClaim, out var fId) && quest.FamilyId != fId)
                return Forbid();


            quest.Status = QuestStatus.Rejected;

            await _repository.UpdateAsync(quest);
            await _repository.SaveChangesAsync();

            return Ok(new { Message = "Quest has been rejected and closed.", Status = quest.Status.ToString() });
        }
    }
}
