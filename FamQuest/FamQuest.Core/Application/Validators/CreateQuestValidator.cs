// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.DTOs;
using FluentValidation;

namespace FamQuest.Core.Application.Validators
{
    public class CreateQuestValidator : AbstractValidator<CreateQuestRequestDto>
    {
        public CreateQuestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Quest title is required.")
                .MaximumLength(100).WithMessage("Title cannot exceed 100 characters.");

            RuleFor(x => x.RewardAmount)
                .GreaterThan(0).WithMessage("Reward amount must be greater than zero.");

            RuleFor(x => x.ChildId)
                .NotEmpty().WithMessage("You must select a child for this quest.");

            RuleFor(x => x.Type)
                .IsInEnum().WithMessage("Please select a valid quest type.");

            RuleFor(x => x.Deadline)
                .Must(d => !d.HasValue || d.Value > DateTime.UtcNow)
                .WithMessage("Deadline must be in the future.");
        }
    }
}
