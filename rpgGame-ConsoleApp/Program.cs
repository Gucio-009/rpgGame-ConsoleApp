namespace rpgGame_ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            WriteYellow("elo");
            Console.WriteLine("Set Your Character");
            Console.WriteLine("Exit");

            

            while(Console.ReadKey().Key != ConsoleKey.Escape)
            {
                
            }

            Console.ReadKey();


        }

        static void WriteYellow(string text)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(text);
            Console.ForegroundColor = ConsoleColor.White;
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