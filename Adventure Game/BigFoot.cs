using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adventure_Game
{
    public class BigFoot : Enemy
    {
        public BigFoot() : base("BigFoot") { }

        public override void React()
        {
            Console.WriteLine($"{Name} blocks your path. Nothing you have works against him!");
        }

    }
}
