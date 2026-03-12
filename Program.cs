using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Дзшка
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string savedirectoryname = "saveDirectory";
            string savefilename = "players.txt";
            string savefileleader = "leaderboard.txt";
            string fullPath = Path.Combine(Directory.GetCurrentDirectory(), savedirectoryname, savefilename);
            string pathLeader = Path.Combine(Directory.GetCurrentDirectory(), savedirectoryname, savefileleader);
            List<PlayerProfile> players = LoadPlayers(fullPath);
            Console.Write("Введите имя игрока:");
            string nameplayer = Console.ReadLine();

            var existing = players.FirstOrDefault(p => p.PlayerName.Equals(nameplayer, StringComparison.OrdinalIgnoreCase));

            PlayerProfile currentPlayer;
            if (existing == null)
            {
                currentPlayer = new PlayerProfile(nameplayer, 1, 0);
                players.Add(currentPlayer);
                SavePlayers(fullPath, players);
                SaveLeaderboard(pathLeader, players);
                Console.WriteLine("Новый игрок создан.");
            }
            else
            {
                currentPlayer = existing;
                Console.WriteLine("Игрок загружен.");
            }

            Random random = new Random();
            Console.WriteLine("Игра: Угадай число!");

            while (true)
            {
                Console.WriteLine($"Доступные уровни: 1..{currentPlayer.MaxLevel}");

                int selectedLevel = GetValidLevel(currentPlayer.MaxLevel);

                PlayGame(selectedLevel, currentPlayer, random);

                SavePlayers(fullPath, players);
                SaveLeaderboard(pathLeader, players);

                Console.WriteLine($"Текущие данные: Игрок {currentPlayer.PlayerName}, Макс. уровень {currentPlayer.MaxLevel}, Счёт {currentPlayer.Score}.");

                Console.WriteLine("1 - Выбрать уровень");
                Console.WriteLine("2 - Выйти");
                Console.Write("Ваш выбор: ");

                string choice = Console.ReadLine();
                if (choice == "2")
                {
                    DisplayLeaderboard(pathLeader);
                    break;
                }
            }
        }

        static List<PlayerProfile> LoadPlayers(string filePath)
        {
            var players = new List<PlayerProfile>();
            if (!File.Exists(filePath))
                return players;
            string[] lines = File.ReadAllLines(filePath);
            List<string> tempBlock = new List<string>();
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) { continue; }
                if (line.Trim() == "---")
                {
                    tempBlock.Clear();
                    continue;
                }
                tempBlock.Add(line);
                if (tempBlock.Count == 3)
                {
                    try
                    {
                        string nameLine = tempBlock[0];
                        if (!nameLine.StartsWith("PlayerName:"))
                            throw new FormatException("Ожидалось PlayerName:");
                        string name = nameLine.Substring("PlayerName:".Length).Trim();

                        string levelLine = tempBlock[1];
                        if (!levelLine.StartsWith("MaxLevel:"))
                            throw new FormatException("Ожидалось MaxLevel:");
                        string levelStr = levelLine.Substring("MaxLevel:".Length).Trim();
                        int maxLevel = int.Parse(levelStr);

                        string scoreLine = tempBlock[2];
                        if (!scoreLine.StartsWith("Score:"))
                            throw new FormatException("Ожидалось Score:");
                        string scoreStr = scoreLine.Substring("Score:".Length).Trim();
                        int score = int.Parse(scoreStr);

                        PlayerProfile player = new PlayerProfile(name, maxLevel, score);
                        players.Add(player);
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException("Ошибка при разборе блока данных: " + ex.Message);
                    }
                    finally { tempBlock.Clear(); }
                }
            }
            return players;
        }
        public static void SavePlayers(string filePath, List<PlayerProfile> players)
        {
            var lines = new List<string>();

            for (int i = 0; i < players.Count; i++)
            {
                PlayerProfile p = players[i];

                lines.Add($"PlayerName: {p.PlayerName}");
                lines.Add($"MaxLevel: {p.MaxLevel}");
                lines.Add($"Score: {p.Score}");

                if (i < players.Count - 1)
                {
                    lines.Add("---");
                }
            }

            string directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllLines(filePath, lines);
        }
        public static int PlayScore(int level)
        {
                    switch (level)
                    {
                        case 1: return 10;
                        case 2: return 50;
                        case 3: return 100;
                        case 4: return 250;
                        case 5: return 1000;
                default: throw new ArgumentException("Неверный уровень");
            }
        }
        static int GetValidLevel(int maxLevel)
        {
            while (true)
            {
                Console.Write($"Введите уровень (1..{maxLevel}): ");
                if (int.TryParse(Console.ReadLine(), out int level) &&
                    level >= 1 && level <= maxLevel)
                    return level;
                Console.WriteLine("Некорректный ввод.");
            }
        }

        static void PlayGame(int level, PlayerProfile player, Random random)
        {
            int maxRange = PlayScore(level);
            int secret = random.Next(1, maxRange + 1);

            Console.WriteLine($"Загадано число от 1 до {maxRange}");

            while (true)
            {
                Console.Write("Ваше предположение: ");
                if (int.TryParse(Console.ReadLine(), out int guess))
                {
                    if (guess < secret)
                        Console.WriteLine("Больше");
                    else if (guess > secret)
                        Console.WriteLine("Меньше");
                    else
                    {
                        Console.WriteLine("Поздравляю! Вы угадали!");

                        player.Score += level * level * 10;

                        if (level == player.MaxLevel && player.MaxLevel < 5)
                        {
                            player.MaxLevel++;
                            Console.WriteLine($"Поздравляем! Ваш максимальный уровень повышен до {player.MaxLevel}!");
                        }
                        return;
                    }
                }
                else
                {
                    Console.WriteLine("Введите число!");
                }
            }
        }
        static void SaveLeaderboard(string filePath, List<PlayerProfile> players)
        {
            var lines = new List<string>();
            for (int i = 0; i < players.Count; i++)
            {
                var p = players[i];
                lines.Add($"PlayerName: {p.PlayerName}");
                lines.Add($"Level: {p.MaxLevel}");
                lines.Add($"Score: {p.Score}");
                if (i < players.Count - 1)
                    lines.Add("---");
            }
            string directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);
            File.WriteAllLines(filePath, lines);
        }
        static List<PlayerProfile> LeaderBoard(string filePath)
        {
            var players = new List<PlayerProfile>();
            if (!File.Exists(filePath))
                return players;
            string[] lines = File.ReadAllLines(filePath);
            List<string> block = new List<string>();
            foreach (string rawLine in lines)
            {
                string line = rawLine.Trim();
                if (string.IsNullOrWhiteSpace(line))
                    continue;
                if (line == "---")
                {
                    block.Clear();
                    continue;
                }
                block.Add(line);
                if (block.Count == 3)
                {
                    try
                    {
                        if (!block[0].StartsWith("PlayerName:"))
                            throw new FormatException($"Ожидалось PlayerName: {block[0]}");
                        string name = block[0].Substring("PlayerName:".Length).Trim();

                        if (!block[1].StartsWith("Level:"))
                            throw new FormatException($"Ожидалось Level: {block[1]}");
                        string levelStr = block[1].Substring("Level:".Length).Trim();
                        if (!int.TryParse(levelStr, out int level))
                            throw new FormatException($"Некорректный уровень: {levelStr}");

                        if (!block[2].StartsWith("Score:"))
                            throw new FormatException($"Ожидалось Score: {block[2]}");
                        string scoreStr = block[2].Substring("Score:".Length).Trim();
                        if (!int.TryParse(scoreStr, out int score))
                            throw new FormatException($"Некорректный счёт: {scoreStr}");

                        players.Add(new PlayerProfile(name, level, score));
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException($"Ошибка парсинга leaderboard: {ex.Message}. Блок: [{string.Join(" | ", block)}]");
                    }
                    block.Clear();
                }
            }
            return players;
        }
        static void DisplayLeaderboard(string filePath)
        {
            List<PlayerProfile> leaders = LeaderBoard(filePath);
            if (leaders.Count == 0)
            {
                Console.WriteLine("Таблица лидеров пуста.");
                return;
            }
            leaders = leaders.OrderByDescending(p => p.Score).ToList();

            Console.WriteLine("Игрок | Уровень | Счёт");
            foreach (var p in leaders)
            {
                Console.WriteLine($"{p.PlayerName} | {p.MaxLevel} | {p.Score}");
            }
        }
    }
}
