using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyGame
{
    internal class GameMenu
    {
        public static void Menu(Person hero,in Stats gameStats, Cost cost)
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
                                Upgrade(hero, cost);
                                break;
                            case 1:

                                return;

                        }
                        break;

                }

            }
        }

        static void Upgrade(Person hero, Cost cost)
        {
            byte choice = 0;
            Random Random = new Random();
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\v\v\t\t Upgrade \v");
                Console.WriteLine($"\v\t Coin = {hero.EXP} \v");
                if (choice == 0)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"\t Upgrade damage: {hero.highDamage + 2} Coin: -{cost.costUpgradeDamage} \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"\t Upgrade damage: {hero.highDamage + 2} Coin: -{cost.costUpgradeDamage} \v");
                }

                if (hero.CritChance == 10)
                {
                    if (choice == 1)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($"\t Upgrade Crit. Chance: MAX \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Crit. Chance: MAX \v");
                    }
                }
                else
                {
                    if (choice == 1)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($"\t Upgrade Crit. Chance: {(hero.CritChance + 1)} Coin: -{cost.costUpgradeCritChance} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Crit. Chance: {(hero.CritChance + 1)} Coin: -{cost.costUpgradeCritChance} \v");
                    }
                }

                if (hero.BreakthroughArmor == 5)
                {
                    if (choice == 2)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($"\t Upgrade Breakthrough Armor: MAX \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Breakthrough Armor: MAX \v");
                    }
                }
                else
                {
                    if (choice == 2)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($"\t Breakthrough Armor: {hero.BreakthroughArmor + 1} Coin: -{cost.costUpgradeBreakthroughArmor} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Breakthrough Armor: {hero.BreakthroughArmor + 1} Coin: -{cost.costUpgradeBreakthroughArmor} \v");
                    }
                }

                if (hero.armorClass == 15)
                {
                    if (choice == 3)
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
                    if (choice == 3)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($"\t Upgrade Armor class: {hero.armorClass + 1} Coin: -{ cost.costUpgradeArmorClass} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Armor class: {hero.armorClass + 1} Coin: -{cost.costUpgradeArmorClass} \v");
                    }
                }

                if (hero.HPmax == 50)
                {
                    if (choice == 4)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($"\t Upgrade HP max: MAX \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade HP max: MAX \v");
                    }
                }
                else
                {
                    if (choice == 4)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($"\t Upgrade HP max: {hero.HPmax + 5} Coin: -{cost.costUpgradeHPmax} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade HP max: {hero.HPmax + 5} Coin: -{cost.costUpgradeHPmax} \v");
                    }
                }

                if (hero.HP == hero.HPmax)
                {
                    if (choice == 5)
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
                    if (choice == 5)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($"\t Heal potion: +2-8 + 2 HP Coin: -{cost.costHealPotion} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Heal potion: +2-8 + 2 HP Coin: -{cost.costHealPotion} \v");
                    }
                }

                if (hero.BadLuck == 5)
                {
                    if (choice == 6)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($"\t Upgrade Bad Luck: MAX \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Bad Luck: MAX \v");
                    }
                }
                else
                {
                    if (choice == 6)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($"\t Upgrade Bad Luck: {hero.BadLuck + 1} Coin: -{cost.costUpgradeBadLuck} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Bad Luck: {hero.BadLuck + 1} Coin: -{cost.costUpgradeBadLuck} \v");
                    }
                }

                if (hero.FailChance == 0)
                {
                    if (choice == 7)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($"\t Upgrade Fail Chance: MAX \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Fail Chance: MAX \v");
                    }
                }
                else
                {
                    if (choice == 7)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($"\t Upgrade Fail Chance: {hero.FailChance - 2} Coin: -{cost.costUpgradeFailChance} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Fail Chance: {hero.FailChance - 2} Coin: -{cost.costUpgradeFailChance} \v");
                    }
                }

                if (choice == 8)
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
                        if (choice < 8)
                            choice++;
                        break;
                    case ConsoleKey.Enter:
                        switch (choice)
                        {
                            case 0:
                                if (hero.EXP >= cost.costUpgradeDamage)
                                {
                                    hero.EXP -= cost.costUpgradeDamage;
                                    hero.highDamage += 2;
                                    cost.costUpgradeDamage += 2;
                                }
                                break;
                            case 1:
                                if (hero.EXP >= cost.costUpgradeCritChance && hero.CritChance != 10)
                                {
                                    hero.EXP -= cost.costUpgradeCritChance;
                                    hero.CritChance += 1;
                                    cost.costUpgradeCritChance += 3;
                                }
                                break;
                            case 2:
                                if (hero.EXP >= cost.costUpgradeBreakthroughArmor && hero.BreakthroughArmor != 5)
                                {
                                    hero.EXP -= cost.costUpgradeBreakthroughArmor;
                                    hero.BreakthroughArmor++;
                                    cost.costUpgradeBreakthroughArmor += 2;
                                }
                                break;
                            case 3:
                                if (hero.EXP >= cost.costUpgradeArmorClass && hero.armorClass != 15)
                                {
                                    hero.EXP -= cost.costUpgradeArmorClass;
                                    hero.armorClass++;
                                    cost.costUpgradeArmorClass += 2; 
                                }
                                break;
                            case 4:
                                if (hero.EXP >= cost.costUpgradeHPmax && hero.HPmax != 50)
                                {
                                    hero.EXP -= cost.costUpgradeHPmax;
                                    hero.HPmax += 5;
                                    cost.costUpgradeHPmax += 2;
                                }
                                break;
                            case 5:
                                int heal = Random.Next(2, 9) + 2;
                                if (hero.EXP >= cost.costHealPotion && hero.HP <= (hero.HPmax - heal))
                                {
                                    hero.EXP -= cost.costHealPotion;
                                    hero.HP += heal;
                                }
                                else if (hero.EXP >= cost.costHealPotion && hero.HP != hero.HPmax)
                                {
                                    int remainder = hero.HPmax - hero.HP;
                                    hero.EXP -= cost.costHealPotion; 
                                    hero.HP += remainder;
                                }
                                break;
                            case 6:
                                if (hero.EXP >= cost.costUpgradeBadLuck && hero.BadLuck != 5)
                                {
                                    hero.EXP -= cost.costUpgradeBadLuck;
                                    hero.BadLuck += 1;
                                    cost.costUpgradeBadLuck += 5;
                                }
                                break;
                            case 7:
                                if (hero.EXP >= cost.costUpgradeFailChance && hero.FailChance != 0)
                                {
                                    hero.EXP -= cost.costUpgradeFailChance;
                                    hero.FailChance -= 2;
                                    cost.costUpgradeFailChance += 5;
                                }
                                break;
                            case 8:
                                return;

                        }
                        break;

                }

            }
        }
    }
}
