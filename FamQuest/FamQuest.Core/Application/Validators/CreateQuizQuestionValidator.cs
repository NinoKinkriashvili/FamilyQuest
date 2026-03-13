// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.DTOs;
using FluentValidation;

namespace FamQuest.Core.Application.Validators
{
    public class CreateQuizQuestionValidator : AbstractValidator<CreateQuizQuestionDto>
    {
        public CreateQuizQuestionValidator()
        {
            RuleFor(x => x.QuestionText)
                .NotEmpty().WithMessage("Question text is required")
                .MinimumLength(5).WithMessage("Question text must be at least 5 characters");

            RuleFor(x => x.Options)
                .NotNull()
                .Must(x => x.Count >= 2 && x.Count <= 4)
                .WithMessage("Each question must have between 2 and 4 options")

                .Must(options => options.Count(o => o.IsCorrect) == 1)
                .WithMessage("Each question must have exactly one correct answer");

            RuleForEach(x => x.Options)
                .SetValidator(new CreateQuizOptionValidator());
        }
    }
}
