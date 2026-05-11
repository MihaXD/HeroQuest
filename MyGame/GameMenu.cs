using System;

namespace MyGame
{
    internal class GameMenu
    {
        public static void Menu(Hero hero)
        {
            byte choice = 0;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\v\v\t\t Pause \v");
                Console.WriteLine($"\t Total kills: {GameStats.killMob} \v");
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

                if (Program.debugingMode)
                {

                    if (choice == 2)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine("\t God Menu \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine("\t God Menu \v");
                    }
                }
                var key = Console.ReadKey().Key;

                if (key == KeyBinds.Up)
                {
                    if (choice > 0)
                        choice--;
                }

                else if (key == KeyBinds.Down)
                {
                    switch (Program.debugingMode)
                    {
                        case false:
                            if (choice < 1)
                                choice++;
                            break;

                        case true:
                            if (choice < 2)
                                choice++;
                            break;
                    }
                }

                else if (key == KeyBinds.Ok)
                {
                    switch (choice)
                    {
                        case 0:
                            Upgrade(hero);
                            break;
                        case 1:

                            return;
                        case 2:
                            GodMenu.Menu(hero);
                            break;

                    }
                }
            }
        }

        static void Upgrade(Hero hero)
        {
            byte choice = 0;
            Random Random = new Random();
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\v\v\t\t Upgrade \v");
                Console.WriteLine($"\v\t Coin = {hero.Money} \v");
                if (choice == 0)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"\t Upgrade damage: {hero.highDamage + 2} Coin: -{Cost.UpgradeDamage} \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"\t Upgrade damage: {hero.highDamage + 2} Coin: -{Cost.UpgradeDamage} \v");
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
                        Console.WriteLine($"\t Upgrade Crit. Chance: {(hero.CritChance + 1)} Coin: -{Cost.UpgradeCritChance} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Crit. Chance: {(hero.CritChance + 1)} Coin: -{Cost.UpgradeCritChance} \v");
                    }
                }

                if (hero.BreakthroughArmor == 7)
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

                if (hero.armorClass == 16)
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

                if (hero.HPmax >= 80)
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

                if (hero.HP >= hero.HPmax)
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
                        Console.WriteLine($"\t Heal potion: +2-8 + 2 HP Coin: -{Cost.HealPotion} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Heal potion: +2-8 + 2 HP Coin: -{Cost.HealPotion} \v");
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
                        Console.WriteLine($"\t Upgrade Bad Luck: {hero.BadLuck + 1} Coin: -{Cost.UpgradeBadLuck} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Bad Luck: {hero.BadLuck + 1} Coin: -{Cost.UpgradeBadLuck} \v");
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
                        Console.WriteLine($"\t Upgrade Fail Chance: {hero.FailChance - 2} Coin: -{Cost.UpgradeFailChance} \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"\t Upgrade Fail Chance: {hero.FailChance - 2} Coin: -{Cost.UpgradeFailChance} \v");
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

                if (key == KeyBinds.Up)
                {
                    if (choice > 0)
                        choice--;
                }

                else if (key == KeyBinds.Down)
                {
                    if (choice < 8)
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
                                hero.highDamage += 2;
                                Cost.UpgradeDamage += 2;
                            }
                            break;
                        case 1:
                            if (hero.Money >= Cost.UpgradeCritChance && hero.CritChance != 10)
                            {
                                hero.Money -= Cost.UpgradeCritChance;
                                hero.CritChance += 1;
                                Cost.UpgradeCritChance += 3;
                            }
                            break;
                        case 2:
                            if (hero.Money >= Cost.UpgradeBreakthroughArmor && hero.BreakthroughArmor != 7)
                            {
                                hero.Money -= Cost.UpgradeBreakthroughArmor;
                                hero.BreakthroughArmor++;
                                Cost.UpgradeBreakthroughArmor += 2;
                            }
                            break;
                        case 3:
                            if (hero.Money >= Cost.UpgradeArmorClass && hero.armorClass != 16)
                            {
                                hero.Money -= Cost.UpgradeArmorClass;
                                hero.armorClass++;
                                Cost.UpgradeArmorClass += 2;
                            }
                            break;
                        case 4:
                            if (hero.Money >= Cost.UpgradeHPmax && hero.HPmax <= 80)
                            {
                                hero.Money -= Cost.UpgradeHPmax;
                                hero.HPmax += 5;
                                Cost.UpgradeHPmax += 2;
                            }
                            break;
                        case 5:
                            int heal = Random.Next(2, 9) + 2;
                            if (hero.Money >= Cost.HealPotion && hero.HP <= (hero.HPmax - heal))
                            {
                                hero.Money -= Cost.HealPotion;
                                BlessingLogic.SOLDebuff();
                                hero.HP += heal;
                            }
                            else if (hero.Money >= Cost.HealPotion && hero.HP != hero.HPmax)
                            {
                                int remainder = hero.HPmax - hero.HP;
                                hero.Money -= Cost.HealPotion;
                                hero.HP += remainder;
                            }
                            break;
                        case 6:
                            if (hero.Money >= Cost.UpgradeBadLuck && hero.BadLuck != 5)
                            {
                                hero.Money -= Cost.UpgradeBadLuck;
                                hero.BadLuck += 1;
                                Cost.UpgradeBadLuck += 5;
                            }
                            break;
                        case 7:
                            if (hero.Money >= Cost.UpgradeFailChance && hero.FailChance != 0)
                            {
                                hero.Money -= Cost.UpgradeFailChance;
                                hero.FailChance -= 2;
                                Cost.UpgradeFailChance += 5;
                            }
                            break;
                        case 8:
                            return;

                    }
                }


            }
        }
    }
}
