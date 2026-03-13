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
        private readonly IUserRepository _userRepository;
        private readonly IWalletRepository _walletRepository;

        public QuizService(IQuizRepository quizRepository, IUserRepository userRepository, IWalletRepository walletRepository)
        {
            _quizRepository = quizRepository;
            _userRepository = userRepository;
            _walletRepository = walletRepository;
        }

        public async Task<Guid> CreateQuizAsync(CreateQuizRequestDto request, Guid parentId)
        {
            var wallet = await _walletRepository.GetByUserIdAsync(parentId);
            if (wallet == null) throw new Exception("Wallet not found!");
            if (wallet.Balance < request.RewardAmount) throw new Exception("Insufficient funds!");

            wallet.Balance -= request.RewardAmount;
            wallet.LockedBalance += request.RewardAmount;

            var parent = await _userRepository.GetByIdAsync(parentId);
            if (parent == null) throw new Exception("Parent not found.");

            var quiz = new Quiz
            {
                Title = request.Title,
                Description = request.Description,
                RewardAmount = request.RewardAmount,
                ParentId = parentId,
                FamilyId = parent.FamilyId,
                ChildId = request.ChildId,
                Status = QuestStatus.Pending,
                CreatedAt = DateTime.UtcNow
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

            await _walletRepository.UpdateAsync(wallet);
            await _quizRepository.AddAsync(quiz);

            await _quizRepository.SaveChangesAsync();
            await _walletRepository.SaveChangesAsync();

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
            quiz.UpdatedAt = DateTime.UtcNow;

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

            if (request.Answers.Count != quiz.Questions.Count)
            {
                throw new InvalidOperationException($"You must answer all {quiz.Questions.Count} questions. You only answered {request.Answers.Count}.");
            }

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

        public async Task<bool> ResolveQuizAsync(Guid quizId, Guid parentId, bool approve)
        {
            var quiz = await _quizRepository.GetByIdAsync(quizId);

            if (quiz == null) return false;

            if (quiz.ParentId != parentId)
            {
                throw new UnauthorizedAccessException("You are not authorized to resolve this quiz.");
            }

            if (quiz.Status != QuestStatus.Submitted)
                return false;

            var parentWallet = await _walletRepository.GetByUserIdAsync(parentId);
            var childWallet = await _walletRepository.GetByUserIdAsync(quiz.ChildId);

            if (parentWallet == null || childWallet == null)
                throw new Exception("One of the wallets was not found.");

            if (approve)
            {
                parentWallet.LockedBalance -= quiz.RewardAmount;
                childWallet.Balance += quiz.RewardAmount;

                quiz.Status = QuestStatus.Completed;

                await _walletRepository.AddTransactionAsync(new Transaction
                {
                    Id = Guid.NewGuid(),
                    WalletId = childWallet.Id,
                    Amount = quiz.RewardAmount,
                    Type = "Credit",
                    Status = TransactionStatus.Completed,
                    Description = $"Quiz Reward: {quiz.Title}",
                    CreatedAt = DateTime.UtcNow
                });
            }
            else
            {
                parentWallet.LockedBalance -= quiz.RewardAmount;
                parentWallet.Balance += quiz.RewardAmount;

                quiz.Status = QuestStatus.Pending;
            }


            await _walletRepository.UpdateAsync(parentWallet);
            await _walletRepository.UpdateAsync(childWallet);
            await _quizRepository.UpdateAsync(quiz);

            await _walletRepository.SaveChangesAsync();
            await _quizRepository.SaveChangesAsync();

            return true;
        }
        public async Task<List<QuizResponseDto>> GetAllQuizzesAsync(Guid familyId, Guid userId, string role)
        {
            var allQuizzes = await _quizRepository.GetAllAsync();

            var query = allQuizzes.Where(q => q.FamilyId == familyId && !q.IsDeleted);

            if (role == "Child")
            {
                query = query.Where(q => q.ChildId == userId);
            }

            return query.Adapt<List<QuizResponseDto>>();
        }
    }
}
