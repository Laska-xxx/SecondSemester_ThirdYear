namespace Features.Score
{
    public class Score
    {
        public int CurrentScore { get; private set; }

        public void AddPoint()
        {
            CurrentScore++;
        }
    }
}