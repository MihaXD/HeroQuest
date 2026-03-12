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
        //static Person PersonList(int ID = 0)
        //{
        //    switch (ID)
        //    {
        //        case 0:

        //            Person hero = new Person()
        //            {
        //                Name = "Hero",
        //                lowDamage = 1,
        //                highDamage = 4,
        //                armorClass = 10,
        //                HP = 20,
        //                skin = 'H',
        //                EXP = 0,
        //                moveDistans = 1,
        //                attackDistans = 1
        //            };

        //            return hero;
        //        case 1:
        //            Person skelet = new Person() 
        //            {
        //                Name = "Skelet",
        //                HP = 10,
        //                armorClass = 5,
        //                lowDamage = 0,
        //                highDamage = 3,
        //                skin = 'S',
        //                moveDistans = 1,
        //                attackDistans = 1
        //            };

        //            return skelet;
        //        case 2:
        //            Person zombie = new Person()
        //            {
        //                Name = "Zombie",
        //                HP = 15,
        //                armorClass = 7,
        //                lowDamage = 1,
        //                highDamage = 6,
        //                skin = 'Z',
        //                moveDistans = 1,
        //                attackDistans = 1
        //            };
        //            return zombie;
        //        default:
        //            return null;

        //    }
        //}
        //Нужен для определения местаположения героя на карте. Нужен только в начале игры. Так же можно избавится задав координаты самому


        //Проверка на то, стриггерилась ли пассивка
        //Активация посмертной пассивки
        static void isTriggered(Triggers Trigger, Person User, Person Opponent, int damage = 0)
        {
            PassiveList List = new PassiveList();
            Passives check = List.CheckPassive(User, Trigger);
            if (check != null)
                if (Trigger == Triggers.OnDeath)
                    onDeathActivation(User, Opponent);
                else if (Trigger == Triggers.OnHit)
                    onHitActivation(User, Opponent, damage);
                else onDamageGain(User, Opponent, damage);
            return;
        }
        static void onDeathActivation (Person mob, Person Hero)
        {
            Random rand = new Random();
            for (int i = 0; i < mob.Passive.Length; i++)
            {
                switch (mob.Passive[i])
                {
                    case "Undead":
                        if (rand.Next(1, 21) >= 8 - mob.HP)
                            mob.HP = 1;
                        return;
                    case "Explosive":
                        if (rand.Next(1, 21) >= Hero.armorClass)
                            Hero.HP -= 10;
                        else
                            Hero.HP -= 5;
                        return;
                    case "Venomous":
                        Hero.HPmax--;
                        return;
                    case "Rich":
                        Hero.EXP += rand.Next(mob.EXPmin, mob.EXPmax + 1);
                        return;
                    case "Tasty":
                        Hero.HP += rand.Next(1, 9);
                        return;
                    default:
                        return;

                }
            }

        }
        //Активация пассивки при попадании
        static void onHitActivation(Person mob, Person hero, int damage)
        {
            Random rand = new Random();
            for (int i = 0; i < mob.Passive.Length; i++)
            {
                switch (mob.Passive[i])
                {
                    case "Vampirism":
                        mob.HP += damage;
                        break;
                    case "Thrust":
                        mob.HP++;
                        break;
                    case "Stealer":
                        hero.EXP--;
                        mob.EXPmax++;
                        break;
                    case "Double atack":
                        //Проверка КД
                        byte diceCheck = (byte)(rand.Next(1, 21));
                        if (diceCheck > hero.armorClass || diceCheck == 20)
                        {
                            damage = rand.Next(mob.lowDamage, mob.highDamage + 1);
                            //Проверка крита
                            if (diceCheck == 20)
                                hero.HP -= damage * 2;
                            else
                                //Непосредственно атака
                                hero.HP -= damage;
                            // Прроверка на пассивку при попадании

                        }
                        //После того как был найден враг не важнр успешная атака или нет завершает ход
                        return;
                    default:
                        break;
                }
            }

        }

        static void onDamageGain(Person mob, Person hero, int damage)
        {
            Random rand = new Random();
            for (int i = 0; i < mob.Passive.Length; i++)
            {
                switch (mob.Passive[i])
                {
                    case "Dissolution":
                        if (rand.Next(1, 21) < 5)
                            if (hero.armorClass != 10)
                                hero.armorClass--;
                        if (rand.Next(1, 21) < 5)
                            if (hero.highDamage != hero.lowDamage)
                                hero.highDamage--;
                        break;
                    case "Thorns":
                        hero.HP--;
                        break;
                    case "Endurance":
                        damage = damage / 2;
                        break;
                    case "Fragile":
                        damage++;
                        break;
                    default:
                        break;

                }
            }

        }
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
        //Отрисовка карты в каждом кадре
        static void WriteArray(in char[,] Array)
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
            Console.WriteLine();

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
        //Метод затычка для первого спавна. В дальнейшем не используется
        static Person SpawnMob(char[,] room)
        {
            PersonList list = new PersonList();
            Random random = new Random();
            Person mob;
            /*if (random.Next(1, 11) > 9)
                mob = list.zombie;
            else
                mob = list.skelet;
            while (true)*/
            mob = list.skelet;
            {
                mob.y = random.Next(5, room.GetLength(0) - 5);
                mob.x = random.Next(5, room.GetLength(1) - 5);

                    room[mob.y, mob.x] = mob.skin;
                    return mob;

            }
        }
        //Искуственный? Да! Интелект? Нет.
        static void MobAI(char[,] room,ref Person mob, ref Person hero, Stats gameStats)
        {
            PersonList list = new PersonList();
            Random rand = new Random();
            //Проверка на смерть моба
            if (mob.HP <= 0)
            {
                isTriggered(Triggers.OnDeath, mob, hero);
                if (mob.HP <= 0)
                {
                    {
                        //Сбор статистики
                        gameStats.killMob++;
                        switch (mob.skin)
                        {
                            case 'S':
                                gameStats.killSkelet++;
                                hero.EXP += rand.Next(mob.EXPmin, mob.EXPmax + 1);
                                break;

                            case 'Z':
                                gameStats.killZombie++;
                                hero.EXP += rand.Next(mob.EXPmin, mob.EXPmax + 1);
                                break;
                            case 'A':
                                gameStats.killArcher++;
                                hero.EXP += rand.Next(mob.EXPmin, mob.EXPmax + 1);
                                break;
                        }
                        //Убираем моба с карты
                        room[mob.y, mob.x] = '_';
                        //Рандомим моба
                        //Проверка на босса
                        /* if (gameStats.killMob % 45 == 0 && gameStats.killMob > 30)
                            mob = list.Vampyr;
                        else
                        {*/
                            byte spawn = (byte)rand.Next(1, 101);
                            if (spawn > 45)
                                mob = list.zombie;
                            else if (spawn > 75)
                                mob = list.archer;
                            else
                                mob = list.skelet;
                        //}
                        //Респавн моба
                        while (true)
                        {
                            mob.y = rand.Next(5, room.GetLength(0) - 5);
                            mob.x = rand.Next(5, room.GetLength(1) - 5);
                            //Проверка на то свободно ли место
                            if (room[mob.y, mob.x] == '_')
                            {
                                room[mob.y, mob.x] = mob.skin;
                                return;
                            }
                        }
                    }
                }
            }
            //Проверка области атаки 2 ным циклом
            for (int i = mob.y - mob.attackDistans; i <= mob.y + mob.attackDistans; i++)
            {
                for (int j = mob.x - mob.attackDistans; j <= mob.x + mob.attackDistans; j++)
                {
                    //Проверка обьекта на скин героя
                    if (room[i, j] == hero.skin)
                    {
                        //Проверка КД
                        byte diceCheck = (byte)(rand.Next(1, 21));
                        if (diceCheck > hero.armorClass || diceCheck == 20)
                        {
                            int damage = rand.Next(mob.lowDamage, mob.highDamage + 1);
                            isTriggered(Triggers.OnHit, mob, hero, damage);
                            //Проверка крита
                            if (diceCheck == 20)
                                hero.HP -= damage * 2;
                            else
                            //Непосредственно атака
                            hero.HP -= damage;
                            // Прроверка на пассивку при попадании

                        }
                        //После того как был найден враг не важнр успешная атака или нет завершает ход
                        return;
                    }
                }
            }
           //В случаи если атака не прошла ходит

           //В каждой проверке сверяет свои координаты и героя и при первом же тру ходит и завершает ход

            //Тут проверяет находится ли он выше героя или нет
            if (mob.y < hero.y)
            {
                //тут он проверяет свободна ли клетка
                if (room[mob.y + mob.moveDistans, mob.x] == '_')
                {
                    //Спавнит свою модельку на клетку ниже по y
                    room[mob.y + mob.moveDistans, mob.x] = mob.skin;
                    //Удаляет старую модельку
                    room[mob.y, mob.x] = '_';
                    //Записывает себе новые координаты
                    mob.y += mob.moveDistans;
                    return;
                }
            }
            //Тут проверяет находится ли он ниже героя или нет
            else if (mob.y > hero.y)
            {
                if (room[mob.y - mob.moveDistans, mob.x] == '_')
                {
                    room[mob.y - mob.moveDistans, mob.x] = mob.skin;
                    room[mob.y, mob.x] = '_';
                    mob.y -= mob.moveDistans;
                    return;
                }
            }
            //Тут проверяет находится ли он левее героя или нет
            else if (mob.x < hero.x)
            {
                if (room[mob.y, mob.x + mob.moveDistans] == '_')
                {
                    room[mob.y, mob.x + mob.moveDistans] = mob.skin;
                    room[mob.y, mob.x] = '_';
                    mob.x += mob.moveDistans;
                    return;
                }
            }
            //Тут проверяет находится ли он правее героя или нет
            else if (mob.x > hero.x)
            {
                if (room[mob.y, mob.x - mob.moveDistans] == '_')
                {
                    room[mob.y, mob.x - mob.moveDistans] = mob.skin;
                    room[mob.y, mob.x] = '_';
                    mob.x -= mob.moveDistans;
                    return;
                }
            }

        }
        //Алгоритм битв
        static void FightMob(Person hero, Person mob, char[,] room)
        {
            Random rand = new Random();
            //Сразу прокинул д20 чтобы каждый шаг цикла не считать его
            int d20 = rand.Next(1, 21);
            //Двойной цикл для сканирования территории атаки на предмет нахождения в ней врага
            for (int i = hero.y - hero.attackDistans; i <= hero.y + hero.attackDistans; i++)
            {
                for (int j = hero.x - hero.attackDistans; j <= hero.x + hero.attackDistans; j++)
                {
                    //Проверка на наличие в территоррии врага и сразу на пробитие
                    if (room[i, j] == mob.skin && (d20 + hero.BreakthroughArmor) >= mob.armorClass)
                    {
                        int damage = rand.Next(hero.lowDamage, hero.highDamage);
                        isTriggered(Triggers.OnDamageGain, mob, hero, damage);
                        //Проверка крита
                        if (d20 == 20)
                        {
                            int damage = rand.Next(hero.lowDamage, hero.highDamage);
                            mob.HP -= (int) (damage * hero.CritDamage);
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
        /*static bool SearchMob(in char[,] room, in Person mob)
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
                case 'Z':
                    gameStats.killZombie++; 
                    break;
            }
        }
        */
        //Отрисовка HUD
        static void HUD(in Person hero,in Person mob,in Stats gameStats,in ConsoleKey key,in bool debugingMode = false)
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

        //static void EXPstats(Person hero, in Person mob)
        //{
        //    Random random = new Random();
        //    switch (mob.skin)
        //    {
        //        case 'S':
        //            hero.EXP += random.Next(1, 4);
        //            break;
        //        case 'Z':
        //            hero.EXP += random.Next(3, 8);
        //            break;
        //    }
        //}
        public static void GameRun(bool debugingMode,Stats stats, out Stats gameStats)
        {

            PersonList list = new PersonList();

            char[,] Room = new char[19, 27];

            gameStats = new Stats()
            {
                killMob = 0,
                killSkelet = 0,
                killArcher = 0
            };

            Cost cost = new Cost();

            VidRoom(Room);
            Room[Room.GetLength(0) / 2, Room.GetLength(1) / 2] = 'H';

            Person hero = list.hero;

            hero = SearchHero(Room, ref hero);

            Person mob = SpawnMob(Room);

            StartShop.CreatePerson(hero, cost);

            ConsoleKey key = ConsoleKey.Enter;

            while (true)
            {
                if (hero.HP <= 0)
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
                        FightMob(hero, mob, Room);
                        break;
                    case ConsoleKey.Escape:
                        GameMenu.Menu(hero, gameStats, cost);
                        break;

                }
                

                MobAI(Room,ref mob, ref hero, gameStats);

            }
            stats.death++;
            stats.killMob += gameStats.killMob;
            stats.killSkelet += gameStats.killSkelet;
            stats.killZombie += gameStats.killZombie;
            stats.killArcher += gameStats.killArcher;
        }
    }
}
