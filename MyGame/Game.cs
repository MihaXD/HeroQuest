using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace MyGame
{
    internal class Game
    {

        //public static void IsTriggered(Triggers Trigger, Mob User, Person Opponent, int damage = 0)
        //{
        //    PassiveList List = new PassiveList();
        //    Passives check = List.CheckPassive(User, Trigger);
        //    if (check != null)
        //        if (Trigger == Triggers.OnDeath)
        //            OnDeathActivation(User, Opponent);
        //        else if (Trigger == Triggers.OnHit)
        //            OnHitActivation(User, Opponent, damage);
        //        else OnDamageGain(User, Opponent, damage);
        //    return;
        //}

        //static void OnDeathActivation(Mob mob, Person Hero)
        //{
        //    Random rand = new Random();
        //    for (int i = 0; i < mob.Passive.Length; i++)
        //    {
        //        switch (mob.Passive[i])
        //        {
        //            case "Undead":
        //                if (rand.Next(1, 21) >= 8 - mob.HP)
        //                    mob.HP = 1;
        //                break;
        //            case "Explosive":
        //                if (rand.Next(1, 21) >= Hero.armorClass)
        //                    Hero.HP -= 10;
        //                else
        //                    Hero.HP -= 5;
        //                break;
        //            case "Venomous":
        //                Hero.HPmax--;
        //                break;
        //            case "Rich":
        //                Hero.EXP += rand.Next(mob.EXPmin, mob.EXPmax + 1);
        //                break;
        //            case "Tasty":
        //                Hero.HP += rand.Next(1, 9);
        //                break;
        //            default:
        //                break;

        //        }
        //    }

        //}
        ////Активация пассивки при попадании
        //static void OnHitActivation(Mob mob, Person hero, int damage)
        //{
        //    Random rand = new Random();
        //    for (int i = 0; i < mob.Passive.Length; i++)
        //    {
        //        switch (mob.Passive[i])
        //        {
        //            case "Vampirism":
        //                mob.HP += damage;
        //                continue;
        //            case "Thrust":
        //                mob.HP++;
        //                continue;
        //            case "Stealer":
        //                hero.EXP--;
        //                mob.EXPmax++;
        //                continue;
        //            case "Double atack":
        //                //Проверка КД
        //                byte diceCheck = (byte)(rand.Next(1, 21));
        //                if (diceCheck > hero.armorClass || diceCheck == 20)
        //                {
        //                    damage = rand.Next(mob.lowDamage, mob.highDamage + 1);
        //                    //Проверка крита
        //                    if (diceCheck == 20)
        //                        hero.HP -= damage * 2;
        //                    else
        //                        //Непосредственно атака
        //                        hero.HP -= damage;
        //                    // Прроверка на пассивку при попадании

        //                }
        //                //После того как был найден враг не важнр успешная атака или нет завершает ход
        //                continue;
        //            default:
        //                continue;
        //        }
        //    }

        //}

        //static void OnDamageGain(Mob mob, Person hero, int damage)
        //{
        //    Random rand = new Random();
        //    for (int i = 0; i < mob.Passive.Length; i++)
        //    {
        //        switch (mob.Passive[i])
        //        {
        //            case "Dissolution":
        //                if (rand.Next(1, 21) < 5)
        //                    if (hero.armorClass != 10)
        //                        hero.armorClass--;
        //                if (rand.Next(1, 21) < 5)
        //                    if (hero.highDamage != hero.lowDamage)
        //                        hero.highDamage--;
        //                break;
        //            case "Thorns":
        //                hero.HP--;
        //                break;
        //            case "Endurance":
        //                damage = damage / 2;
        //                break;
        //            case "Fragile":
        //                damage++;
        //                break;
        //            default:
        //                break;

        //        }
        //    }

        //}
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
        //Сборка карты перед игрой. Можно отказатся в угоду меньшего размера игры и прописать массив в ручную
        //Пробельчики добавил в кол-ве 4
        //static void VidRoom(char[,] room)
        //{
        //    for (int i = 0; i < room.GetLength(1); i++)
        //    {
        //        room[0, i] = '#';
        //    }
        //    for (int i = 1; i < room.GetLength(0) - 1; i++)
        //    {
        //        room[i, 0] = '#';
        //        for (int j = 1; j < room.GetLength(1) - 1; j++)
        //        {
        //            room[i, j] = '_';
        //        }
        //        room[i, room.GetLength(1) - 1] = '#';
        //    }
        //    for (int i = 0; i < room.GetLength(1); i++)
        //    {
        //        room[room.GetLength(0) - 1, i] = '#';
        //    }
        //}
        //Отрисовка карты в каждом кадре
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

        //Алгоритм битв
        static void FightMob(Person hero, Mob mob, char[,] room, Stats gamestats, Cost cost)
        {
            Random rand = new Random();
            //Сразу прокинул д20 чтобы каждый шаг цикла не считать его
            int d20 = rand.Next(1, 21);
            gamestats.yourd20 = d20;
            //Двойной цикл для сканирования территории атаки на предмет нахождения в ней врага
            for (int i = hero.y - hero.attackDistans; i <= hero.y + hero.attackDistans; i++)
            {
                for (int j = hero.x - hero.attackDistans; j <= hero.x + hero.attackDistans; j++)
                {
                    //Проверка на наличие в территоррии врага и сразу на пробитие
                    
                        if (room[i, j] == mob.skin)
                        {
                            int damage = rand.Next(hero.lowDamage, hero.highDamage);
                            if (rand.Next(1, 101) <= hero.FailChance)
                                {
                                    gamestats.enemydamage = damage;
                                    hero.HP -= damage / 2;
                                return;
                                }
                            else if ((d20 + hero.BreakthroughArmor) >= mob.armorClass)
                                PassiveList.IsTriggeredHero(Triggers.OnHitHero, mob, hero, damage);
                                gamestats.yourdamage = damage;
                                PassiveList.IsTriggered(Triggers.OnDamageGain, mob, hero, room, cost, gamestats, damage);
                                if (d20 >= 20 - hero.CritChance)
                                {
                                    mob.HP -= damage * 2;
                                    return;
                                }
                                else
                                {
                                    mob.HP -= damage;
                                    return;
                                }

                        }
                
                }
            }
        }
        //Отрисовка HUD
        static void HUD(in Person hero,in Mob mob,in Stats gameStats,in ConsoleKey key,in bool debugingMode = false)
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
                Console.WriteLine($" Kills: {gameStats.killMob}");
                Console.WriteLine($" Your chance of harming yourself : {hero.FailChance}%");
                Console.WriteLine($" Enemy's chance of harming themself : {hero.BadLuck * 5}%");
                Console.WriteLine($" Your d20: {gameStats.yourd20} \t\t\t Enemy d20: {gameStats.enemyd20}");
                Console.WriteLine($" Your damage: {gameStats.yourdamage} \t\t Enemy damage: {gameStats.enemydamage}");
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
                Console.WriteLine($" Kills: {gameStats.killMob}");
            }
        }

        public static void GameRun(bool debugingMode,Stats stats, out Stats gameStats)
        {

            PersonList list = new PersonList();

            char[,] Room = new char[7, 12] {
                { '#','#','#','#','#','#','#','#','#','#','#','#'},
                { '#','_','_','_','_','_','_','_','_','_','_','#'},
                { '#','_','_','_','_','_','_','_','_','_','_','#'},
                { '#','_','_','_','_','_','_','_','_','_','_','#'},
                { '#','_','_','_','_','_','_','_','_','_','_','#'},
                { '#','_','_','_','_','_','_','_','_','_','_','#'},
                { '#','#','#','#','#','#','#','#','#','#','#','#'}
            }
            ;

            gameStats = new Stats()
            {
                killSkelet = 0,
                killZombie = 0,
                killArcher = 0,
                killVampyr = 0,
                killThief = 0,
                killCreeper = 0,
                killLootbug = 0,
                killGhoul = 0,
                killSlime = 0,
                killRottedCorpse = 0,
                killBat = 0,
                killFighter = 0,
                killHunter = 0,
                killDragon = 0,
                killMage = 0,
                yourd20 = 0,
                yourdamage = 0,
                enemydamage = 0,
                win = false,
            };

            Cost cost = new Cost();

            Room[Room.GetLength(0) / 2, Room.GetLength(1) / 2] = 'H';

            Person hero = list.hero;

            hero = SearchHero(Room, ref hero);

            Mob mob = new Mob();
            mob.HP = 0;

            StartShop.CreatePerson(hero, cost);

            ConsoleKey key = ConsoleKey.Enter;

            while (true)
            {
                mob.AI(ref mob, hero, gameStats, Room, cost);
                if (hero.HP <= 0)
                    break;
                if (gameStats.win)
                    break;
                
                Console.Clear();
                WriteArray(Room);
                Console.WriteLine();
                HUD(hero, mob, gameStats, key, debugingMode);
                key = Console.ReadKey().Key;
                switch (key)
                {
                    case ConsoleKey.W:
                        HeroMove(Room, hero, hero.x, hero.y - 1);
                        break;
                    case ConsoleKey.S:
                        HeroMove(Room, hero, hero.x, hero.y + 1);
                        break;
                    case ConsoleKey.D:
                        HeroMove(Room, hero, hero.x + 1, hero.y);
                        break;
                    case ConsoleKey.A:
                        HeroMove(Room, hero, hero.x - 1, hero.y);
                        break;
                    case ConsoleKey.E:
                        FightMob(hero, mob, Room, gameStats, cost);
                        break;
                    case ConsoleKey.Escape:
                        GameMenu.Menu(hero, gameStats, cost);
                        break;

                }
            }
            bool victory = gameStats.win;  // Запоминаем, победили или нет

            if (!victory)  // Если не победили, значит умерли
            {
                stats.death++;
            }

            // Сбор статистики убийств
            stats.killMob += gameStats.killMob;
            stats.killSkelet += gameStats.killSkelet;
            stats.killZombie += gameStats.killZombie;
            stats.killArcher += gameStats.killArcher;
            stats.killVampyr += gameStats.killVampyr;
            stats.killThief += gameStats.killThief;
            stats.killCreeper += gameStats.killCreeper;
            stats.killLootbug += gameStats.killLootbug;
            stats.killGhoul += gameStats.killGhoul;
            stats.killSlime += gameStats.killSlime;
            stats.killRottedCorpse += gameStats.killRottedCorpse;
            stats.killBat += gameStats.killBat;
            stats.killFighter += gameStats.killFighter;
            stats.killHunter += gameStats.killHunter;
            stats.killDragon += gameStats.killDragon;
            stats.killMage += gameStats.killMage;
            stats.killBoss += gameStats.killBoss;
        }
    }
    }
