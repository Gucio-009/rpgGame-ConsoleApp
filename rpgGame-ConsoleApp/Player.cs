namespace rpgGame_ConsoleApp
{
    class Player : Character
    {
        private List<Item> Items = new List<Item>();
        public Player(string name, int maxHp, int damage) : base(name, maxHp, damage)
        {
            
        }

        public override void Heal()
        {
            Potion potion = Items.OfType<Potion>().FirstOrDefault();
            if (potion != null)
            {
                CurrentHp += Potion.health;
                Items.Remove(potion);
            }
            else
                Console.WriteLine("You do not have any potions to use");
        }

        public override void TakeDamage(Character character)
        {
            character.CurrentHp -= rnd.Next(Damage-10, Damage);
        }

        public void ShowItems()
        {
            foreach (Item item in Items)
            {
                Console.WriteLine(item.ToString());
            }
        }

        public void AddItem(Item item) 
        { 
            Items.Add(item);
        }

        public void RemoveItem(Item item)
        {
            Items.Remove(item);
        }
    }
}
