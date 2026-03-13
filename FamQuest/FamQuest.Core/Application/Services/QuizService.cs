// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.DTOs;
using FamQuest.Core.Application.Interfaces;
using FamQuest.Core.Domain.Entities;
using FamQuest.Core.Domain.Enums;
using Mapster;

namespace FamQuest.Core.Application.Services
{
    public class QuizService : IQuizService
    {
        private readonly IQuizRepository _quizRepository;

        public QuizService(IQuizRepository quizRepository)
        {
            _quizRepository = quizRepository;
        }

        public async Task<Guid> CreateQuizAsync(CreateQuizRequestDto request, Guid parentId)
        {
            var quiz = new Quiz
            {
                Title = request.Title,
                Description = request.Description,
                RewardAmount = request.RewardAmount,
                ParentId = parentId,
                ChildId = request.ChildId,
                Status = QuestStatus.Pending
            };

            foreach (var questionDto in request.Questions)
            {
                var question = new QuizQuestion { QuestionText = questionDto.QuestionText };

                foreach (var optionDto in questionDto.Options)
                {
                    question.Options.Add(new QuizOption
                    {
                        OptionText = optionDto.OptionText,
                        IsCorrect = optionDto.IsCorrect
                    });
                }
                quiz.Questions.Add(question);
            }

            await _quizRepository.AddAsync(quiz);
            await _quizRepository.SaveChangesAsync();

            return quiz.Id;
        }

        public async Task<QuizResponseDto?> GetQuizByIdAsync(Guid quizId)
        {
            var quiz = await _quizRepository.GetQuizWithQuestionsAsync(quizId);
            return quiz?.Adapt<QuizResponseDto>();
        }

        public async Task<bool> UpdateQuizAsync(Guid quizId, UpdateQuizRequestDto request, Guid parentId)
        {
            var quiz = await _quizRepository.GetByIdAsync(quizId);
            if (quiz == null || quiz.ParentId != parentId) return false;

            quiz.Title = request.Title;
            quiz.Description = request.Description;
            quiz.RewardAmount = request.RewardAmount;

            await _quizRepository.UpdateAsync(quiz);
            return await _quizRepository.SaveChangesAsync();
        }

        public async Task<bool> DeleteQuizAsync(Guid quizId, Guid parentId)
        {
            var quiz = await _quizRepository.GetByIdAsync(quizId);
            if (quiz == null || quiz.ParentId != parentId) return false;

            quiz.IsDeleted = true;
            await _quizRepository.UpdateAsync(quiz);
            return await _quizRepository.SaveChangesAsync();
        }

        public async Task<QuizResultDto> SubmitQuizAsync(Guid quizId, SubmitQuizRequestDto request, Guid childId)
        {
            var quiz = await _quizRepository.GetQuizWithQuestionsAsync(quizId);

            if (quiz == null || quiz.ChildId != childId)
                throw new UnauthorizedAccessException("This quiz is not assigned to you.");

            if (quiz.Status == QuestStatus.Completed)
                throw new Exception("Quiz is already completed.");

            int correctAnswers = 0;
            foreach (var answer in request.Answers)
            {
                var question = quiz.Questions.FirstOrDefault(q => q.Id == answer.QuestionId);
                if (question == null) continue;

                var correctOption = question.Options.FirstOrDefault(o => o.IsCorrect);
                if (correctOption != null && correctOption.Id == answer.SelectedOptionId)
                    correctAnswers++;
            }

            quiz.CorrectAnswers = correctAnswers;
            quiz.TotalQuestions = quiz.Questions.Count;
            quiz.ScorePercentage = quiz.TotalQuestions == 0 ? 0 : (double)correctAnswers / quiz.TotalQuestions * 100;

            quiz.Status = QuestStatus.Submitted;

            await _quizRepository.UpdateAsync(quiz);
            await _quizRepository.SaveChangesAsync();

            return new QuizResultDto
            {
                TotalQuestions = quiz.TotalQuestions,
                CorrectAnswers = quiz.CorrectAnswers,
                ScorePercentage = quiz.ScorePercentage,
                IsSuccess = quiz.ScorePercentage >= 70
            };
        }
    }
}
