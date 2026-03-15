using System;
using System.IO;
using System.Threading;

class Program
{
    // Oyun Ayarları
    static int width = 20;
    static int height = 10;
    static int playerX = 10;
    static int itemX, itemY;
    static int score = 0;
    static string logFile = "game_log.txt";
    static Random rnd = new Random();

    static void Main()
    {
        // Dosyayı temizle ve başlat
        File.WriteAllText(logFile, "--- OYUN BASLADI ---\n");
        
        itemX = rnd.Next(0, width);
        itemY = 0;

        Console.CursorVisible = false;

        while (score < 10) // 10 puanda oyun biter
        {
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.LeftArrow && playerX > 0) {
                    playerX--;
                    Log("INPUT", $"key=LeftArrow playerX={playerX} playerY={height - 1}");
                }
                else if (key == ConsoleKey.RightArrow && playerX < width - 1) {
                    playerX++;
                    Log("INPUT", $"key=RightArrow playerX={playerX} playerY={height - 1}");
                }
            }

            // Obje hareketi
            itemY++;
            Log("UPDATE", $"itemMoved x={itemX} y={itemY}");

            // Çarpışma kontrolü
            if (itemY >= height - 1)
            {
                if (itemX == playerX)
                {
                    score++;
                    Log("COLLISION", $"score={score}");
                }
                
                // Yeni obje spawn et
                itemX = rnd.Next(0, width);
                itemY = 0;
                Log("UPDATE", $"itemSpawned x={itemX} y=0");
            }

            Draw();
            Thread.Sleep(100); // Oyun hızı
        }

        Log("END", $"Oyun Bitti. Final Skor: {score}");
        Console.Clear();
        Console.WriteLine("TEBRİKLER! Oyunu Kazandınız.");
    }

    static void Draw()
    {
        Console.SetCursorPosition(0, 0);
        for (int y = 0; y < height; y++)
        {
            string line = "|";
            for (int x = 0; x < width; x++)
            {
                if (x == playerX && y == height - 1) line += "@";
                else if (x == itemX && y == itemY) line += "*";
                else line += " ";
            }
            Console.WriteLine(line + "|");
        }
        Console.WriteLine($"Skor: {score} (Hedef: 10)");
    }

    static void Log(string tag, string message)
    {
        string logEntry = $"{tag} -> {message}";
        File.AppendAllText(logFile, logEntry + Environment.NewLine);
    }
}