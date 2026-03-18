using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyGame
{
    internal class StartShop
    {
        public static void CreatePerson(Person hero)
        {
            byte choice = 0;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\v\v\t\t Create your person \v");
                Console.WriteLine($"\v\t Coin = {hero.EXP} \v");

                // Damage upgrade (0)
                if (choice == 0)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"\t Upgrade damage: {hero.highDamage + 1} Coin: -{Cost.costUpgradeDamage} \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"\t Upgrade damage: {hero.highDamage + 1} Coin: -{Cost.costUpgradeDamage} \v");
                }

                // Crit Chance upgrade (1)
                if (hero.CritChance == 7)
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
                        Console.WriteLine($"\t Upgrade Crit. Chance: {(hero.CritChance + 1)} Coin: -{Cost.costUpgradeCritChance} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Crit. Chance: {(hero.CritChance + 1)} Coin: -{Cost.costUpgradeCritChance} \v");
                    }
                }

                // Breakthrough Armor upgrade (2)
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
                        Console.WriteLine($"\t Breakthrough Armor: {hero.BreakthroughArmor + 1} Coin: -{Cost.costUpgradeBreakthroughArmor} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Breakthrough Armor: {hero.BreakthroughArmor + 1} Coin: -{Cost.costUpgradeBreakthroughArmor} \v");
                    }
                }

                // Armor Class upgrade (3)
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
                        Console.WriteLine($"\t Upgrade Armor class: {hero.armorClass + 1} Coin: -{Cost.costUpgradeArmorClass} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Armor class: {hero.armorClass + 1} Coin: -{Cost.costUpgradeArmorClass} \v");
                    }
                }

                // HP max upgrade (4)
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
                        Console.WriteLine($"\t Upgrade HP max: {hero.HPmax + 5} Coin: -{Cost.costUpgradeHPmax} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade HP max: {hero.HPmax + 5} Coin: -{Cost.costUpgradeHPmax} \v");
                    }
                }

                // Bad Luck upgrade (5)
                if (hero.BadLuck == 5)
                {
                    if (choice == 5)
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
                    if (choice == 5)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($"\t Upgrade Bad Luck: {hero.BadLuck + 1} Coin: -{Cost.costUpgradeBadLuck} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Bad Luck: {hero.BadLuck + 1} Coin: -{Cost.costUpgradeBadLuck} \v");
                    }
                }

                // ✅ NEW: Fail Chance upgrade (6)
                if (hero.FailChance == 0)
                {
                    if (choice == 6)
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
                    if (choice == 6)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($"\t Upgrade Fail Chance: {hero.FailChance - 2} Coin: -{Cost.costUpgradeFailChance} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Fail Chance: {hero.FailChance - 2} Coin: -{Cost.costUpgradeFailChance} \v");
                    }
                }

                // Start button (7)
                if (choice == 7)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine("\t Start \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("\t Start \v");
                }

                var key = Console.ReadKey().Key;
                switch (key)
                {
                    case ConsoleKey.W:
                        if (choice > 0)
                            choice--;
                        break;
                    case ConsoleKey.S:
                        if (choice < 7)  // теперь максимум 7 (0–7)
                            choice++;
                        break;
                    case ConsoleKey.Enter:
                        switch (choice)
                        {
                            case 0:
                                if (hero.EXP >= Cost.costUpgradeDamage)
                                {
                                    hero.EXP -= Cost.costUpgradeDamage;
                                    hero.highDamage++;
                                    Cost.costUpgradeDamage += 2;
                                }
                                break;
                            case 1:
                                if (hero.EXP >= Cost.costUpgradeCritChance && hero.CritChance != 7)
                                {
                                    hero.EXP -= Cost.costUpgradeCritChance;
                                    hero.CritChance += 1;
                                    Cost.costUpgradeCritChance += 3;
                                }
                                break;
                            case 2:
                                if (hero.EXP >= Cost.costUpgradeBreakthroughArmor && hero.BreakthroughArmor != 5)
                                {
                                    hero.EXP -= Cost.costUpgradeBreakthroughArmor;
                                    hero.BreakthroughArmor++;
                                    Cost.costUpgradeBreakthroughArmor += 2;
                                }
                                break;
                            case 3:
                                if (hero.EXP >= Cost.costUpgradeArmorClass && hero.armorClass != 15)
                                {
                                    hero.EXP -= Cost.costUpgradeArmorClass;
                                    hero.armorClass++;
                                    Cost.costUpgradeArmorClass += 2;
                                }
                                break;
                            case 4:
                                if (hero.EXP >= Cost.costUpgradeHPmax && hero.HPmax != 50)
                                {
                                    hero.EXP -= Cost.costUpgradeHPmax;
                                    hero.HPmax += 5;
                                    hero.HP = hero.HPmax;
                                    Cost.costUpgradeHPmax += 2;
                                }
                                break;
                            case 5: // Bad Luck upgrade
                                if (hero.EXP >= Cost.costUpgradeBadLuck && hero.BadLuck != 5)
                                {
                                    hero.EXP -= Cost.costUpgradeBadLuck;
                                    hero.BadLuck += 1;
                                    Cost.costUpgradeBadLuck += 5;
                                }
                                break;
                            case 6: // Fail Chance upgrade
                                if (hero.EXP >= Cost.costUpgradeFailChance && hero.FailChance != 0)
                                {
                                    hero.EXP -= Cost.costUpgradeFailChance;
                                    hero.FailChance -= 2;
                                    Cost.costUpgradeFailChance += 5;
                                }
                                break;
                            case 7: // Start
                                return;
                        }
                        break;
                }
            }
        }
    }
}