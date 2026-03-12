// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.DTOs;
using FluentValidation;

namespace FamQuest.Core.Application.Validators
{
    public class UpdateQuestValidator : AbstractValidator<UpdateQuestRequestDto>
    {
        public UpdateQuestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Updated title cannot be empty.")
                .MaximumLength(100).WithMessage("Title is too long.");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");

            RuleFor(x => x.RewardAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Reward amount cannot be negative.");

            RuleFor(x => x.Deadline)
                .Must(d => !d.HasValue || d.Value > DateTime.UtcNow)
                .WithMessage("The new deadline must be in the future.");
        }
    }
}
