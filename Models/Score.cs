using SQLite;

namespace QuizMAUI.Models;

[Table("Scores")]
public class Score
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string PlayerName { get; set; } = string.Empty;
    public int CorrectAnswers { get; set; }
    public int TotalQuestions { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public int TimeSpentSeconds { get; set; }

    [Ignore]
    public int Percentage => TotalQuestions > 0
        ? (CorrectAnswers * 100) / TotalQuestions
        : 0;

    [Ignore]
    public string RankEmoji => Percentage switch
    {
        >= 90 => "🏆",
        >= 70 => "🥈",
        >= 50 => "🥉",
        _ => "📚"
    };

    [Ignore]
    public string TimeFormatted => TimeSpentSeconds < 60
        ? $"{TimeSpentSeconds}s"
        : $"{TimeSpentSeconds / 60}m {TimeSpentSeconds % 60}s";
}
