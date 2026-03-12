// Copyright (C) FamQuest. All Rights Reserved.

using FamQuest.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FamQuest.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<QuestItem> Quests { get; set; } = null!;
        public DbSet<QuizQuestion> QuizQuestions { get; set; } = null!;
        public DbSet<QuizOption> QuizOptions { get; set; } = null!;
        public DbSet<UserStats> UserStats { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<QuestItem>(entity =>
            {
                entity.Property(e => e.RewardAmount).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<UserStats>(entity =>
            {
                entity.Property(e => e.TotalEarned).HasColumnType("decimal(18,2)");
                entity.Property(e => e.TotalLost).HasColumnType("decimal(18,2)");
            });

            // test users

            var sharedFamilyId = Guid.Parse("99999999-9999-9999-9999-999999999999");

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Username = "Teona Lagurashvili",
                    Role = "Parent",
                    FamilyId = sharedFamilyId
                },

                new User
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    Username = "George Skhirtladze",
                    Role = "Parent",
                    FamilyId = sharedFamilyId
                },

                new User
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Username = "Lizi Skhirtladze",
                    Role = "Child",
                    FamilyId = sharedFamilyId
                },

                new User
                {
                    Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    Username = "Andria Skhirtladze",
                    Role = "Child",
                    FamilyId = sharedFamilyId
                }
            );
        }
    }
}
