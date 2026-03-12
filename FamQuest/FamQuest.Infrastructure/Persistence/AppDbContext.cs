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

        // ესენი იქნება ცხრილები შენს SQL ბაზაში
        public DbSet<QuestItem> Quests { get; set; } = null!;
        public DbSet<QuizQuestion> QuizQuestions { get; set; } = null!;
        public DbSet<QuizOption> QuizOptions { get; set; } = null!;
        public DbSet<UserStats> UserStats { get; set; } = null!;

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
        }
    }
}
