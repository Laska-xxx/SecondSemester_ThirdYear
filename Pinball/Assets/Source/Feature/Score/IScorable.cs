namespace Feature.Score
{
    public interface IScorable
    {
        int ScoreValue { get; }
        void AwardScore(ScoreManager scoreManager);
    }
}