using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyGame
{
    internal class StartShop : UI
    {
        public static void CreatePerson(Hero hero)
        {
            byte choice = 0;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\v\v\t\t Create your person \v");
                Console.WriteLine($"\v\t Coin = {hero.Money} \v");

                // Damage upgrade (0)
                if (choice == 0)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"\t Upgrade damage: {hero.highDamage + 1} Coin: -{Cost.UpgradeDamage} \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"\t Upgrade damage: {hero.highDamage + 1} Coin: -{Cost.UpgradeDamage} \v");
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
                        Console.WriteLine($"\t Upgrade Crit. Chance: {(hero.CritChance + 1)} Coin: -{Cost.UpgradeCritChance} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Crit. Chance: {(hero.CritChance + 1)} Coin: -{Cost.UpgradeCritChance} \v");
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
                        Console.WriteLine($"\t Breakthrough Armor: {hero.BreakthroughArmor + 1} Coin: -{Cost.UpgradeBreakthroughArmor} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Breakthrough Armor: {hero.BreakthroughArmor + 1} Coin: -{Cost.UpgradeBreakthroughArmor} \v");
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
                        Console.WriteLine($"\t Upgrade Armor class: {hero.armorClass + 1} Coin: -{Cost.UpgradeArmorClass} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Armor class: {hero.armorClass + 1} Coin: -{Cost.UpgradeArmorClass} \v");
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
                        Console.WriteLine($"\t Upgrade HP max: {hero.HPmax + 5} Coin: -{Cost.UpgradeHPmax} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade HP max: {hero.HPmax + 5} Coin: -{Cost.UpgradeHPmax} \v");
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
                        Console.WriteLine($"\t Upgrade Bad Luck: {hero.BadLuck + 1} Coin: -{Cost.UpgradeBadLuck} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Bad Luck: {hero.BadLuck + 1} Coin: -{Cost.UpgradeBadLuck} \v");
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
                        Console.WriteLine($"\t Upgrade Fail Chance: {hero.FailChance - 2} Coin: -{Cost.UpgradeFailChance} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Fail Chance: {hero.FailChance - 2} Coin: -{Cost.UpgradeFailChance} \v");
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
                

                if (key == KeyBinds.Up)
                {
                    if (choice > 0)
                        choice--;
                }

                else if (key == KeyBinds.Down)
                {
                    if (choice < 7)
                        choice++;
                }

                else if (key == KeyBinds.Ok)
                {
                    switch (choice)
                    {
                        case 0:
                            if (hero.Money >= Cost.UpgradeDamage)
                            {
                                hero.Money -= Cost.UpgradeDamage;
                                hero.highDamage++;
                                Cost.UpgradeDamage += 2;
                            }
                            break;
                        case 1:
                            if (hero.Money >= Cost.UpgradeCritChance && hero.CritChance != 7)
                            {
                                hero.Money -= Cost.UpgradeCritChance;
                                hero.CritChance += 1;
                                Cost.UpgradeCritChance += 3;
                            }
                            break;
                        case 2:
                            if (hero.Money >= Cost.UpgradeBreakthroughArmor && hero.BreakthroughArmor != 5)
                            {
                                hero.Money -= Cost.UpgradeBreakthroughArmor;
                                hero.BreakthroughArmor++;
                                Cost.UpgradeBreakthroughArmor += 2;
                            }
                            break;
                        case 3:
                            if (hero.Money >= Cost.UpgradeArmorClass && hero.armorClass != 15)
                            {
                                hero.Money -= Cost.UpgradeArmorClass;
                                hero.armorClass++;
                                Cost.UpgradeArmorClass += 2;
                            }
                            break;
                        case 4:
                            if (hero.Money >= Cost.UpgradeHPmax && hero.HPmax != 50)
                            {
                                hero.Money -= Cost.UpgradeHPmax;
                                hero.HPmax += 5;
                                hero.HP = hero.HPmax;
                                Cost.UpgradeHPmax += 2;
                            }
                            break;
                        case 5: // Bad Luck upgrade
                            if (hero.Money >= Cost.UpgradeBadLuck && hero.BadLuck != 5)
                            {
                                hero.Money -= Cost.UpgradeBadLuck;
                                hero.BadLuck += 1;
                                Cost.UpgradeBadLuck += 5;
                            }
                            break;
                        case 6: // Fail Chance upgrade
                            if (hero.Money >= Cost.UpgradeFailChance && hero.FailChance != 0)
                            {
                                hero.Money -= Cost.UpgradeFailChance;
                                hero.FailChance -= 2;
                                Cost.UpgradeFailChance += 5;
                            }
                            break;
                        case 7: // Start
                            return;
                    }
                
                }



            }
        }
    }
}