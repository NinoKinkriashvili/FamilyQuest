// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.DTOs;
using FluentValidation;

namespace FamQuest.Core.Application.Validators
{
    public class CreateQuizRequestValidator : AbstractValidator<CreateQuizRequestDto>
    {
        public CreateQuizRequestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Quiz title is required")
                .Length(3, 100).WithMessage("Title must be between 3 and 100 characters");

            RuleFor(x => x.RewardAmount)
                .GreaterThan(0).WithMessage("Reward amount must be greater than 0");

            RuleFor(x => x.Questions)
                .NotEmpty().WithMessage("Quiz must have questions")
                .Must(x => x.Count >= 3 && x.Count <= 10)
                .WithMessage("A quiz must have between 3 and 10 questions");

            RuleForEach(x => x.Questions).SetValidator(new CreateQuizQuestionValidator());
        }
    }
}
