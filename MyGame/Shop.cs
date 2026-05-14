using System;

namespace MyGame
{
    internal class Shop : UI
    {
        public static void Menu(Hero hero)
        {
            byte choice = 0;
            while (true)
            {
                Console.Clear();

                Label("Pause");

                PrintStats("Total kills", GameStats.killMob);

                Button(0, choice, "Upgrade");

                Button(1, choice, "BattleLog");

                Button(2, choice, "Back");

                if (Program.debugingMode)
                {
                    Button(3, choice, "God Menu");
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
                            if (choice < 2)
                                choice++;
                            break;

                        case true:
                            if (choice < 3)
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
                            BattleLog.ShowAllBattleLog();
                            break;
                        case 2:

                            return;
                        case 3:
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

                Label("Upgrade");

                PrintStats("Coin", hero.Money);

                Button(0,choice, $"Upgrade damage: {hero.highDamage + 2} Coin: -{Cost.UpgradeDamage}");

                ButtonShopProductMAX(1, choice, "Upgrade Crit. Chance", $"{(hero.CritChance + 1)} Coin: -{Cost.UpgradeCritChance}", hero.CritChance == 10);

                ButtonShopProductMAX(2, choice, "Upgrade Breakthrough Armor", $"{hero.BreakthroughArmor + 1} Coin: -{Cost.UpgradeBreakthroughArmor}", hero.BreakthroughArmor == 7);

                ButtonShopProductMAX(3, choice, "Upgrade Armor class", $"{hero.armorClass + 1} Coin: -{Cost.UpgradeArmorClass}", hero.armorClass == 17);

                ButtonShopProductMAX(4, choice, "Upgrade HP max", $"{Math.Min (hero.HPmax + 5, 80)} Coin: -{Cost.UpgradeHPmax}", hero.HPmax >= 80);

                ButtonShopProductMAX(5, choice, "Heal potion", $"+2-8 + 2 HP Coin: -{Cost.HealPotion}", hero.HP == hero.HPmax);

                ButtonShopProductMAX(6, choice, "Upgrade Bad Luck", $"{hero.BadLuck + 1} Coin: -{Cost.UpgradeBadLuck}", hero.BadLuck == 5);

                ButtonShopProductMAX(7, choice, "Upgrade Fail Chance", $"{hero.FailChance - 2} Coin: -{Cost.UpgradeFailChance}", hero.FailChance == 0);

                Button(8, choice, "Back");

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
                            if (hero.Money >= Cost.UpgradeArmorClass && hero.armorClass != 17)
                            {
                                hero.Money -= Cost.UpgradeArmorClass;
                                hero.armorClass++;
                                Cost.UpgradeArmorClass += 2;
                            }
                            break;
                        case 4:
                            if (hero.Money >= Cost.UpgradeHPmax && hero.HPmax < 80)
                            {
                                hero.Money -= Cost.UpgradeHPmax;
                                hero.HPmax = Math.Min (hero.HPmax + 5, 80);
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
