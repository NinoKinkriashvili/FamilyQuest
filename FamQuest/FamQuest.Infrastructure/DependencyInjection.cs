// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Application.Interfaces;
using FamQuest.Core.Application.Services;
using FamQuest.Infrastructure.Persistence;
using FamQuest.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FamQuest.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("FamQuestDb")));

            services.AddScoped<IQuestRepository, QuestRepository>();
            services.AddScoped<IQuizRepository, QuizRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IWalletRepository, WalletRepository>();

            return services;
        }
    }
}
