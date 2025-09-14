using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adventure_Game
{
    internal class Player
    {
        public string Name { get; private set; }
        public Weapon Weapon { get; set; }

        public Player(string name)
        {
            Name = name;
        }

        public void Attack(Enemy enemy)
        {
            Console.WriteLine($"{Name} attacks {enemy.Name}!");
            enemy.React(); 
        }

        public void UseSpell(Enemy enemy)
        {
            Console.WriteLine($"{Name} casts a spell on {enemy.Name}!");
            enemy.React();
        }
    }
}
    

