// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.DTOs;
using FluentValidation;

namespace FamQuest.Core.Application.Validators
{
    public class SubmitQuizRequestValidator : AbstractValidator<SubmitQuizRequestDto>
    {
        public SubmitQuizRequestValidator()
        {
            RuleFor(x => x.Answers)
                .NotEmpty().WithMessage("Answers cannot be empty.")
                .Must(answers => answers.All(a => a.QuestionId != Guid.Empty))
                .WithMessage("Each answer must have a valid QuestionId.");
            RuleFor(x => x.Answers)
                .Must(answers => answers.Select(a => a.QuestionId).Distinct().Count() == answers.Count)
                .WithMessage("You cannot provide multiple answers for the same question.");

        }
    }
}
