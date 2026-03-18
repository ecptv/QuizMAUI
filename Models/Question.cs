using SQLite;

namespace QuizMAUI.Models;

[Table("Questions")]
public class Question
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string QuestionText { get; set; } = string.Empty;

    [NotNull]
    public string OptionA { get; set; } = string.Empty;

    [NotNull]
    public string OptionB { get; set; } = string.Empty;

    [NotNull]
    public string OptionC { get; set; } = string.Empty;

    [NotNull]
    public string OptionD { get; set; } = string.Empty;

    /// <summary>0=A, 1=B, 2=C, 3=D</summary>
    public int CorrectOption { get; set; }

    public string Category { get; set; } = string.Empty;

    /// <summary>1=Ușor, 2=Mediu, 3=Dificil</summary>
    public int Difficulty { get; set; } = 1;

    // Proprietati derivate (Ignore pentru SQLite)
    [Ignore]
    public string CorrectAnswerText => CorrectOption switch
    {
        0 => OptionA,
        1 => OptionB,
        2 => OptionC,
        3 => OptionD,
        _ => OptionA
    };

    [Ignore]
    public string DifficultyLabel => Difficulty switch
    {
        1 => "Ușor",
        2 => "Mediu",
        3 => "Dificil",
        _ => "Mediu"
    };

    [Ignore]
    public string DifficultyEmoji => Difficulty switch
    {
        1 => "🟢",
        2 => "🟡",
        3 => "🔴",
        _ => "🟡"
    };

    [Ignore]
    public string CategoryEmoji => Category switch
    {
        "Matematică" => "📐",
        "Fizică" => "⚛️",
        "Chimie" => "🧪",
        "Biologie" => "🧬",
        "Istorie" => "📜",
        "Geografie" => "🌍",
        _ => "📚"
    };
}
