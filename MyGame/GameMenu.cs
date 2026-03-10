using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyGame
{
    internal class GameMenu
    {
        public static void Menu(Person hero,in Stats gameStats)
        {
            byte choice = 0;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\v\v\t\t Pause \v");
                Console.WriteLine($"\t Total kills: {gameStats.killMob} \v");
                if (choice == 0)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine("\t Upgrade \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("\t Upgrade \v");
                }

                if (choice == 1)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine("\t Back \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("\t Back \v");
                }
                var key = Console.ReadKey().Key;
                switch (key)
                {
                    case ConsoleKey.W:
                        if (choice > 0)
                            choice--;
                        break;
                    case ConsoleKey.S:
                        if (choice < 1)
                            choice++;
                        break;
                    case ConsoleKey.Enter:
                        switch (choice)
                        {
                            case 0:
                                Upgrade(hero);
                                break;
                            case 1:

                                return;

                        }
                        break;

                }

            }
        }

        static void Upgrade(Person hero)
        {
            byte choice = 0;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\v\v\t\t Upgrade \v");
                Console.WriteLine($"\v\t Coin = {hero.EXP} \v");
                if (choice == 0)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"\t Upgrade damage: {hero.lowDamage + 1} - {hero.highDamage + 1} Coin: -2 \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"\t Upgrade damage: {hero.lowDamage + 1} - {hero.highDamage + 1} Coin: -2 \v");
                }

                if (hero.armorClass == 15)
                {
                    if (choice == 1)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($"\t Upgrade Armor class: MAX \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Armor class: MAX \v");
                    }
                }
                else
                {
                    if (choice == 1)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($"\t Upgrade Armor class: {hero.armorClass + 1} Coin: -6 \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Armor class: {hero.armorClass + 1} Coin: -6 \v");
                    }
                }
                if (hero.HP == 20)
                {
                    if (choice == 2)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($"\t Heal potion: HP MAX \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Heal potion: HP MAX \v");
                    }
                }
                else
                {
                    if (choice == 2)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($"\t Heal potion: +5 HP Coin: -1 \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Heal potion: +5 HP Coin: -1 \v");
                    }
                }

                if (choice == 3)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine("\t Back \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("\t Back \v");
                }
                var key = Console.ReadKey().Key;
                switch (key)
                {
                    case ConsoleKey.W:
                        if (choice > 0)
                            choice--;
                        break;
                    case ConsoleKey.S:
                        if (choice < 3)
                            choice++;
                        break;
                    case ConsoleKey.Enter:
                        switch (choice)
                        {
                            case 0:
                                if (hero.EXP >= 2)
                                {
                                    hero.EXP -= 2;
                                    hero.lowDamage++;
                                    hero.highDamage++;
                                }
                                break;
                            case 1:
                                if (hero.EXP >= 6 && hero.armorClass != 15)
                                {
                                    hero.EXP -= 6;
                                    hero.armorClass++;
                                }
                                break;
                            case 2:
                                if (hero.EXP >= 1 && hero.HP <= 15)
                                {
                                    hero.EXP -= 1;
                                    hero.HP += 5;
                                }
                                else if (hero.EXP >= 1 && hero.HP != 20)
                                {
                                    int remainder = 20 - hero.HP;
                                    hero.EXP -= 1;
                                    hero.HP += remainder;
                                }
                                break;
                            case 3:
                                return;

                        }
                        break;

                }

            }
        }
    }
}
