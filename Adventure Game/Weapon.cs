using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adventure_Game
{
    public class Weapon
    {
        public string Name { get; set; }

        public Weapon(string weaponName)
        {
            Name = weaponName; 
        }
    }
}
