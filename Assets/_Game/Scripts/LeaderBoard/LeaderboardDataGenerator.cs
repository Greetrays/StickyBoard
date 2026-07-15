using System;
using System.Collections.Generic;

namespace OverMobile.Leaderboard
{
    public sealed class LeaderboardDataGenerator
    {
        private static readonly string[] Names =
        {
            "ShadowFox",
            "IronWolf",
            "NightRaven",
            "PixelKnight",
            "CyberBear",
            "SilentStorm",
            "RedDragon",
            "FrostByte",
            "DarkHunter",
            "LuckyStrike",
            "CrazyPanda",
            "NeonTiger",
            "MoonWalker",
            "FireMage",
            "StoneGolem",
            "VoidRunner",
            "RoyalSlime",
            "FastRabbit",
            "SteelGhost",
            "GoldenEagle"
        };

        private readonly Random _random;

        public LeaderboardDataGenerator(int seed)
        {
            _random = new Random(seed);
        }

        public IReadOnlyList<LeaderboardEntryData> Generate(int playersCount, int minScore, int maxScore)
        {
            ValidateArguments(playersCount, minScore, maxScore);

            int currentPlayerId = _random.Next(0, playersCount);

            List<GeneratedPlayer> generatedPlayers = new List<GeneratedPlayer>(playersCount);

            HashSet<int> usedScores = new HashSet<int>();

            for (int id = 0; id < playersCount; id++)
            {
                int score = GenerateUniqueScore(usedScores, minScore, maxScore);

                generatedPlayers.Add(new GeneratedPlayer(id, GenerateName(id), score, id == currentPlayerId));
            }

            generatedPlayers.Sort((left, right) => right.Score.CompareTo(left.Score));

            List<LeaderboardEntryData> result = new List<LeaderboardEntryData>(playersCount);

            for (int index = 0; index < generatedPlayers.Count; index++)
            {
                GeneratedPlayer player = generatedPlayers[index];

                result.Add(new LeaderboardEntryData(id: player.Id, rank: index + 1, playerName: player.Name,score: player.Score, isCurrentPlayer: player.IsCurrentPlayer));
            }

            return result;
        }

        private int GenerateUniqueScore(HashSet<int> usedScores, int minScore, int maxScore)
        {
            int score;

            do
            {
                score = _random.Next(minScore, maxScore + 1);
            }
            while (!usedScores.Add(score));

            return score;
        }

        private string GenerateName(int playerId)
        {
            string baseName = Names[_random.Next(Names.Length)];

            return $"{baseName}_{playerId + 1:00}";
        }

        private static void ValidateArguments(int playersCount, int minScore, int maxScore)
        {
            if (playersCount <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(playersCount),
                    "Players count must be greater than zero.");
            }

            if (minScore > maxScore)
            {
                throw new ArgumentException(
                    "Minimum score cannot be greater than maximum score.");
            }

            long availableScores =
                (long)maxScore - minScore + 1;

            if (availableScores < playersCount)
            {
                throw new ArgumentException(
                    "The score range is too small to generate unique scores.");
            }
        }

        private sealed class GeneratedPlayer
        {
            public int Id { get; }
            public string Name { get; }
            public int Score { get; }
            public bool IsCurrentPlayer { get; }

            public GeneratedPlayer(int id, string name, int score, bool isCurrentPlayer)
            {
                Id = id;
                Name = name;
                Score = score;
                IsCurrentPlayer = isCurrentPlayer;
            }
        }
    }
}