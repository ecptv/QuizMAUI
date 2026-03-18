using SQLite;
using QuizMAUI.Models;

namespace QuizMAUI.Data;

public class DatabaseService
{
    private SQLiteAsyncConnection? _db;
    private static readonly string DbPath =
        Path.Combine(FileSystem.AppDataDirectory, "quiz_educational.db3");

    public async Task InitializeAsync()
    {
        if (_db is not null) return;

        _db = new SQLiteAsyncConnection(DbPath,
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

        await _db.CreateTableAsync<Question>();
        await _db.CreateTableAsync<Score>();

        // Seed date initiale daca tabela e goala
        int count = await _db.Table<Question>().CountAsync();
        if (count == 0)
            await SeedQuestionsAsync();
    }

    private SQLiteAsyncConnection Db => _db!;

    // ─── QUESTIONS CRUD ───────────────────────────────────────────

    public Task<List<Question>> GetAllQuestionsAsync() =>
        Db.Table<Question>().OrderBy(q => q.Category).ToListAsync();

    public Task<List<Question>> GetQuestionsByCategoryAsync(string category) =>
        category == "Toate"
            ? Db.Table<Question>().ToListAsync()
            : Db.Table<Question>().Where(q => q.Category == category).ToListAsync();

    public Task<Question?> GetQuestionAsync(int id) =>
        Db.Table<Question>().Where(q => q.Id == id).FirstOrDefaultAsync();

    public Task<int> AddQuestionAsync(Question q) => Db.InsertAsync(q);

    public Task<int> UpdateQuestionAsync(Question q) => Db.UpdateAsync(q);

    public Task<int> DeleteQuestionAsync(int id) =>
        Db.DeleteAsync<Question>(id);

    public Task<int> GetQuestionsCountAsync() =>
        Db.Table<Question>().CountAsync();

    public async Task<List<string>> GetCategoriesAsync()
    {
        var all = await Db.Table<Question>()
            .OrderBy(q => q.Category).ToListAsync();
        var cats = all.Select(q => q.Category).Distinct().ToList();
        cats.Insert(0, "Toate");
        return cats;
    }

    // ─── SCORES CRUD ──────────────────────────────────────────────

    public Task<List<Score>> GetAllScoresAsync() =>
        Db.Table<Score>().OrderByDescending(s => s.CorrectAnswers).ToListAsync();

    public Task<int> AddScoreAsync(Score s) => Db.InsertAsync(s);

    public Task<int> DeleteAllScoresAsync() =>
        Db.ExecuteAsync("DELETE FROM Scores");

    // ─── SEED ─────────────────────────────────────────────────────

    private async Task SeedQuestionsAsync()
    {
        var questions = new List<Question>
        {
            // ── MATEMATICĂ ──
            new() { QuestionText = "Cât este 7 × 8?", OptionA = "54", OptionB = "56", OptionC = "48", OptionD = "63", CorrectOption = 1, Category = "Matematică", Difficulty = 1 },
            new() { QuestionText = "Cât este rădăcina pătrată din 144?", OptionA = "11", OptionB = "13", OptionC = "12", OptionD = "14", CorrectOption = 2, Category = "Matematică", Difficulty = 1 },
            new() { QuestionText = "Care este cel mai mic număr prim?", OptionA = "1", OptionB = "2", OptionC = "3", OptionD = "0", CorrectOption = 1, Category = "Matematică", Difficulty = 1 },
            new() { QuestionText = "Suma unghiurilor unui triunghi este:", OptionA = "360°", OptionB = "90°", OptionC = "270°", OptionD = "180°", CorrectOption = 3, Category = "Matematică", Difficulty = 1 },
            new() { QuestionText = "Cât este 2¹⁰?", OptionA = "512", OptionB = "2048", OptionC = "1024", OptionD = "256", CorrectOption = 2, Category = "Matematică", Difficulty = 2 },
            new() { QuestionText = "Care este formula ariei unui cerc?", OptionA = "2πr", OptionB = "πr²", OptionC = "πd", OptionD = "r²", CorrectOption = 1, Category = "Matematică", Difficulty = 2 },
            new() { QuestionText = "Câte zerouri are numărul un milion?", OptionA = "5", OptionB = "7", OptionC = "8", OptionD = "6", CorrectOption = 3, Category = "Matematică", Difficulty = 1 },
            new() { QuestionText = "Cât este 15% din 200?", OptionA = "25", OptionB = "35", OptionC = "30", OptionD = "20", CorrectOption = 2, Category = "Matematică", Difficulty = 1 },

            // ── FIZICĂ ──
            new() { QuestionText = "Viteza luminii în vid este aproximativ:", OptionA = "200.000 km/s", OptionB = "150.000 km/s", OptionC = "400.000 km/s", OptionD = "300.000 km/s", CorrectOption = 3, Category = "Fizică", Difficulty = 1 },
            new() { QuestionText = "Ce unitate măsoară intensitatea curentului electric?", OptionA = "Volt", OptionB = "Watt", OptionC = "Amper", OptionD = "Ohm", CorrectOption = 2, Category = "Fizică", Difficulty = 1 },
            new() { QuestionText = "Formula forței în mecanică este:", OptionA = "F = m + a", OptionB = "F = m × a", OptionC = "F = m / a", OptionD = "F = a / m", CorrectOption = 1, Category = "Fizică", Difficulty = 1 },
            new() { QuestionText = "Ce se măsoară în Jouli?", OptionA = "Forța", OptionB = "Puterea", OptionC = "Energia", OptionD = "Presiunea", CorrectOption = 2, Category = "Fizică", Difficulty = 1 },
            new() { QuestionText = "Temperatura de fierbere a apei la presiune normală este:", OptionA = "90°C", OptionB = "110°C", OptionC = "80°C", OptionD = "100°C", CorrectOption = 3, Category = "Fizică", Difficulty = 1 },
            new() { QuestionText = "Care lege explică gravitația universală?", OptionA = "Legea lui Ohm", OptionB = "Legea lui Newton", OptionC = "Legea lui Pascal", OptionD = "Legea lui Archimede", CorrectOption = 1, Category = "Fizică", Difficulty = 2 },

            // ── CHIMIE ──
            new() { QuestionText = "Formula chimică a apei este:", OptionA = "H₂O₂", OptionB = "HO", OptionC = "H₃O", OptionD = "H₂O", CorrectOption = 3, Category = "Chimie", Difficulty = 1 },
            new() { QuestionText = "Simbolul chimic al aurului este:", OptionA = "Ag", OptionB = "Al", OptionC = "Au", OptionD = "Ar", CorrectOption = 2, Category = "Chimie", Difficulty = 1 },
            new() { QuestionText = "Câte elemente are tabelul periodic?", OptionA = "92", OptionB = "110", OptionC = "118", OptionD = "100", CorrectOption = 2, Category = "Chimie", Difficulty = 2 },
            new() { QuestionText = "Formula dioxidului de carbon este:", OptionA = "CO", OptionB = "C₂O", OptionC = "CO₃", OptionD = "CO₂", CorrectOption = 3, Category = "Chimie", Difficulty = 1 },
            new() { QuestionText = "Ce este NaCl?", OptionA = "Zahăr", OptionB = "Sare de bucătărie", OptionC = "Bicarbonat", OptionD = "Oțet", CorrectOption = 1, Category = "Chimie", Difficulty = 1 },

            // ── BIOLOGIE ──
            new() { QuestionText = "Ce organ pompează sângele în corp?", OptionA = "Ficatul", OptionB = "Rinichii", OptionC = "Plămânii", OptionD = "Inima", CorrectOption = 3, Category = "Biologie", Difficulty = 1 },
            new() { QuestionText = "ADN-ul se găsește în:", OptionA = "Ribozomi", OptionB = "Nucleul celulei", OptionC = "Mitocondrie", OptionD = "Membrana celulară", CorrectOption = 1, Category = "Biologie", Difficulty = 2 },
            new() { QuestionText = "Câți cromozomi are celula umană normală?", OptionA = "23", OptionB = "48", OptionC = "36", OptionD = "46", CorrectOption = 3, Category = "Biologie", Difficulty = 2 },
            new() { QuestionText = "Ce proces produc plantele prin fotosinteză?", OptionA = "CO₂", OptionB = "Azot", OptionC = "Oxigen", OptionD = "Hidrogen", CorrectOption = 2, Category = "Biologie", Difficulty = 1 },
            new() { QuestionText = "Cel mai mare organ al corpului uman este:", OptionA = "Creierul", OptionB = "Ficatul", OptionC = "Pielea", OptionD = "Intestinul", CorrectOption = 2, Category = "Biologie", Difficulty = 1 },

            // ── ISTORIE ──
            new() { QuestionText = "În ce an s-a format Unirea Principatelor Române?", OptionA = "1848", OptionB = "1877", OptionC = "1859", OptionD = "1881", CorrectOption = 2, Category = "Istorie", Difficulty = 1 },
            new() { QuestionText = "Cine a fost primul domn al României unite?", OptionA = "Carol I", OptionB = "Mihai Viteazul", OptionC = "Cuza", OptionD = "Ștefan cel Mare", CorrectOption = 2, Category = "Istorie", Difficulty = 1 },
            new() { QuestionText = "În ce an a avut loc Marea Unire a României?", OptionA = "1916", OptionB = "1920", OptionC = "1918", OptionD = "1919", CorrectOption = 2, Category = "Istorie", Difficulty = 1 },
            new() { QuestionText = "Al Doilea Război Mondial s-a terminat în:", OptionA = "1943", OptionB = "1946", OptionC = "1944", OptionD = "1945", CorrectOption = 3, Category = "Istorie", Difficulty = 1 },
            new() { QuestionText = "Cine a descoperit America în 1492?", OptionA = "Amerigo Vespucci", OptionB = "Vasco da Gama", OptionC = "Cristofor Columb", OptionD = "Ferdinand Magellan", CorrectOption = 2, Category = "Istorie", Difficulty = 1 },

            // ── GEOGRAFIE ──
            new() { QuestionText = "Care este capitala României?", OptionA = "Cluj-Napoca", OptionB = "Iași", OptionC = "Timișoara", OptionD = "București", CorrectOption = 3, Category = "Geografie", Difficulty = 1 },
            new() { QuestionText = "Cel mai lung râu din lume este:", OptionA = "Amazon", OptionB = "Mississippi", OptionC = "Nilul", OptionD = "Yangtze", CorrectOption = 2, Category = "Geografie", Difficulty = 1 },
            new() { QuestionText = "Câte continente are Terra?", OptionA = "5", OptionB = "6", OptionC = "8", OptionD = "7", CorrectOption = 3, Category = "Geografie", Difficulty = 1 },
            new() { QuestionText = "Cel mai mare ocean este:", OptionA = "Atlantic", OptionB = "Indian", OptionC = "Pacific", OptionD = "Arctic", CorrectOption = 2, Category = "Geografie", Difficulty = 1 },
            new() { QuestionText = "Care este cel mai mare deșert din lume?", OptionA = "Gobi", OptionB = "Sahara", OptionC = "Atacama", OptionD = "Antarctica", CorrectOption = 3, Category = "Geografie", Difficulty = 2 },
        };

        await Db.InsertAllAsync(questions);
    }
}
