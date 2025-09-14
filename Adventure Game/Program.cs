using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Adventure_Game
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello Hero! Enter your name: ");
            string name = Console.ReadLine();
            Player player = new Player(name);

            Console.WriteLine($"Welcome to the Adventure Game, {name}");
            Console.WriteLine("Let's get started!\n");
            Console.WriteLine("The forest was quiet, too quiet.\n");
            Console.WriteLine("You had been searching for the legendary Magic Box\n");
            Console.WriteLine("As you walked deeper into the woods, the silence was broken.\n");
            Console.WriteLine("From the shadows emerged a bear, its eyes glowing with unnatural rage.\n");
            Console.WriteLine("What will you do?");
            Console.WriteLine("1. Enter a cave");
            Console.WriteLine("2. Run through the forest\n");

            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                Console.WriteLine("You enter the cave and find a weapon!");
                player.Weapon = new Weapon("Fire Sword");

                Console.WriteLine("You see now two ways:");
                Console.WriteLine("1. Dark way");
                Console.WriteLine("2. way with light");

                int caveChoice = int.Parse(Console.ReadLine());

                if (caveChoice == 1)
                {
                    Console.WriteLine("Venomous snakes strike, but the fire blade and spell burn them away.\n");
                    Enemy snake = new Snake();
                    player.Attack(snake);
                    Console.WriteLine("You escape back to the forest, alive and armed!\n");
                }
                else
                {
                    Console.WriteLine("The legendary BigFoot appears.\n");
                    Enemy bigFoot = new BigFoot();
                    player.Attack(bigFoot);
                    Console.WriteLine("Neither weapon nor spell harms him. With one strike, he ends your quest.\n");
                    Console.WriteLine("GAME OVER!\n");
                    return;
                }
            }
            else if (choice == 2)
            {
                Console.WriteLine("You run through the forest without a weapon.\n");
                Console.WriteLine("The bear is here!\n");
                Console.WriteLine("Use a spell!");
                Enemy bear = new Bear();
                player.UseSpell(bear);
                Console.WriteLine("You survive, but without a weapon.");
            }
            else
            {
                Console.WriteLine("Invalid choice. Game Over.");
                return;
            }


            Console.WriteLine("At last, your path led to a towering castle wrapped in vines and shadows.\n");

            Enemy magicBoxProtector = new BigFoot();

            if (player.Weapon == null)
            {
                Console.WriteLine("At the castle gates, you find a Fire Sword!");
                player.Weapon = new Weapon("Fire Sword");
            }

            Console.WriteLine("The Magic Box waited inside, but before it stood a guardian older than the stones themselves.\n");
            Console.WriteLine("BigFoot, the eternal protector!\n");
            Console.WriteLine("If you had survived the cave, you knew the truth: spells do not work against him.\n");
            Console.WriteLine("If you had run through the forest, you know what now!\n");
            Console.WriteLine("How will you face BigFoot?");
            Console.WriteLine("1. No risk no fun?");
            Console.WriteLine("2. Use a spell to enhance your fire weapon but lose all your powers");

            int finalChoice = int.Parse(Console.ReadLine());

            if (finalChoice == 1)
            {
                Console.WriteLine("Sorry, The fun was your soul\n");
                Console.WriteLine("GAME OVER!\n");
                return;
            }
            else if (finalChoice == 2)
            {
                player.UseSpell(magicBoxProtector);
                player.Attack(magicBoxProtector);
                Console.WriteLine("With a final spell, you infused the weapon with blazing fury.\n");
                Console.WriteLine("The flames roared too bright, consuming your own strength, draining your power.\n");
                Console.WriteLine("But the sacrifice was worth it, the beast fell to its knees.\n");
                Console.WriteLine("The castle doors opened, You stood before the box, its ancient glow reflecting in your eyes.\n");
                Console.WriteLine($"You have claimed the Magic Box, {name}.\n");
                Console.WriteLine("THE ADVENTURE IS COMPLETE!\n");
            }
            else
            {
                Console.WriteLine("Invalid choice. Game Over.");
                return;
            }
        }
    }
}

    

