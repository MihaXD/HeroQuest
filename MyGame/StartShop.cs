using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyGame
{
    internal class StartShop
    {
        public static void CreatePerson(Person hero, Cost cost)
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
                    Console.WriteLine($"\t Upgrade damage: {hero.highDamage + 1} Coin: -{cost.costUpgradeDamage} \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"\t Upgrade damage: {hero.highDamage + 1} Coin: -{cost.costUpgradeDamage} \v");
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
                        Console.WriteLine($"\t Upgrade Crit. Chance: {(hero.CritChance + 1)} Coin: -{cost.costUpgradeCritChance} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Crit. Chance: {(hero.CritChance + 1)} Coin: -{cost.costUpgradeCritChance} \v");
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
                        Console.WriteLine($"\t Breakthrough Armor: {hero.BreakthroughArmor + 1} Coin: -{cost.costUpgradeBreakthroughArmor} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Breakthrough Armor: {hero.BreakthroughArmor + 1} Coin: -{cost.costUpgradeBreakthroughArmor} \v");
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
                        Console.WriteLine($"\t Upgrade Armor class: {hero.armorClass + 1} Coin: -{cost.costUpgradeArmorClass} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Armor class: {hero.armorClass + 1} Coin: -{cost.costUpgradeArmorClass} \v");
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
                        Console.WriteLine($"\t Upgrade HP max: {hero.HPmax + 5} Coin: -{cost.costUpgradeHPmax} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade HP max: {hero.HPmax + 5} Coin: -{cost.costUpgradeHPmax} \v");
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
                        Console.WriteLine($"\t Upgrade Bad Luck: {hero.BadLuck + 1} Coin: -{cost.costUpgradeBadLuck} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Bad Luck: {hero.BadLuck + 1} Coin: -{cost.costUpgradeBadLuck} \v");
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
                        Console.WriteLine($"\t Upgrade Fail Chance: {hero.FailChance - 1} Coin: -{cost.costUpgradeFailChance} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Fail Chance: {hero.FailChance - 1} Coin: -{cost.costUpgradeFailChance} \v");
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
                                if (hero.EXP >= cost.costUpgradeDamage)
                                {
                                    hero.EXP -= cost.costUpgradeDamage;
                                    hero.highDamage++;
                                    cost.costUpgradeDamage += 2;
                                }
                                break;
                            case 1:
                                if (hero.EXP >= cost.costUpgradeCritChance && hero.CritChance != 7)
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
                                    hero.HP = hero.HPmax;
                                    cost.costUpgradeHPmax += 2;
                                }
                                break;
                            case 5: // Bad Luck upgrade
                                if (hero.EXP >= cost.costUpgradeBadLuck && hero.BadLuck != 5)
                                {
                                    hero.EXP -= cost.costUpgradeBadLuck;
                                    hero.BadLuck += 1;
                                    cost.costUpgradeBadLuck += 5;
                                }
                                break;
                            case 6: // Fail Chance upgrade
                                if (hero.EXP >= cost.costUpgradeFailChance && hero.FailChance != 0)
                                {
                                    hero.EXP -= cost.costUpgradeFailChance;
                                    hero.FailChance -= 1;
                                    cost.costUpgradeFailChance += 5;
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