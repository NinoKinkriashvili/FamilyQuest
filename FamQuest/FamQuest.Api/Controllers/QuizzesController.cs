// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.DTOs;
using FamQuest.Core.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FamQuest.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class QuizzesController : ControllerBase
    {
        private readonly IQuizService _quizService;

        public QuizzesController(IQuizService quizService)
        {
            _quizService = quizService;
        }


        #region COMMON ACTIONS

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var quizzes = await _quizService.GetAllQuizzesAsync(FamilyId, UserId, UserRole);
            return Ok(quizzes);
        }

        #endregion

        #region Helpers (Private)

        private Guid UserId => Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        private string UserRole => User.FindFirst(ClaimTypes.Role)?.Value!;

        private Guid FamilyId => Guid.Parse(User.Claims.FirstOrDefault(c => c.Type == "FamilyId")?.Value!);

        #endregion

        [HttpPost]
        [Authorize(Roles = "Parent")]
        public async Task<IActionResult> CreateQuiz([FromBody] CreateQuizRequestDto request)
        {
            var quizId = await _quizService.CreateQuizAsync(request, UserId);
            return Ok(new { Id = quizId });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetQuiz(Guid id)
        {
            var quiz = await _quizService.GetQuizByIdAsync(id);
            if (quiz == null) return NotFound();

            return Ok(quiz);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Parent")]
        public async Task<IActionResult> UpdateQuiz(Guid id, [FromBody] UpdateQuizRequestDto request)
        {
            var result = await _quizService.UpdateQuizAsync(id, request, UserId);
            if (!result) return Unauthorized("You can only edit quizzes you created.");

            return Ok(new { Message = "Quiz updated successfully" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Parent")]
        public async Task<IActionResult> DeleteQuiz(Guid id)
        {
            var result = await _quizService.DeleteQuizAsync(id, UserId);
            if (!result) return Unauthorized("You can only delete quizzes you created.");

            return NoContent();
        }

        [HttpPost("{id}/submit")]
        [Authorize(Roles = "Child")]
        public async Task<IActionResult> SubmitQuiz(Guid id, [FromBody] SubmitQuizRequestDto request)
        {
            try
            {
                var currentChildId = UserId;
                var result = await _quizService.SubmitQuizAsync(id, request, currentChildId);

                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id}/resolve")]
        [Authorize(Roles = "Parent")]
        public async Task<IActionResult> ResolveQuiz(Guid id, [FromQuery] bool approve)
        {
            try
            {
                var result = await _quizService.ResolveQuizAsync(id, UserId, approve);

                if (!result)
                    return BadRequest("Quiz could not be resolved. Ensure it exists and is in 'Submitted' status.");

                return Ok(new { Message = approve ? "Approved" : "Rejected" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
            }
        }
    }
}
