using System;
using System.Collections.Generic;

namespace MyGame
{
    internal class Game
    {

        static Random Random = new Random();


        //Отрисовка HUD
        static void HUD(in Hero hero, in Mob mob, in ConsoleKey key)
        {
            //Отрисовка HUD с включенным дебаг модом
            if (Program.debugingMode)
            {
                Console.WriteLine($"  Hero \t\t\t\t  {mob.Name} \v");
                Console.WriteLine($" HP: {hero.HP}\t\t\t\t HP: {mob.HP}");
                Console.WriteLine($" MAX HP: {hero.HPmax}");
                Console.WriteLine($" Damage: {hero.lowDamage}-{hero.highDamage} \t\t\t Damage: {mob.lowDamage}-{mob.highDamage} ");
                Console.WriteLine($" Armor class: {hero.armorClass} \t\t Armor class: {mob.armorClass}");
                Console.WriteLine($" Skin: {hero.skin} \t\t\t Skin: {mob.skin}");
                Console.WriteLine($" Position Y: {hero.y} X: {hero.x}  \t\t Positio Y: {mob.y} X: {mob.y} \v");
                Console.WriteLine($" Coin: {hero.EXP}");
                Console.WriteLine($" Kills: {GameStats.killMob}");
                Console.WriteLine($" Your chance of harming yourself : {hero.FailChance}%");
                Console.WriteLine($" Enemy's chance of harming themself : {hero.BadLuck * 5}%");
                Console.WriteLine($" Your d20: {GameStats.yourd20} \t\t\t Enemy d20: {GameStats.enemyd20}");
                Console.WriteLine($" Your damage: {GameStats.yourdamage} \t\t Enemy damage: {GameStats.enemydamage}");
                Console.Write("Trophies: ");
                Console.Write(hero.Trophy[0] ? "V " : "_ ");
                Console.Write(hero.Trophy[1] ? "H " : "_ ");
                Console.Write(hero.Trophy[2] ? "D " : "_ ");
                Console.Write(hero.Trophy[3] ? "M" : "_");
                Console.WriteLine();
                Console.WriteLine($" Last key: {key}");
            }
            //Отрисовка HUD с выключенным дебаг модом
            else
            {
                Console.WriteLine($"  Hero\t\t  {mob.Name} \v");
                Console.WriteLine($" HP: {hero.HP}\t\t HP: {mob.HP}");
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
                

                if (Mob.list.Count == 0)
                    break;
                if (hero.HP <= 0)
                    break;
                if (GameStats.win)
                    break;

                Console.Clear();
                MapTool.PrintWorld(hero.x,hero.y);
                Console.WriteLine();
                HUD(hero, Mob.list[0], key);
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
