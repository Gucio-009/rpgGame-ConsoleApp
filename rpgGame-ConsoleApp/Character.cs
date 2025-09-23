using System.Security.Cryptography;

namespace rpgGame_ConsoleApp
{
    abstract class Character
    {
        public string Name { get; set; }
        public int MaxHp { get; }
        private int currentHp;
        public int CurrentHp
        {
            get { return currentHp; }
            set
            {
                if (value < 0) currentHp = 0;
                else if (value > MaxHp) currentHp = MaxHp;
                else currentHp = value;
            }
        }
        public int Damage { get; }

        protected Random rnd = new Random();

        public Character(string name, int maxHp, int damage)
        {
            this.Name = name;
            this.MaxHp = maxHp;
            this.Damage = damage;
            CurrentHp = maxHp;
        }

        public override string ToString()
        {
            return ($"{Name} - {CurrentHp}hp");
        }

        public abstract void TakeDamage(Character character);
        public abstract void Heal();
        public virtual bool IsAlive()
        {
            return (CurrentHp > 0);
        }

    }
}
