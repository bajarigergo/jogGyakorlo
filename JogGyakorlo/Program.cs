using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace JogiKvizApp
{
    // Adatmodellek
    public class QuizData
    {
        public string quizTitle { get; set; }
        public int totalQuestions { get; set; }
        public List<Question> questions { get; set; }
    }

    public class Question
    {
        public string section { get; set; }
        public string questionNumber { get; set; }
        public string question { get; set; }
        public Dictionary<string, string> options { get; set; }
        public string correctAnswer { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Clear();

            // JSON fájl beolvasása
            string jsonPath = "C:\\Users\\gergo\\source\\repos\\JogGyakorlo\\JogGyakorlo\\jogi_kviz_with_answer.json";

            if (!File.Exists(jsonPath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"HIBA: A '{jsonPath}' fájl nem található!");
                Console.ResetColor();
                Console.WriteLine("\nNyomj meg egy billentyűt a kilépéshez...");
                Console.ReadKey();
                return;
            }

            QuizData quizData;
            try
            {
                string jsonContent = File.ReadAllText(jsonPath);
                quizData = JsonSerializer.Deserialize<QuizData>(jsonContent);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"HIBA a JSON beolvasásakor: {ex.Message}");
                Console.ResetColor();
                Console.WriteLine("\nNyomj meg egy billentyűt a kilépéshez...");
                Console.ReadKey();
                return;
            }

            // Üdvözlő képernyő
            ShowWelcome(quizData);

            // Kérdések számának bekérése
            int questionCount = GetQuestionCount(quizData.totalQuestions);

            // Véletlenszerű kérdések kiválasztása (duplikáció nélkül)
            List<Question> selectedQuestions = SelectRandomQuestions(quizData.questions, questionCount);

            // Kvíz indítása
            int correctCount = RunQuiz(selectedQuestions);

            // Összegző megjelenítése
            ShowSummary(correctCount, questionCount);

            Console.WriteLine("\nNyomj meg egy billentyűt a kilépéshez...");
            Console.ReadKey();
        }

        static void ShowWelcome(QuizData quizData)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║              JOGI ALAPOK KVÍZ ALKALMAZÁS                   ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine($"Elérhető kérdések száma: {quizData.totalQuestions}");
            Console.WriteLine();
        }

        static int GetQuestionCount(int maxQuestions)
        {
            int count;

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"Hány kérdést szeretnél megválaszolni? (1-{maxQuestions}): ");
                Console.ResetColor();

                string input = Console.ReadLine();

                if (int.TryParse(input, out count) && count >= 1 && count <= maxQuestions)
                {
                    return count;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Érvénytelen szám! Kérlek, adj meg egy számot 1 és {maxQuestions} között.");
                Console.ResetColor();
            }
        }

        static List<Question> SelectRandomQuestions(List<Question> allQuestions, int count)
        {
            Random random = new Random();

            // Véletlenszerű sorrendbe rendezés és a kért számú kérdés kiválasztása
            return allQuestions
                .OrderBy(x => random.Next())
                .Take(count)
                .ToList();
        }

        static int RunQuiz(List<Question> questions)
        {
            int correctCount = 0;
            int currentQuestionNum = 1;
            int totalQuestions = questions.Count;

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("═══════════════════════════════════════════════════════════");
            Console.WriteLine("                    KVÍZ ELKEZDŐDÖTT                       ");
            Console.WriteLine("═══════════════════════════════════════════════════════════");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("Nyomj ENTER-t a kezdéshez...");
            Console.ReadLine();

            foreach (var question in questions)
            {
                Console.Clear();

                // Kérdés fejléc
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"╔═══════════════════════════════════════════════════════════╗");
                Console.WriteLine($"║  Kérdés {currentQuestionNum}/{totalQuestions}".PadRight(60) + "║");
                Console.WriteLine($"║  [{question.section}] #{question.questionNumber}".PadRight(60) + "║");
                Console.WriteLine($"╚═══════════════════════════════════════════════════════════╝");
                Console.ResetColor();
                Console.WriteLine();

                // Kérdés szövege
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(WrapText(question.question, 60));
                Console.ResetColor();
                Console.WriteLine();

                // Válaszlehetőségek
                Console.ForegroundColor = ConsoleColor.Gray;
                foreach (var option in question.options.OrderBy(o => o.Key))
                {
                    Console.WriteLine($"  {option.Key}) {option.Value}");
                }
                Console.ResetColor();
                Console.WriteLine();

                // Válasz bekérése
                string userAnswer = GetUserAnswer();

                // Válasz kiértékelése
                bool isCorrect = EvaluateAnswer(userAnswer, question.correctAnswer);

                if (isCorrect)
                {
                    correctCount++;
                    ShowCorrectFeedback();
                }
                else
                {
                    ShowIncorrectFeedback(question.correctAnswer);
                }

                currentQuestionNum++;

                // Következő kérdésre lépés
                if (currentQuestionNum <= totalQuestions)
                {
                    Console.WriteLine("\nNyomj ENTER-t a következő kérdéshez...");
                    Console.ReadLine();
                }
            }

            return correctCount;
        }

        static string GetUserAnswer()
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Válaszod (a/b/c/d): ");
                Console.ResetColor();

                string input = Console.ReadLine()?.Trim().ToLower();

                if (input == "a" || input == "b" || input == "c" || input == "d")
                {
                    return input;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Érvénytelen válasz! Csak 'a', 'b', 'c' vagy 'd' betűt adj meg.");
                Console.ResetColor();
            }
        }

        static bool EvaluateAnswer(string userAnswer, string correctAnswer)
        {
            // Ha a correctAnswer "?" akkor figyelmeztető üzenet (nincs helyes válasz megadva)
            if (correctAnswer == "?")
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("\n⚠ FIGYELEM: Ehhez a kérdéshez nincs helyes válasz megadva a JSON-ban!");
                Console.ResetColor();
                return false;
            }

            return userAnswer == correctAnswer.ToLower();
        }

        static void ShowCorrectFeedback()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("✓ ═══════════════════════════════════════════════════════");
            Console.WriteLine("✓         HELYES VÁLASZ! Gratulálunk! 🎉");
            Console.WriteLine("✓ ═══════════════════════════════════════════════════════");
            Console.ResetColor();
        }

        static void ShowIncorrectFeedback(string correctAnswer)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("✗ ═══════════════════════════════════════════════════════");
            Console.WriteLine("✗         HELYTELEN VÁLASZ! ❌");
            Console.WriteLine($"✗         A helyes válasz: {correctAnswer.ToUpper()}");
            Console.WriteLine("✗ ═══════════════════════════════════════════════════════");
            Console.ResetColor();
        }

        static void ShowSummary(int correctCount, int totalQuestions)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔═══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    KVÍZ BEFEJEZVE!                        ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();

            double percentage = (double)correctCount / totalQuestions * 100;

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"  Összesen megválaszolt kérdések: {totalQuestions}");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  Helyes válaszok: {correctCount}");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  Helytelen válaszok: {totalQuestions - correctCount}");
            Console.ResetColor();
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  Eredmény: {percentage:F1}%");
            Console.ResetColor();
            Console.WriteLine();

            // Értékelés
            Console.ForegroundColor = GetGradeColor(percentage);
            Console.WriteLine($"  Értékelés: {GetGrade(percentage)}");
            Console.ResetColor();
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("═══════════════════════════════════════════════════════════");
            Console.ResetColor();
        }

        static string GetGrade(double percentage)
        {
            if (percentage >= 90) return "Kiváló! 🌟";
            if (percentage >= 75) return "Jó! 👍";
            if (percentage >= 60) return "Közepes 📚";
            if (percentage >= 50) return "Elégséges 📖";
            return "Elégtelen 😔";
        }

        static ConsoleColor GetGradeColor(double percentage)
        {
            if (percentage >= 90) return ConsoleColor.Green;
            if (percentage >= 75) return ConsoleColor.Cyan;
            if (percentage >= 60) return ConsoleColor.Yellow;
            if (percentage >= 50) return ConsoleColor.DarkYellow;
            return ConsoleColor.Red;
        }

        static string WrapText(string text, int maxWidth)
        {
            if (text.Length <= maxWidth)
                return text;

            var words = text.Split(' ');
            var lines = new List<string>();
            var currentLine = "";

            foreach (var word in words)
            {
                if ((currentLine + word).Length > maxWidth)
                {
                    lines.Add(currentLine.Trim());
                    currentLine = word + " ";
                }
                else
                {
                    currentLine += word + " ";
                }
            }

            if (!string.IsNullOrEmpty(currentLine))
                lines.Add(currentLine.Trim());

            return string.Join("\n", lines);
        }
    }
}
