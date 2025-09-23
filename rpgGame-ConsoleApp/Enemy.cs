using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rpgGame_ConsoleApp
{
    class Enemy : Character
    {
        public Enemy(string name, int maxHp, int damage) : base(name, maxHp, damage)
        {
        }

        public override void Heal()
        {
            throw new NotImplementedException();
        }

        public override void TakeDamage(Character character)
        {
            character.CurrentHp -= rnd.Next(Damage - 8, Damage); 
        }

        public Potion Drop()
        {
            Potion potion = new Potion("Potion", "For healing");
            return potion;
        }
    }
}
