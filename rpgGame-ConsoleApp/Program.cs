namespace rpgGame_ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Potion potion = new Potion("dsadas", "Dasdde hp");
            Potion potion2 = new Potion("Lek", "Dodaje hp");
            Player player = new Player("Kozak", 100, 15);
            Enemy enemy = new Enemy("Frajer", 100, 13);

            enemy.TakeDamage(player);
            enemy.TakeDamage(player);
            enemy.TakeDamage(player);
            enemy.TakeDamage(player);
            Console.WriteLine(player.ToString());   
            player.AddItem(potion);
            player.Heal();
            player.AddItem(potion2);
            player.ShowItems();
            player.Heal();
            Console.WriteLine(player.ToString());
            Console.ReadLine();

            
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