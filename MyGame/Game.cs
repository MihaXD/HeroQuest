using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace MyGame
{
    internal class Game
    {

       
        static Person SearchHero(in char[,] room, ref Person hero)
        {

            for (int i = 0; i < room.GetLength(0); i++)
            {
                for (int j = 0; j < room.GetLength(1); j++)
                {
                    if (room[i, j] == hero.skin)
                    {
                        hero.y = i;
                        hero.x = j;
                        return hero;
                    }
                }

            }
            return null;
        }

        static void VidRoom(char[,] room)
        {
            for (int y = 0; y < room.GetLength(0); y++)
            {
                if (y < 4)
                {
                    for (int x = 0; x < room.GetLength(1); x++)
                    {
                        room[y, x] = ' ';
                    }
                }
                if (y == 4)
                {
                    for (int x = 0; x < room.GetLength(1); x++)
                    {
                        if (x < 4)
                        {
                            room[y, x] = ' ';
                        }
                        if (x >= 4 && x <= room.GetLength(1) - 5)
                        {
                            room[y, x] = '#';
                        }
                        if (x > room.GetLength(1) - 5)
                        {
                            room[y, x] = ' ';
                        }
                    }
                }
                if (y > 4 && y < room.GetLength(0) - 4)
                {
                    for (int x = 0; x < room.GetLength(1); x++)
                    {
                        if (x < 4)
                        {
                            room[y, x] = ' ';
                        }
                        if (x == 4)
                        {
                            room[y, x] = '#';
                        }
                        if (x > 4 && x < room.GetLength(1) - 5)
                        {
                            room[y, x] = '_';
                        }
                        if (x == room.GetLength(1) - 5)
                        {
                            room[y, x] = '#';
                        }
                        if (x > room.GetLength(1) - 5)
                        {
                            room[y, x] = ' ';
                        }
                    }
                }
                if (y == room.GetLength(0) - 5)
                {
                    for (int x = 0; x < room.GetLength(1); x++)
                    {
                        if (x < 4)
                        {
                            room[y, x] = ' ';
                        }
                        if (x >= 4 && x <= room.GetLength(1) - 5)
                        {
                            room[y, x] = '#';
                        }
                        if (x > room.GetLength(1) - 5)
                        {
                            room[y, x] = ' ';
                        }
                    }
                }
                if (y > room.GetLength(0) - 5)
                {
                    for (int x = 0; x < room.GetLength(1); x++)
                    {
                        room[y, x] = ' ';
                    }
                }
            }

        }

        //Отрисовка карты в каждом кадре
        static void WriteArray(char[,] Array, int x, int y)
        {
            for (int i = y - 4; i <= y + 4; i++)
            {
                Console.Write("\t\t");
                for (int j = x - 4; j <= x + 4; j++)
                {
                    Console.Write(Array[i, j]);
                    Console.Write(" ");

                }
                Console.WriteLine();
            }
        }
        static void WriteArray(char[,] Array)
        {
            for (int i = 0; i < Array.GetLength(0); i++)
            {
                Console.Write("\t\t");
                for (int j = 0; j < Array.GetLength(1); j++)
                {
                    Console.Write(Array[i, j]);
                }
                Console.WriteLine();
            }
        }

        //Метод для того чтобы двигать модельку героя. Работает так же как у ИИ
        static void HeroMove(char[,] room, Person hero, int x, int y)
        {
            if (room[y, x] == '_')
            {
                room[y, x] = hero.skin;
                room[hero.y, hero.x] = '_';
                hero.x = x;
                hero.y = y;
            }
        }
        static void Stealth (Person hero, char[,] Room)
        {
            Random rand = new Random();
            if (hero.skin == 'H')
            {
                if (rand.Next (1,21) > hero.FailChance/2)
                    hero.skin = '0';
            }
            else
                hero.skin = 'H';
            Room[hero.y, hero.x] = hero.skin;
            return;
        }
        //Алгоритм битв
        static void FightMob(Person hero, List<Mob> mobs, char[,] room)
        {
            Random rand = new Random();
            //Сразу прокинул д20 чтобы каждый шаг цикла не считать его
            int d20 = rand.Next(1, 21);
            GameStats.yourd20 = d20;
            int HiddenCrit = 0;
            if (hero.skin == '0')
                HiddenCrit = 3;
            //Двойной цикл для сканирования территории атаки на предмет нахождения в ней врага
            int index = 0;
            bool isMob = false;
            for (int i = hero.y - hero.attackDistans; i <= hero.y + hero.attackDistans; i++)
            {
                for (int j = hero.x - hero.attackDistans; j <= hero.x + hero.attackDistans; j++)
                {
                    for (int k =  0; k < Mob.listSkin.Length; k++)
                    {
                        if (room[i,j] == Mob.listSkin[k])
                            for (int l = 0; l< mobs.Count; l++)
                            {
                                if (mobs[l].y == i && mobs[l].x == j)
                                {
                                    index = l;
                                    isMob = true;
                                }
                            }
                    }
                    //Проверка на наличие в территоррии врага и сразу на пробитие
                    
                        if (isMob)
                        {
                            int damage = rand.Next(hero.lowDamage, hero.highDamage);
                            if (rand.Next(1, 101) <= hero.FailChance)
                            {
                                GameStats.yourdamage = damage;
                                hero.HP -= damage / 2;
                            }
                            else if ((d20 + hero.BreakthroughArmor) >= mobs[index].armorClass)
                            {
                                PassiveList.IsTriggeredHero(Triggers.OnHitHero, mobs[index], hero, damage);
                                GameStats.yourdamage = damage;
                                PassiveList.IsTriggered(Triggers.OnDamageGain, mobs[index], hero, room, damage);
                                if (d20 >= 20 - hero.CritChance - HiddenCrit)
                                {
                                mobs[index].HP -= damage * 2;
                                }
                                else
                                {
                                mobs[index].HP -= damage;
                                }
                            }
                        return;
                        }
                
                }
            }
        }
        //Отрисовка HUD
        static void HUD(in Person hero,in Mob mob,in ConsoleKey key,in bool debugingMode = false)
        {
            //Отрисовка HUD с включенным дебаг модом
            if (debugingMode)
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

        static void RoundMob(List<Mob> mobs, Person hero, char[,] room)
        {
            List<int> MobInVisible = new List<int>();
            for (int i = hero.y - 5; i <= hero.y + 5; i++)
            {

                for (int j = hero.x - 5; j <= hero.x + 5; j++)
                {
                    for (int k = 0; k < Mob.listSkin.Length; k++)
                    {
                        if (room[i, j] == Mob.listSkin[k])
                            for (int l = 0; l < mobs.Count; l++)
                            {
                                if (mobs[l].y == i && mobs[l].x == j)
                                {
                                    MobInVisible.Add(l);

                                }
                            }
                    }

                }

            }

            for (int i = 0; i < MobInVisible.Count; i++)
            {
                mobs[MobInVisible[i]].AI(mobs[MobInVisible[i]], hero, room);

            }
            for (int i = 0; i < MobInVisible.Count; i++)
            {
                if (mobs[MobInVisible[i]].HP <= 0)
                {
                    mobs.RemoveAt(MobInVisible[i]);
                    break;
                }

            }
        }

        public static void GameRun(bool debugingMode)
        {
            Random rand = new Random();
            PersonList list = new PersonList();

            char[,] Room = new char[38, 58];

            GameStats.ResetGameStats();

            Cost.ResetCost();

            VidRoom(Room);
            List<Mob> mobs = new List<Mob>();
            RoomSample.ProcedurGen(ref Room, ref mobs);
            Room[6, 8] = 'H';

            Person hero = list.hero;

            hero = SearchHero(Room, ref hero);


            StartShop.CreatePerson(hero);

            ConsoleKey key = ConsoleKey.Enter;

            while (true)
            {
                RoundMob(mobs, hero, Room);

                if (mobs.Count == 0)
                    break;
                if (hero.HP <= 0)
                    break;
                if (GameStats.win)
                    break;
                
                Console.Clear();
                WriteArray(Room, hero.x,hero.y);
                Console.WriteLine();
                HUD(hero, mobs[0], key, debugingMode);
                key = Console.ReadKey().Key;
                switch (key)
                {
                    case ConsoleKey.W:
                        HeroMove(Room, hero, hero.x, hero.y - 1);
                        if (hero.skin != 'H')
                        {
                            if (rand.Next(1, 21) < hero.FailChance)
                            {
                            hero.skin = 'H';
                                Room[hero.y, hero.x] = hero.skin;
                            }
                        }
                        break;
                    case ConsoleKey.S:
                        HeroMove(Room, hero, hero.x, hero.y + 1);
                        if (hero.skin != 'H')
                        {
                            if (rand.Next(1, 21) < hero.FailChance)
                            {
                                hero.skin = 'H';
                                Room[hero.y, hero.x] = hero.skin;
                            }
                        }
                        break;
                    case ConsoleKey.D:
                        HeroMove(Room, hero, hero.x + 1, hero.y);
                        if (hero.skin != 'H')
                        {
                            if (rand.Next(1, 21) < hero.FailChance)
                            {
                                hero.skin = 'H';
                                Room[hero.y, hero.x] = hero.skin;
                            }
                        }
                        break;
                    case ConsoleKey.A:
                        HeroMove(Room, hero, hero.x - 1, hero.y);
                        if (hero.skin != 'H')
                        {
                            if (rand.Next(1, 21) < hero.FailChance)
                            {
                                hero.skin = 'H';
                                Room[hero.y, hero.x] = hero.skin;
                            }
                        }
                        break;
                    case ConsoleKey.E:
                        FightMob(hero, mobs, Room);
                        if (hero.skin != 'H')
                        {
                            hero.skin = 'H';
                            Room[hero.y, hero.x] = hero.skin;
                        }
                        break;
                    case ConsoleKey.Q:
                        Stealth (hero, Room);
                        break;
                    case ConsoleKey.Escape:
                        GameMenu.Menu(hero);
                        break;

                }

            }
            bool victory = GameStats.win;  // Запоминаем, победили или нет

            if (!victory)  // Если не победили, значит умерли
            {
                Stats.death++;
            }

            // Сбор статистики убийств
            Stats.killMob += GameStats.killMob;
            Stats.killSkelet += GameStats.killSkelet;
            Stats.killZombie += GameStats.killZombie;
            Stats.killArcher += GameStats.killArcher;
            Stats.killVampyr += GameStats.killVampyr;
            Stats.killThief += GameStats.killThief;
            Stats.killCreeper += GameStats.killCreeper;
            Stats.killLootbug += GameStats.killLootbug;
            Stats.killGhoul += GameStats.killGhoul;
            Stats.killSlime += GameStats.killSlime;
            Stats.killRottedCorpse += GameStats.killRottedCorpse;
            Stats.killBat += GameStats.killBat;
            Stats.killFighter += GameStats.killFighter;
            Stats.killHunter += GameStats.killHunter;
            Stats.killDragon += GameStats.killDragon;
            Stats.killMage += GameStats.killMage;
            Stats.killBoss += GameStats.killBoss;
        }
    }
    }
