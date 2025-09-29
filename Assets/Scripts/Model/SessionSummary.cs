namespace Ritualfall
{
public readonly struct SessionSummary
{
    public readonly int Score;
    public readonly GameOverReason GameOverReason;

    public SessionSummary(int score, GameOverReason gameOverReason)
    {
        Score = score;
        GameOverReason = gameOverReason;
    }

    public override string ToString() { return $"Session summary: Score={Score}, GameOverReason={GameOverReason}"; }
}
}