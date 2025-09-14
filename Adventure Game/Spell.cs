using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adventure_Game
{
    public class Spell
    {
        public string Name { get; private set; }

        public Spell(string name)
        {
            Name = name;
        }
    }
}
