using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adventure_Game
{
    public abstract class Enemy
    {

        public string Name { get; private set; }
        public Enemy(string name)
        {
            Name = name;
            
        }

        public abstract void React(); 
    }
}
