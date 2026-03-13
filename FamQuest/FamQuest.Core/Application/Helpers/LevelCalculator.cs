// Copyright (C) FamQuest. All Rights Reserved.

namespace FamQuest.Core.Application.Helpers
{
    public static class LevelCalculator
    {
        private static readonly List<int> LevelThresholds = new()
        {
            10,  // Level 2
            25,  // Level 3
            45,  // Level 4
            70,  // Level 5
            100, // Level 6
            140, // Level 7
            190, // Level 8
            250, // Level 9
            320  // Level 10
        };

        public static (int Level, decimal NextLevelXp) GetLevelInfo(decimal totalEarned)
        {
            int currentLevel = 1;
            decimal nextLevelXp = LevelThresholds[0];

            for (int i = 0; i < LevelThresholds.Count; i++)
            {
                if (totalEarned >= LevelThresholds[i])
                {
                    currentLevel = i + 2;

                    if (i + 1 < LevelThresholds.Count)
                        nextLevelXp = LevelThresholds[i + 1];
                    else
                        nextLevelXp = -1;
                }
                else
                {
                    nextLevelXp = LevelThresholds[i];
                    break;
                }
            }

            return (currentLevel, nextLevelXp);
        }
    }
}
