using System.Threading;

namespace rpgGame_ConsoleApp
{
    class Game
    {
        private Player player;
        private new List<Enemy> enemyList;

        public Game()
        {
            player = new Player("Worrior", 100, 15);

            enemyList = new List<Enemy>()
            {
                new Enemy("Golem", 100, 10),
                new Enemy("Troll", 115, 10)
            };
        }

        public static void Init()
        {
            Console.Title = "RPG GAME";
            Console.SetWindowSize(80, 25);
            Console.CursorVisible = false;

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.SetCursorPosition(40, 2);
            Console.WriteLine("=== RPG GAME STARTS! ===");
            Thread.Sleep(5);
            Console.ForegroundColor = ConsoleColor.White;
        }

        public void MainMenu()
        {
            Console.WriteLine("");
        }

    }
}
