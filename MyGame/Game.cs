using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace MyGame
{
    internal class Game
    {

        readonly static Random Random = new Random();

        static List<int> GetMobIsVisibleList(Hero hero)
        {
            List<int> MobIsVisible = new List<int>();

            for (int i = hero.y - 5; i <= hero.y + 5; i++)
            {

                for (int j = hero.x - 5; j <= hero.x + 5; j++)
                {
                    for (int k = 0; k < Mob.listSkin.Length; k++)
                    {
                        if (MapTool.World[i, j] == Mob.listSkin[k])
                            for (int l = 0; l < Mob.listOfCurentMobs.Count; l++)
                            {
                                if (Mob.listOfCurentMobs[l].y == i && Mob.listOfCurentMobs[l].x == j)
                                {
                                    MobIsVisible.Add(l);

                                }
                            }
                    }

                }

            }
            return MobIsVisible;
        }

        //Отрисовка HUD
        static void HUD(in Hero hero, in ConsoleKey key)
        {
            List<int> mobIsVisible = GetMobIsVisibleList(hero);
            if (mobIsVisible.Count == 0)
                mobIsVisible.Add(0);
            //Отрисовка HUD с включенным дебаг модом
            if (Program.debugingMode)
            {
                Console.WriteLine($"  Hero \t\t\t\t  {Mob.listOfCurentMobs[mobIsVisible[0]].Name} \v");
                Console.WriteLine($" HP: {hero.HP}\t\t\t\t HP: {Mob.listOfCurentMobs[mobIsVisible[0]].HP}");
                Console.WriteLine($" MAX HP: {hero.HPmax}");
                Console.WriteLine($" Damage: {hero.lowDamage}-{hero.highDamage} \t\t\t Damage: {Mob.listOfCurentMobs[mobIsVisible[0]].lowDamage}-{Mob.listOfCurentMobs[mobIsVisible[0]].highDamage} ");
                Console.WriteLine($" Armor class: {hero.armorClass} \t\t Armor class: {Mob.listOfCurentMobs[mobIsVisible[0]].armorClass}");
                Console.WriteLine($" Skin: {hero.skin} \t\t\t Skin: {Mob.listOfCurentMobs[mobIsVisible[0]].skin}");
                Console.WriteLine($" Position Y: {hero.y} X: {hero.x}  \t\t Positio Y: {Mob.listOfCurentMobs[mobIsVisible[0]].y} X: {Mob.listOfCurentMobs[mobIsVisible[0]].x} \v");
                Console.WriteLine($" Coin: {hero.EXP}");
                Console.WriteLine($" Kills: {GameManager.killMob}");
                Console.WriteLine($" Your chance of harming yourself : {hero.FailChance}%");
                Console.WriteLine($" Enemy's chance of harming themself : {hero.BadLuck * 5}%");
                Console.WriteLine($" Your d20: {GameManager.yourd20} \t\t\t Enemy d20: {GameManager.enemyd20}");
                Console.WriteLine($" Your damage: {GameManager.yourdamage} \t\t Enemy damage: {GameManager.enemydamage}");
                Console.Write("Trophies: ");
                Console.Write(GameStats.Trophy[0] ? "V " : "_ ");
                Console.Write(GameStats.Trophy[1] ? "H " : "_ ");
                Console.Write(GameStats.Trophy[2] ? "D " : "_ ");
                Console.WriteLine(GameStats.Trophy[3] ? "M" : "_");
                Console.WriteLine($"Your blessing: {Blessing.GetBlessing(GameStats.CurrentBlessing.Value).Name}");
            }
            //Отрисовка HUD с выключенным дебаг модом
            else
            {
                Console.WriteLine($"  Hero");
                Console.WriteLine($" HP: {hero.HP}");
                Console.WriteLine($" Your d20: {GameStats.yourd20} \t\t\t Enemy d20: {GameStats.enemyd20}");
                Console.WriteLine($" Your damage: {GameStats.yourdamage} \t\t Enemy damage: {GameStats.enemydamage}");
                Console.WriteLine($"Your blessing: {Blessing.GetBlessing(GameStats.CurrentBlessing.Value).Name}");
            }
        }
        public static void Control(ConsoleKey key, Hero hero)
        {
            if (key == KeyBinds.Up)
            {
                hero.Move(hero.x, hero.y - 1, hero);
            }
            else if (key == KeyBinds.Down)
            {
                hero.Move(hero.x, hero.y + 1, hero);
            }
            else if (key == KeyBinds.Left)
            {
                hero.Move(hero.x - 1, hero.y, hero);
            }
            else if (key == KeyBinds.Right)
            {
                hero.Move(hero.x + 1, hero.y, hero);
            }
            else if (key == KeyBinds.Attack)
            {
                Hero.FightMob(hero);
            }
            else if (key == KeyBinds.Stealth)
            {
                hero.Stealth(hero);
            }
            else if (key == KeyBinds.Pause)
            {
                GameMenu.Menu(hero);
            }

            Mob.RoundMob(hero);
        }
        public static void GameRun() // ОСНОВНОЙ РАБОЧИЙ КОД, ОТВЕЧАЮЩИЙ ЗА ХОД ИГРЫ
        {
            GameStats.ResetGameStats();
            Cost.ResetCost();
            Hero hero = Hero.list[0];
            GameStats.CurrentBlessing = BlessingScreen.ShowBlessingSelection();
            Console.Clear();
            Blessing blessing = Blessing.GetBlessing(GameStats.CurrentBlessing.Value);
            Console.WriteLine($"\v\v\tBlessing chosen: {blessing.Name}");
            Console.WriteLine($"\t{blessing.DetailedDescription}");
            Console.WriteLine("\n\tPress any key to continue...");
            Console.ReadKey();
            BlessingLogic.BlessingDebuff(hero);
            char[,] BaseWorld = new char[38, 58];
            char[,] BossWorld = new char[18, 38];
            MapTool.World = BaseWorld;
            MapTool.WorldBase(hero);

            StartShop.CreatePerson(hero);

            BlessingLogic.DEDebuff(hero);

            ConsoleKey key = ConsoleKey.Enter;
            while (true)
            {
                while (true)
                {
                    if (Mob.listOfCurentMobs.Count == 0)
                        break;
                    if (hero.HP <= 0)
                    {
                        //  Проверка ложного бессмертия перед смертью
                        if (BlessingLogic.OnDeathPrevention(hero))
                        {
                            break;
                        }
                        Mob.listOfCurentMobs.Clear();
                        break;
                    }
                    if (GameManager.win)
                        break;

                    Console.Clear();
                    MapTool.PrintWorld(hero.x, hero.y);
                    //MapTool.WriteArray();
                    Console.WriteLine();
                    HUD(hero, key);
                    hero.isCritical = false;
                    BattleLog.ShowRoundBattleLog();
                    key = Console.ReadKey().Key;
                    Control(key, hero);
                }
                if (hero.HP > 0 && !GameStats.win)
                {
                    BlessingLogic.OnRoundEnd(hero);
                }

                hero.Money += Random.Next(4 - GameStats.killBoss, 8 - GameStats.killBoss);

                if (GameStats.killMob / 40 > GameStats.killBoss)
                {
                    GameStats.isBossFight = true;
                }
                else if (GameStats.isBossFight && GameStats.killMob / 40 <= GameStats.killBoss)
                {
                    GameStats.isBossFight = false;
                }
                if (hero.HP <= 0)

                    break;
                
                if (GameManager.win)
                    break;
                if (GameStats.isBossFight == true)
                {
                    MapTool.World = BossWorld;
                    MapTool.WorldBaseBoss(hero);
                }
                else
                {
                    MapTool.World = BaseWorld;
                    MapTool.WorldBase(hero);
                }
            }
            bool victory = GameStats.win;

            if (!victory)
            {
                Stats.death++;
            }
            hero.Reset();
        }
    }
}
