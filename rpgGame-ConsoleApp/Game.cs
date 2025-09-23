using System.Threading;
using System.Threading.Tasks;

namespace rpgGame_ConsoleApp
{
    class Game
    {
        private static Player player;
        private static new List<Enemy> enemyList;

        public Game()
        {
            player = new Player("Worrior", 100, 15);

            enemyList = new List<Enemy>()
            {
                new Enemy("Golem", 100, 10),
                new Enemy("Troll", 115, 10)
            };
        }

        public void Init()
        {
            Console.Title = "RPG GAME";
            Console.SetWindowSize(80, 25);
            Console.CursorVisible = false;

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.SetCursorPosition(40, 2);
            Console.WriteLine("=== RPG GAME STARTS! ===");
            Thread.Sleep(2000);
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
        }

        public void MainMenu()
        {
            int n = 0;
            bool shouldExit = false;
            ChangeOption(n);

            while (!shouldExit)
            {
                switch (Console.ReadKey(true).Key)
                {
                    case ConsoleKey.UpArrow:
                        if (n >= 1)
                            n--;
                        break;
                    case ConsoleKey.DownArrow:
                        if (n <= 1)
                            n++;
                        break;
                    case ConsoleKey.Enter:
                        if (n == 2)
                        {
                            shouldExit = true;
                            break;
                        }
                        Enter(n);
                        break;
                    case ConsoleKey.Escape:
                        shouldExit = true;
                        break;
                }
                ChangeOption(n);
            }
        }

        private static void StartGame()
        {
            Console.Clear();
            Console.WriteLine("=== Gra startuje! ===");
            Console.WriteLine(player.ToString());

            // Prosta pętla gry
            foreach (var enemy in enemyList)
            {
                Console.WriteLine($"\nNowy wróg: {enemy.Name}");
                Battle(enemy);

                if (player.CurrentHp <= 0)
                {
                    Console.WriteLine("Przegrałeś grę!");
                    return;
                }
            }

            Console.WriteLine("Gratulacje! Pokonałeś wszystkich wrogów!");
        }

        private static void Battle(Enemy enemy)
        {
            while (enemy.Health > 0 && player.Health > 0)
            {
                Console.WriteLine("\n1. Atakuj");
                Console.WriteLine("2. Użyj mikstury");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    enemy.TakeDamage(player);
                }
                else if (choice == "2")
                {
                    player.Heal();
                }

                if (enemy.Health > 0)
                {
                    player.TakeDamage(enemy);
                }

                Console.WriteLine(player.ToString());
                Console.WriteLine(enemy.ToString());
            }

            if (player.Health > 0)
                Console.WriteLine($"Pokonałeś {enemy.Name}!");
        }
        

        private static void ChangeName()
        {
            Console.Clear ();
            Console.WriteLine($"Set your character's name: [current: {player.Name}]");
            string input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
            {
                player.Name = input;
            }
        }

        private static void WriteYellow(string text)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(text);
            Console.ForegroundColor = ConsoleColor.White;
        }

        private static void ChangeOption(int n)
        {
            Console.Clear();
            Console.SetCursorPosition(5, 1);
            Console.WriteLine("=== RPG GAME ===");
            string[] array = { " Start Game", " Set Your Character", " Exit" };
            for (int i = 0; i < 3; i++)
            {
                if (n != i)
                    Console.WriteLine(array[i]);
                else
                    WriteYellow(array[i]);
            }
        }

        private static void Enter(int n)
        {
            switch (n)
            {
                case 0:
                    StartGame();
                    break;
                case 1:
                    ChangeName();
                    break;
            }
        }

    }
}
