namespace OverMobile.Leaderboard
{
    public sealed class LeaderboardEntryData
    {
        public int Id { get; }
        public int Rank { get; }
        public string PlayerName { get; }
        public int Score { get; }
        public bool IsCurrentPlayer { get; }

        public LeaderboardEntryData(int id, int rank, string playerName, int score, bool isCurrentPlayer)
        {
            Id = id;
            Rank = rank;
            PlayerName = playerName;
            Score = score;
            IsCurrentPlayer = isCurrentPlayer;
        }
    }
}