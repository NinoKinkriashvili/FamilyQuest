// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.DTOs;
using FluentValidation;

namespace FamQuest.Core.Application.Validators
{
    public class CreateQuizOptionValidator : AbstractValidator<CreateQuizOptionDto>
    {
        public CreateQuizOptionValidator()
        {
            RuleFor(x => x.OptionText)
                .NotEmpty().WithMessage("Option text is required")
                .MaximumLength(200);
        }
    }
}
