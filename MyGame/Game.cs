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

        //public static void IsTriggered(Triggers Trigger, Person User, Person Opponent, int damage = 0)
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

        //static void OnDeathActivation (Person mob, Person Hero)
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
        //Активация пассивки при попадании
        //static void OnHitActivation(Person mob, Person hero, int damage)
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

        //static void OnDamageGain(Person mob, Person hero, int damage)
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

        //Алгоритм битв
        static void FightMob(Person hero, List<Mob> mobs, char[,] room)
        {
            Random rand = new Random();
            //Сразу прокинул д20 чтобы каждый шаг цикла не считать его
            int d20 = rand.Next(1, 21);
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
                    if (isMob && (d20 + hero.BreakthroughArmor) >= mobs[index].armorClass)
                    {
                        int damage = rand.Next(hero.lowDamage, hero.highDamage);
                        //IsTriggered(Triggers.OnDamageGain, mob, hero, damage);
                        //Проверка крита
                        if (d20 == 20)
                        {
                            mobs[index].HP -= (int) (damage * hero.CritDamage);
                            return;
                        }
                        else
                        {
                            mobs[index].HP -= damage;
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
                Console.WriteLine($" Damage: {hero.lowDamage}-{hero.highDamage} \t\t\t Damage: {mob.lowDamage}-{mob.highDamage} ");
                Console.WriteLine($" Armor class: {hero.armorClass} \t\t Armor class: {mob.armorClass}");
                Console.WriteLine($" Skin: {hero.skin} \t\t\t Skin: {mob.skin}");
                Console.WriteLine($" Position Y: {hero.y} X: {hero.x}  \t\t Positio Y: {mob.y} X: {mob.y} \v");
                Console.WriteLine($" Coin: {hero.EXP}");
                Console.WriteLine($" Kills: {gameStats.killMob}");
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

        static void RoundMob(List<Mob> mobs, Person hero, Stats gameStats, char[,] room)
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
                mobs[MobInVisible[i]].AI(mobs[MobInVisible[i]], hero, gameStats, room);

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

        public static void GameRun(bool debugingMode,Stats stats, out Stats gameStats)
        {

            PersonList list = new PersonList();

            char[,] Room = new char[38, 58];

            gameStats = new Stats()
            {
                killMob = 0,
                killSkelet = 0,
                killArcher = 0
            };

            Cost cost = new Cost();

            VidRoom(Room);
            List<Mob> mobs = new List<Mob>();
            RoomSample.ProcedurGen(ref Room, ref mobs);
            Room[6, 8] = 'H';

            Person hero = list.hero;

            hero = SearchHero(Room, ref hero);


            //StartShop.CreatePerson(hero, cost);

            ConsoleKey key = ConsoleKey.Enter;

            while (true)
            {
                RoundMob(mobs, hero, gameStats, Room);

                if (mobs.Count == 0)
                    break;
                if (hero.HP <= 0)
                    break;
                
                Console.Clear();
                WriteArray(Room, hero.x,hero.y);
                Console.WriteLine();
                HUD(hero, mobs[0], gameStats, key, debugingMode);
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
                        FightMob(hero, mobs, Room);
                        break;
                    case ConsoleKey.Escape:
                        GameMenu.Menu(hero, gameStats, cost);
                        break;

                }
            }
            stats.death++;
            stats.killMob += gameStats.killMob;
            stats.killSkelet += gameStats.killSkelet;
            stats.killZombie += gameStats.killZombie;
            stats.killArcher += gameStats.killArcher;
        }
    }
}
