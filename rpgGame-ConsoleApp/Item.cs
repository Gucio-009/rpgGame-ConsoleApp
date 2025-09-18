namespace rpgGame_ConsoleApp
{
    abstract class Item
    {
        public string Name { get; }
        public string Description { get; }

        protected Item(string name, string description)
        {
            this.Name = name;
            this.Description = description;
        }

        public override string ToString()
        {
            return ($"{Name} - {Description}");
        }
    }
}
