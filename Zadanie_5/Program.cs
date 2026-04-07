using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_5
{
    class Program
    {
        static void Main(string[] args)
        {
            Player player1 = new Player("Иван");
            player1.PrintInfo();
            Console.WriteLine("Сколько очков добавить первому игроку?");
            int points1 = Convert.ToInt32(Console.ReadLine());
            player1.AddPoints(points1);
            player1.CheckRecord();

            Player player2 = new Player("Дмитрий");
            player2.PrintInfo();
            Console.WriteLine("Сколько очков добавить второму игроку?");
            int points2 = Convert.ToInt32(Console.ReadLine());
            player2.AddPoints(points2);
            player2.CheckRecord();

            Player player3 = new Player("Михаил");
            player3.PrintInfo();
            Console.WriteLine("Сколько очков добавить третьему игроку?");
            int points3 = Convert.ToInt32(Console.ReadLine());
            player3.AddPoints(points3);
            player3.CheckRecord();

            Console.WriteLine("Итоговый рекордсмен: ");
            Player.PrintRecord();
        }
    }
    class Player
    {
        public string Name;
        public int Score;
        public static int highScore=0;
        public static string recordHolder;
        public Player(string name)
        {
            Name = name;
            Score = 0;
        }
        public void AddPoints(int points)
        {
            if (points > 0)
            {
                Score += points;
                Console.WriteLine($"{Name} получил {points} очков. Итого: {Score}");
            }
        }
        public void CheckRecord()
        {
            if (Score > highScore)
            {
                highScore = Score;
                recordHolder = Name;
                Console.WriteLine($"новый рекорд! {Name}: {Score} очков!");
            }
            else
            {
                Console.WriteLine($"{Name} ({Score}) не побил рекорд ");
            }
        }
        public static void PrintRecord()
        {
            Console.WriteLine($" {recordHolder} — {highScore} очков");
        }
        public void PrintInfo()
        {
            Console.WriteLine($"{Name}: {Score} очков");
        }
    }
}
