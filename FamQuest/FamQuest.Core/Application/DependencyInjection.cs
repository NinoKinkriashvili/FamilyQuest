// Copyright (C) FamQuest. All Rights Reserved.

using System.Reflection;
using FamQuest.Core.Application.DTOs;
using FamQuest.Core.Application.Interfaces;
using FamQuest.Core.Application.Services;
using FamQuest.Core.Application.Validators;
using FluentValidation;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;

namespace FamQuest.Core.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var config = TypeAdapterConfig.GlobalSettings;
            config.Scan(Assembly.GetExecutingAssembly());

            services.AddSingleton(config);
            services.AddScoped<IMapper, ServiceMapper>();
            services.AddScoped<IQuizService, QuizService>();
            services.AddScoped<IQuestService, QuestService>();
            // services.AddScoped<IQuestRepository, QuestRepository>();

            services.AddScoped<IValidator<CreateQuizRequestDto>, CreateQuizRequestValidator>();
            services.AddScoped<IValidator<CreateQuizQuestionDto>, CreateQuizQuestionValidator>();
            services.AddScoped<IValidator<CreateQuizOptionDto>, CreateQuizOptionValidator>();

            return services;
        }
    }
}
