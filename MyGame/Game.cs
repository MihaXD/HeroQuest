using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyGame
{
    internal class Game
    {
        static Person PersonList(int ID = 0)
        {
            switch (ID)
            {
                case 0:
                    Person hero = new Person();
                    hero.Name = "Hero";
                    hero.lowDamage = 1;
                    hero.highDamage = 4;
                    hero.armorClass = 10;
                    hero.HP = 20;
                    hero.skin = 'H';
                    return hero;
                case 1:
                    Person skelet = new Person();
                    skelet.Name = "Skelet";
                    skelet.HP = 10;
                    skelet.armorClass = 5;
                    skelet.lowDamage = 0;
                    skelet.highDamage = 3;
                    skelet.skin = 'S';
                    return skelet;
                default:
                    return null;

            }
        }
        static Person SearchHero(char[,] room, ref Person hero)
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
            for (int i = 0; i < room.GetLength(1); i++)
            {
                room[0, i] = '#';
            }
            for (int i = 1; i < room.GetLength(0) - 1; i++)
            {
                room[i, 0] = '#';
                for (int j = 1; j < room.GetLength(1) - 1; j++)
                {
                    room[i, j] = '_';
                }
                room[i, room.GetLength(1) - 1] = '#';
            }
            for (int i = 0; i < room.GetLength(1); i++)
            {
                room[room.GetLength(0) - 1, i] = '#';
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
        static void HeroMove(char[,] room, Person hero, Person mob, int x, int y)
        {
            if (room[y, x] == '_')
            {
                room[y, x] = room[hero.y, hero.x];
                room[hero.y, hero.x] = '_';
                hero.x = x;
                hero.y = y;
            }
            else if (room[y, x] == mob.skin)
            {
                FightMob(hero, mob);
            }
        }
        static void SpawnMob(char[,] room, Person mob)
        {
            Random random = new Random();
            while (true)
            {
                mob.y = random.Next(1, room.GetLength(0) - 2);
                mob.x = random.Next(3, room.GetLength(1) - 2);
                if (room[mob.y, mob.x] == '_')
                {
                    room[mob.y, mob.x] = mob.skin;
                    return;
                }
            }
        }

        static void MoveMob(char[,] room, Person mob, Person hero)
        {
            if (mob.y < hero.y)
                HeroMove(room, mob, hero, mob.x, mob.y + 1);
            else if (mob.y > hero.y)
                HeroMove(room, mob, hero, mob.x, mob.y - 1);
            else if (mob.x < hero.x)
                HeroMove(room, mob, hero, mob.x + 1, mob.y);
            else if (mob.x > hero.x)
                HeroMove(room, mob, hero, mob.x - 1, mob.y);
        }
        static void FightMob(Person character1, Person character2)
        {
            Random rand = new Random();
            if (rand.Next(1, 20) >= character2.armorClass)
            {
                character2.HP -= rand.Next(character1.lowDamage, character1.highDamage);
            }
        }
        static bool SearchMob(char[,] room, Person mob)
        {

            for (int i = 0; i < room.GetLength(0); i++)
            {
                for (int j = 0; j < room.GetLength(1); j++)
                {
                    if (room[i, j] == mob.skin)
                    {

                        return true;
                    }
                }

            }
            return false;
        }

        static void CollectStats(Stats gameStats, Person mob)
        {
            gameStats.killMob++;
            switch (mob.skin)
            {
                case 'S':
                    gameStats.killSkelet++;
                    break;
            }
        }

        static void HUD(Person hero,Person mob, Stats gameStats, ConsoleKey key,in bool debugingMode = false)
        {
            if (debugingMode)
            {
                Console.WriteLine($"  Hero \t\t\t\t  {mob.Name} \v");
                Console.WriteLine($" HP: {hero.HP}\t\t\t\t HP: {mob.HP}");
                Console.WriteLine($" Damage: {hero.lowDamage}-{hero.highDamage} \t\t\t Damage: {mob.lowDamage}-{mob.highDamage} ");
                Console.WriteLine($" Armor class: {hero.armorClass} \t\t Armor class: {mob.armorClass}");
                Console.WriteLine($" Skin: {hero.skin} \t\t\t Skin: {mob.skin}");
                Console.WriteLine($" Position Y: {hero.y} X: {hero.x}  \t\t Positio Y: {mob.y} X: {mob.y} \v");
                Console.WriteLine($" Kills: {gameStats.killMob}");
                Console.WriteLine($"Last key: {key}");
            }
            else
            {
                Console.WriteLine($"  Hero\t\t  {mob.Name} \v");
                Console.WriteLine($" HP: {hero.HP}\t\t HP: {mob.HP}");
                Console.WriteLine($" Damage: {hero.lowDamage}-{hero.highDamage}");
                Console.WriteLine($" Armor class: {hero.armorClass}");
                Console.WriteLine($" Kills: {gameStats.killMob}");
            }
        }
        public static void GameRun(bool debugingMode,Stats stats, out Stats gameStats)
        {
            char[,] Room = new char[10, 20];

            gameStats = new Stats()
            {
                killMob = 0,
                killSkelet = 0
            };
            VidRoom(Room);
            Room[Room.GetLength(0) / 2, 1] = 'H';

            Person hero = PersonList(0);

            hero = SearchHero(Room, ref hero);

            Person mob = PersonList(1);

            SpawnMob(Room, mob);

            ConsoleKey key = ConsoleKey.Enter;

            while (true)
            {
                Console.Clear();
                WriteArray(Room);
                Console.WriteLine();
                HUD(hero, mob, gameStats, key,in debugingMode);
                key = Console.ReadKey().Key;
                switch (key)
                {
                    case ConsoleKey.W:
                        HeroMove(Room, hero, mob, hero.x, hero.y - 1);
                        break;
                    case ConsoleKey.S:
                        HeroMove(Room, hero, mob, hero.x, hero.y + 1);
                        break;
                    case ConsoleKey.D:
                        HeroMove(Room, hero, mob, hero.x + 1, hero.y);
                        break;
                    case ConsoleKey.A:
                        HeroMove(Room, hero, mob, hero.x - 1, hero.y);
                        break;

                }
                if (hero.HP <= 0)
                    break;

                if (SearchMob(Room, mob))
                {
                    if (mob.HP > 0)
                        MoveMob(Room, mob, hero);
                    else if (mob.HP <= 0)
                    {
                        Room[mob.y, mob.x] = '_';
                        CollectStats(gameStats, mob);
                    }
                }
                else
                {
                    mob = PersonList(1);
                    SpawnMob(Room, mob);
                }

            }
            stats.death++;
            stats.killMob += gameStats.killMob;
            stats.killSkelet += gameStats.killSkelet;
        }
    }
}
