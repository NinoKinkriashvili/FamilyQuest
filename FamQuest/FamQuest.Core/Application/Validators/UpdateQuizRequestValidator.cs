// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.DTOs;
using FluentValidation;

namespace FamQuest.Core.Application.Validators
{
    public class UpdateQuizRequestValidator : AbstractValidator<UpdateQuizRequestDto>
    {
        public UpdateQuizRequestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(100).WithMessage("Title cannot exceed 100 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description is too long.");

            RuleFor(x => x.RewardAmount)
                .GreaterThan(0).WithMessage("Reward must be greater than 0.");
        }
    }
}
