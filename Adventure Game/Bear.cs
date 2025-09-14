using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adventure_Game
{
    public class Bear : Enemy
    {
        public Bear() : base("Bear") { }

        public override void React() 
        {
            Console.WriteLine($"The {Name} is scared and runs away!");
        }
    }
}
