namespace rpgGame_ConsoleApp
{
    internal class Program
    {

        static void Main(string[] args)
        {
            WriteYellow("Start Game");
            Console.WriteLine("Set Your Character");
            Console.WriteLine("Exit");
            int n = 0;
            bool shouldExit = false;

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
                        Enter(n);
                        break;
                    case ConsoleKey.Escape:
                        shouldExit = true;
                        break;
                }
                ChangeOption(n);                
            }            
        }

        static void WriteYellow(string text)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(text);
            Console.ForegroundColor = ConsoleColor.White;
        }

        static void ChangeOption(int n)
        {
            string[] array = { "Start Game", "Set Your Character", "Exit" };
            Console.Clear();
            for (int i = 0; i < 3; i++) 
            {
                if(n!=i)
                    Console.WriteLine(array[i]);
                else
                    WriteYellow(array[i]);
            }
        }

        static void Enter(int n)
        {
            switch(n) {
                case 1:

        }
    }
}


/*
 * RPG GAME
 * 
 * First thing to do:
 * Cla
 * 
 * Functions ->
 *  spawning enemies
 *  battles
 *  
 *  
 */