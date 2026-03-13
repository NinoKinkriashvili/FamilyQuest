// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.DTOs;
using FamQuest.Core.Application.Interfaces;
using FamQuest.Core.Domain.Enums;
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

        #region Helpers (Private)

        private Guid UserId => Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        private string UserRole => User.FindFirst(ClaimTypes.Role)?.Value!;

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
                var result = await _quizService.SubmitQuizAsync(id, request, UserId);
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
