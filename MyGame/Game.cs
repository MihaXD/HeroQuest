using System;
using System.Collections;
using System.Collections.Generic;

namespace MyGame
{
    internal class Game
    {

        static Random Random = new Random();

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
                            for (int l = 0; l < Mob.list.Count; l++)
                            {
                                if (Mob.list[l].y == i && Mob.list[l].x == j)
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
                Console.WriteLine($"  Hero \t\t\t\t  {Mob.list[mobIsVisible[0]].Name} \v");
                Console.WriteLine($" HP: {hero.HP}\t\t\t\t HP: {Mob.list[mobIsVisible[0]].HP}");
                Console.WriteLine($" MAX HP: {hero.HPmax}");
                Console.WriteLine($" Damage: {hero.lowDamage}-{hero.highDamage} \t\t\t Damage: {Mob.list[mobIsVisible[0]].lowDamage}-{Mob.list[mobIsVisible[0]].highDamage} ");
                Console.WriteLine($" Armor class: {hero.armorClass} \t\t Armor class: {Mob.list[mobIsVisible[0]].armorClass}");
                Console.WriteLine($" Skin: {hero.skin} \t\t\t Skin: {Mob.list[mobIsVisible[0]].skin}");
                Console.WriteLine($" Position Y: {hero.y} X: {hero.x}  \t\t Positio Y: {Mob.list[mobIsVisible[0]].y} X: {Mob.list[mobIsVisible[0]].x} \v");
                Console.WriteLine($" Coin: {hero.EXP}");
                Console.WriteLine($" Kills: {GameStats.killMob}");
                Console.WriteLine($" Your chance of harming yourself : {hero.FailChance}%");
                Console.WriteLine($" Enemy's chance of harming themself : {hero.BadLuck * 5}%");
                Console.WriteLine($" Your d20: {GameStats.yourd20} \t\t\t Enemy d20: {GameStats.enemyd20}");
                Console.WriteLine($" Your damage: {GameStats.yourdamage} \t\t Enemy damage: {GameStats.enemydamage}");
                Console.Write("Trophies: ");
                Console.Write(GameStats.Trophy[0] ? "V " : "_ ");
                Console.Write(GameStats.Trophy[1] ? "H " : "_ ");
                Console.Write(GameStats.Trophy[2] ? "D " : "_ ");
                Console.Write(GameStats.Trophy[3] ? "M" : "_");
                Console.WriteLine();
                Console.WriteLine($" Last key: {key}");
            }
            //Отрисовка HUD с выключенным дебаг модом
            else
            {
                Console.WriteLine($"  Hero\t\t  {Mob.list[mobIsVisible[0]].Name} \v");
                Console.WriteLine($" HP: {hero.HP}\t\t HP: {Mob.list[mobIsVisible[0]].HP}");
                Console.WriteLine($" Damage: {hero.lowDamage}-{hero.highDamage}");
                Console.WriteLine($" Armor class: {hero.armorClass}");
                Console.WriteLine($" Coin: {hero.EXP}");
                Console.WriteLine($" Kills: {GameStats.killMob}");
            }
        }

        public static void GameRun()
        {

            PersonList list = new PersonList();

            GameStats.ResetGameStats();

            Cost.ResetCost();

            Hero hero = list.hero;

            MapTool.WorldBase(hero);

            StartShop.CreatePerson(hero);

            ConsoleKey key = ConsoleKey.Enter;
            while (true)
            {
                while (true)
                {


                    if (Mob.list.Count == 0)
                        break;
                    if (hero.HP <= 0)
                    {
                        Mob.list.Clear();
                        break;
                    }
                    if (GameStats.win)
                        break;

                    Console.Clear();
                    MapTool.PrintWorld(hero.x, hero.y);
                    //MapTool.WriteArray();
                    Console.WriteLine();
                    HUD(hero, key);
                    key = Console.ReadKey().Key;


                    if (key == KeyBinds.Up)
                    {
                        hero.Move(hero.x, hero.y - 1);
                        if (hero.skin != 'H')
                        {
                            if (Random.Next(1, 21) < hero.FailChance)
                            {
                                hero.skin = 'H';
                                MapTool.World[hero.y, hero.x] = hero.skin;
                            }
                        }
                    }
                    else if (key == KeyBinds.Down)
                    {
                        hero.Move(hero.x, hero.y + 1);
                        if (hero.skin != 'H')
                        {
                            if (Random.Next(1, 21) < hero.FailChance)
                            {
                                hero.skin = 'H';
                                MapTool.World[hero.y, hero.x] = hero.skin;
                            }
                        }
                    }
                    else if (key == KeyBinds.Left)
                    {
                        hero.Move(hero.x - 1, hero.y);
                        if (hero.skin != 'H')
                        {
                            if (Random.Next(1, 21) < hero.FailChance)
                            {
                                hero.skin = 'H';
                                MapTool.World[hero.y, hero.x] = hero.skin;
                            }
                        }
                    }
                    else if (key == KeyBinds.Right)
                    {
                        hero.Move(hero.x + 1, hero.y);
                        if (hero.skin != 'H')
                        {
                            if (Random.Next(1, 21) < hero.FailChance)
                            {
                                hero.skin = 'H';
                                MapTool.World[hero.y, hero.x] = hero.skin;
                            }
                        }
                    }
                    else if (key == KeyBinds.Attack)
                    {
                        Hero.FightMob(hero);
                        if (hero.skin != 'H')
                        {
                            hero.skin = 'H';
                            MapTool.World[hero.y, hero.x] = hero.skin;
                        }
                    }
                    else if (key == KeyBinds.Stels)
                    {
                        hero.Stealth();
                    }
                    else if (key == KeyBinds.Pause)
                    {
                        GameMenu.Menu(hero);
                    }

                    Mob.RoundMob(hero);
                }
                if (hero.HP <= 0)
                    break;
                
                if (GameStats.win)
                    break;

                MapTool.WorldBase(hero);
            }


            bool victory = GameStats.win;  // Запоминаем, победили или нет

            if (!victory)  // Если не победили, значит умерли
            {
                Stats.death++;
            }

            // Сбор статистики убийств
            Stats.GetStats();
        }
    }
}
