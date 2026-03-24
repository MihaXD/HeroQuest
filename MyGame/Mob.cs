using System;
using System.Collections.Generic;
using System.Linq;

namespace MyGame
{
    enum MobID
    {
        Skelet = 0,
        Zombie = 1,
        Archer = 2,
        Vampyr = 3,
        Thief = 4,
        Creeper = 5,
        Lootbug = 6,
        Ghoul = 7,
        Slime = 8,
        RottedCorpse = 9,
        Bat = 10,
        Fighter = 11,
        Hunter = 12,
        Dragon = 13,
        Mage = 14,
        Lex = 15,
    }
    internal class Mob : Person
    {

        public int EXPmin;
        public int EXPmax;
        private int tier;
        private int destinationX;
        private int destinationY;
        // Структура для BFS
        struct Point // буквально точка
        {
            public int X, Y;
            public Point(int x, int y) { X = x; Y = y; } //входящие х и у, указанные в скобках, становятся х и у нашей точки
        }
        public static char[] listSkin = new char[] { 'S', 'Z', 'A', 'V', 'r', 'T', 'b', 's', 'C', 'G', 'B', 'F', 'h', 'D', 'M', 'L' };

        public static List<Mob> listOfCurentMobs = new List<Mob>();

        readonly static Random random = new Random();

        private Mob List(MobID ID)
        {
            switch ((int)ID)
            {
                case 0:
                    Mob skelet = new Mob()
                    {
                        Name = "Skelet",
                        HP = 10,
                        armorClass = 11,
                        lowDamage = 1,
                        highDamage = 3,
                        skin = 'S',
                        moveDistans = 1,
                        attackDistans = 1,
                        EXPmin = 2,
                        EXPmax = 4,
                        tier = 1,
                        Passive = new string[] { "Fragile" }
                    };
                    return skelet;
                case 1:
                    Mob zombie = new Mob()
                    {
                        Name = "Zombie",
                        HP = 15,
                        armorClass = 5,
                        lowDamage = 0,
                        highDamage = 5,
                        skin = 'Z',
                        moveDistans = 1,
                        attackDistans = 1,
                        EXPmin = 2,
                        EXPmax = 6,
                        tier = 1,
                        Passive = new string[] { "Undead" }
                    };
                    return zombie;
                case 2:
                    Mob archer = new Mob()
                    {
                        Name = "Archer",
                        HP = 6,
                        armorClass = 9,
                        lowDamage = 3,
                        highDamage = 4,
                        skin = 'A',
                        moveDistans = 1,
                        attackDistans = 2,
                        EXPmin = 3,
                        EXPmax = 5,
                        tier = 1,
                        Passive = new string[] { "Stealer" }
                    };
                    return archer;
                case 3:
                    Mob Vampyr = new Mob()
                    {
                        Name = "Vampyr",
                        HP = 55,
                        armorClass = 10,
                        lowDamage = 5,
                        highDamage = 10,
                        skin = 'V',
                        moveDistans = 1,
                        attackDistans = 1,
                        EXPmin = 15,
                        EXPmax = 30,
                        tier = 3,
                        Passive = new string[] { "Money bag", "Vampirism", "Undead", "Thrust", "Vampyr", "Emergency" }
                    };
                    return Vampyr;
                case 4:
                    Mob Thief = new Mob()
                    {
                        Name = "Thief",
                        HP = 10,
                        armorClass = 13,
                        lowDamage = 4,
                        highDamage = 4,
                        skin = 'T',
                        moveDistans = 1,
                        attackDistans = 1,
                        EXPmin = 2,
                        EXPmax = 5,
                        tier = 2,
                        Passive = new string[] { "Stealer", "Double strike" }
                    };
                    return Thief;
                case 5:
                    Mob Creeper = new Mob()
                    {
                        Name = "Creeper",
                        HP = 10,
                        armorClass = 6,
                        lowDamage = 1,
                        highDamage = 2,
                        skin = 'C',
                        moveDistans = 1,
                        attackDistans = 1,
                        EXPmin = 1,
                        EXPmax = 4,
                        tier = 1,
                        Passive = new string[] { "Explosive" }
                    };
                    return Creeper;
                case 6:
                    Mob Lootbug = new Mob()
                    {
                        Name = "Hoarder bug",
                        HP = 8,
                        armorClass = 10,
                        lowDamage = 1,
                        highDamage = 3,
                        skin = 'b',
                        moveDistans = 1,
                        attackDistans = 1,
                        EXPmin = 1,
                        EXPmax = 4,
                        tier = 1,
                        Passive = new string[] { "Rich", "Tasty", "Venomous" }
                    };
                    return Lootbug;
                case 7:
                    Mob Ghoul = new Mob()
                    {
                        Name = "Ghoul",
                        HP = 20,
                        armorClass = 11,
                        lowDamage = 3,
                        highDamage = 8,
                        skin = 'G',
                        moveDistans = 1,
                        attackDistans = 1,
                        EXPmin = 6,
                        EXPmax = 8,
                        tier = 2,
                        Passive = new string[] { "Vampirism", "Undead" }
                    };
                    return Ghoul;
                case 8:
                    Mob Slime = new Mob()
                    {
                        Name = "Slime",
                        HP = 17,
                        armorClass = 6,
                        lowDamage = 2,
                        highDamage = 5,
                        skin = 's',
                        moveDistans = 1,
                        attackDistans = 1,
                        EXPmin = 4,
                        EXPmax = 7,
                        tier = 2,
                        Passive = new string[] { "Dissolution", "Thorns" }
                    };
                    return Slime;
                case 9:
                    Mob RottedCorpse = new Mob()
                    {
                        Name = "Rotted Corpse",
                        HP = 11,
                        armorClass = 1,
                        lowDamage = 1,
                        highDamage = 3,
                        skin = 'r',
                        moveDistans = 0,
                        attackDistans = 1,
                        EXPmin = 2,
                        EXPmax = 4,
                        tier = 1,
                        Passive = new string[] { "Venomous", "Thrust", "Thorns"}
                    };
                    return RottedCorpse;
                case 10:
                    Mob Bat = new Mob()
                    {
                        Name = "Bat",
                        HP = 8,
                        armorClass = 12,
                        lowDamage = 2,
                        highDamage = 5,
                        skin = 'B',
                        moveDistans = 2,
                        attackDistans = 2,
                        EXPmin = 3,
                        EXPmax = 6,
                        tier = 2,
                        Passive = new string[] { "Thrust", "Double strike" }
                    };
                    return Bat;
                case 11:
                    Mob Fighter = new Mob()
                    {
                        Name = "Fighter",
                        HP = 15,
                        armorClass = 14,
                        lowDamage = 5,
                        highDamage = 12,
                        skin = 'F',
                        moveDistans = 1,
                        attackDistans = 1,
                        EXPmin = 6,
                        EXPmax = 10,
                        tier = 2,
                        Passive = new string[] { "Endurance"}
                    };
                    return Fighter;
                case 12:
                    Mob Hunter = new Mob()
                    {
                        Name = "Hunter",
                        HP = 35,
                        armorClass = 15,
                        lowDamage = 4,
                        highDamage = 10,
                        skin = 'h',
                        moveDistans = 2,
                        attackDistans = 1,
                        EXPmin = 15,
                        EXPmax = 30,
                        tier = 3,
                        Passive = new string[] { "Money bag", "Stealer", "Double strike", "Hunter", "Thrust" }
                    };
                    return Hunter;
                case 13:
                    Mob Dragon = new Mob()
                    {
                        Name = "Dragon",
                        HP = 60,
                        armorClass = 12,
                        lowDamage = 7,
                        highDamage = 15,
                        skin = 'D',
                        moveDistans = 2,
                        attackDistans = 2,
                        EXPmin = 25,
                        EXPmax = 40,
                        tier = 3,
                        Passive = new string[] { "Money bag", "Double strike", "Two heads", "Dragon", "Dissolution" }
                    };
                    return Dragon;
                case 14:
                    Mob Mage = new Mob()
                    {
                        Name = "Mage",
                        HP = 40,
                        armorClass = 11,
                        lowDamage = 1,
                        highDamage = 16,
                        skin = 'M',
                        moveDistans = 1,
                        attackDistans = 3,
                        EXPmin = 20,
                        EXPmax = 45,
                        tier = 3,
                        Passive = new string[] { "Money bag", "Dissolution", "Thorns", "Explosive", "Fragile", "Thrust", "Mage" }
                    };
                    return Mage;
                case 15:
                    Mob Lex = new Mob()
                    {
                        Name = "L .E. X.",
                        HP = 100,
                        armorClass = 16,
                        lowDamage = 10,
                        highDamage = 15,
                        skin = 'L',
                        moveDistans = 1,
                        attackDistans = 3,
                        EXPmin = 999,
                        EXPmax = 999,
                        tier = 0,
                        Passive = new string[] {"Money bag", "Endurance", "Emergency", "Dissolution", "Thorns", "Explosive", "Fragile", "Thrust", "Undead", "Vampirism", "Venomous", "Tasty", "Rich", "Stealer", "Double strike", "LEX", "Mirror"}
                    };
                    return Lex;
                default:
                    return null;
            }
        }
        public static List<string> DefeatedBosses = new List<string>();
        // Новая версия — возвращает List<Mob>
        private List<Mob> GetMobsByTier(params int[] tiers)
        {
            Array mobIDs = Enum.GetValues(typeof(MobID));
            List<Mob> result = new List<Mob>();

            foreach (MobID id in mobIDs)
            {
                Mob mob = new Mob().List(id);
                if (mob != null && tiers.Contains(mob.tier)) // Проверяем, входит ли tier в список
                {
                    result.Add(mob);
                }
            }

            return result;
        }

        private void Death(Hero hero, char[,] room)
        {
            Random rand = new Random();
            string name = Name;
            //Сбор статистики
            GameManager.killMob++;
            if (tier == 3)
            {
                GameStats.killBoss++;
                DefeatedBosses.Add(name);
            }
            switch (skin)
            {
                case 'S': // Skelet
                    GameStats.killSkelet++;
                    hero.Money += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'Z': // Zombie
                    GameStats.killZombie++;
                    hero.Money += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'A': // Archer
                    GameStats.killArcher++;
                    hero.Money += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'V': // Vampyr
                    GameStats.killVampyr++;
                    hero.Money += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'T': // Thief
                    GameStats.killThief++;
                    hero.Money += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'C': // Creeper
                    GameStats.killCreeper++;
                    hero.Money += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'b': // Lootbug 
                    GameStats.killLootbug++;
                    hero.Money += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'G': // Ghoul
                    GameStats.killGhoul++;
                    hero.Money += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 's': // Slime 
                    GameStats.killSlime++;
                    hero.Money += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'r': // Rotted Corpse
                    GameStats.killRottedCorpse++;
                    hero.Money += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'B': // Bat
                    GameStats.killBat++;
                    hero.Money += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'F': // Fighter
                    GameStats.killFighter++;
                    hero.Money += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'H': // Hunter
                    GameStats.killHunter++;
                    hero.Money += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'D': // Dragon
                    GameStats.killDragon++;
                    hero.Money += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'M': // Mage
                    GameStats.killMage++;
                    hero.Money += rand.Next(EXPmin, EXPmax + 1);
                    break;
            }
            //Убираем моба с карты
            if (y != 0 && x != 0)
                room[y, x] = '_';
        }

        public void Spawn(out Mob mob, int x1, int x2, int y1, int y2)
        {
            // Рандомим моба
            if (GameStats.Trophy[0] == true && GameStats.Trophy[1] == true &&
                GameStats.Trophy[2] == true && GameStats.Trophy[3] == true)
            {
                mob = new Mob().List(MobID.Lex);
            }
            else if (GameStats.isBossFight == true)
            {
                List<Mob> bossList = GetMobsByTier(3);

                // Проверяем, есть ли ещё непобеждённые боссы
                List<Mob> availableBosses = bossList.FindAll(m => !DefeatedBosses.Contains(m.Name));

                if (availableBosses.Count > 0)
                {
                    // Выбираем случайного из доступных
                    mob = availableBosses[random.Next(0, availableBosses.Count)];
                }
                else
                {
                    // Все боссы побеждены — спавним Лекса
                    mob = new Mob().List(MobID.Lex);
                }
            }
            else if (GameStats.killBoss == 0)
            {
                // Только мобы 1-го тира
                List<Mob> tier1Mobs = GetMobsByTier(1);
                mob = tier1Mobs[random.Next(0, tier1Mobs.Count)];
            }
            else if (GameStats.killBoss > 2)
            {
                // Мобы 1-го и 2-го тира вместе
                List<Mob> mixedMobs = GetMobsByTier(1, 2);
                mob = mixedMobs[random.Next(0, mixedMobs.Count)];
            }
            else
            {
                // Только мобы 2-го тира
                List<Mob> tier2Mobs = GetMobsByTier(2);
                mob = tier2Mobs[random.Next(0, tier2Mobs.Count)];
            }

            // Респавн моба
            while (true)
            {
                mob.y = random.Next(y1, y2);
                mob.x = random.Next(x1, x2);

                // Проверка на то, свободно ли место
                if (MapTool.World[mob.y, mob.x] == '_')
                {
                    MapTool.World[mob.y, mob.x] = mob.skin;
                    mob.destinationX = mob.x;
                    mob.destinationY = mob.y;
                    return;
                }
            }
        }

        private bool Attack(Hero hero, Mob mob)
        {

            //Проверка области атаки 2 ным циклом
            for (int i = y - attackDistans; i <= y + attackDistans; i++)
            {
                for (int j = x - attackDistans; j <= x + attackDistans; j++)
                {
                    //Проверка обьекта на скин героя
                    if (i > 0 && i < MapTool.World.GetLength(0))
                    {
                        if (j > 0 && j < MapTool.World.GetLength(1))
                        {
                            if (MapTool.World[i, j] == hero.skin && HasLineOfSight(mob, hero))
                            {
                                //Проверка КД
                                int diceCheck = (random.Next(1, 21));
                                GameManager.enemyd20 = diceCheck;
                                if (diceCheck <= hero.BadLuck)
                                {
                                    int damage = random.Next(lowDamage, highDamage + 1);
                                    GameManager.enemydamage = damage;
                                    mob.HP -= damage;
                                    Logging(Name, LogWarning.Attack, "Himself");
                                }
                                else if (diceCheck + GameStats.killBoss > hero.armorClass || diceCheck == 20)
                                {
                                    int damage = random.Next(lowDamage, highDamage + 1 + GameStats.killBoss) - BlessingLogic.GetDamageReductionForDE( hero);
                                    GameStats.enemydamage = damage;
                                    PassiveList.IsTriggered(Triggers.OnHit, mob, hero, damage);
                                    PassiveList.IsTriggeredHero(Triggers.OnDamageGainHero, mob, hero, damage);
                                    //Проверка крита
                                    if (diceCheck == 20)
                                    {
                                        Logging(Name, LogWarning.Attack, "Deals a critical hit to " + hero.Name);
                                        hero.HP -= damage * 2;
                                    }
                                    else
                                    { //Непосредственно атака
                                        Logging(Name, LogWarning.Attack, "Deals damage to " + hero.Name);
                                        hero.HP -= damage;
                                        // Прроверка на пассивку при попадании
                                    }
                                }
                                else
                                {
                                    Logging(Name, LogWarning.Attack, "Missed");
                                }
                                return true;
                                //После того как был найден враг не важнр успешная атака или нет завершает ход
                            }
                            GameManager.enemydamage = 0;
                            GameManager.enemyd20 = 0;
                        }
                    }
                    //if (room[i, j] == hero.skin && HasLineOfSight (hero, room))
                    //{
                    //    //Проверка КД
                    //    byte diceCheck = (byte)(rand.Next(1, 21));
                    //    if (diceCheck > hero.armorClass || diceCheck == 20)
                    //    {
                    //        int damage = rand.Next(lowDamage, highDamage + 1);
                    //        PassiveList.IsTriggered(Triggers.OnHit, mob, hero, damage);
                    //        //Проверка крита
                    //        if (diceCheck == 20)
                    //            hero.HP -= damage * 2;
                    //        else
                    //            //Непосредственно атака
                    //            hero.HP -= damage;
                    //        // Прроверка на пассивку при попадании

                    //    }
                    //    //После того как был найден враг не важнр успешная атака или нет завершает ход
                    //    return true;
                }
            }
            
            return false;
        }

        // ============= НОВАЯ ЛОГИКА ДВИЖЕНИЯ С BFS =============

        /// <summary>
        /// Волновой алгоритм поиска пути (BFS)
        /// </summary>
        static List<Point> FindPath( int startX, int startY, int targetX, int targetY)
        {
            // Просто фиксируем  размерности нашей карты
            int height = MapTool.World.GetLength(0);
            int width = MapTool.World.GetLength(1);
            // Хз че и зачем
            int[,] dist = new int[height, width];
            Point[,] prev = new Point[height, width];

            // ВАЖНО: Инициализируем dist значением -1 Здесь короче весь массив заполняется -1, чтобы понимать, что мы эти клетки не посещали
            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    dist[i, j] = -1;
                }
            }
            // Очередь - это как список, но в котором у нас первый извлеченный элемент - это первый добавленный. Как реальная очередь
            Queue<Point> queue = new Queue<Point>();
            queue.Enqueue(new Point(startX, startY));
            // отмечаем точку, где моб сейчас, как 0 (т.е. нам нужно сделать 0 шагов, чтобы оказаться на ней, поэтому дистанция до нее 0)
            dist[startY, startX] = 0;
            // направления: вниз, вверх, влево, вправо
            int[] dx = { 0, 0, -1, 1 };
            int[] dy = { -1, 1, 0, 0 };

            while (queue.Count > 0) // пока у нас еще остались точки для обработки, ибо 0 - это наш старт
            {
                /*Визуализация:

    text
    Шаг 1: Обрабатываем старт(0,0)
    Очередь: [(0, 0)]
                    Достаем(0, 0), добавляем его соседей: (0, 1), (1, 0)
    Очередь: [(0, 1), (1, 0)]

    Шаг 2: Обрабатываем(0, 1)
    Достаем(0, 1), добавляем его соседей: (0, 2), (1, 1)
    Очередь: [(1, 0), (0, 2), (1, 1)]

    Шаг 3: Обрабатываем(1, 0)
    Достаем(1, 0), добавляем его соседей: (2, 0), (1, 1)(но(1, 1) уже в очереди)
    Очередь: [(0, 2), (1, 1), (2, 0)]

    Шаг 4: Обрабатываем(0, 2)
    Достаем(0, 2), добавляем(1, 2)
    Очередь: [(1, 1), (2, 0), (1, 2)]
    Мы обрабатываем не одну линию, а волну: сначала все точки на расстоянии 1, потом на расстоянии 2, и т.д. */
                // достали точку из очереди, чтобы ее использовать
                Point current = queue.Dequeue();
                // проверка на то, достигли ли мы искомой точки
                if (current.X == targetX && current.Y == targetY)
                    break;

                for (int i = 0; i < 4; i++)
                {
                    //здесь очередная проверка всех четырех соседних клеток
                    int nx = current.X + dx[i];
                    int ny = current.Y + dy[i];
                    // проверка на границы массива
                    if (nx >= 0 && nx < width && ny >= 0 && ny < height)
                    {
                        //проверка на то, что по клетке можно ходить. Если на какой-то клетке гг, то оно идет к нему или типо того. Без условия про Н...
                        //... при нахождении на одной линии с ГГ оно будет тупо ломаться и стоять
                        bool isWalkable = MapTool.World[ny, nx] == '_' || (MapTool.World[ny, nx] == 'H');
                        //проверка на то, можно ли пройти на клетку и то, посещена ли она. Ходить можно только если она -1
                        if (isWalkable && dist[ny, nx] == -1)  // -1 = не посещена
                        {
                            //в дистанции мы храним то, сколько вообще надо пройти, чтобы попасть на текущую проверяемую клетку. Поэтому переходя на следующую,...
                            //...мы увеличиваем дистанцию на 1. Т.е. у нас есть в памяти массив, похожий на карту, и мы в его элементах храним цифры, обозначающие...
                            //...дистанцию от стартовой точки до них
                            dist[ny, nx] = dist[current.Y, current.X] + 1;
                            //т.к. мы переходим на следующую клетку, текущая становится предыдущей
                            prev[ny, nx] = current;
                            //здесь мы добавляем соседей в очередь, чтобы продолжить волну от них, но позже (см объяснение выше)
                            queue.Enqueue(new Point(nx, ny));
                        }
                    }
                }
            }
            // найдя финальную точку, мы заканчиваем цикл и начинаем строить путь от финала, до старта благодаря записыванию prev...
            //... (для каждой точки указано, из какой мы в нее попали, чтобы вернуться к старту)

            // Восстанавливаем путь
            // лист с координатами точек, по которым проложена дорога от финала до старта
            List<Point> path = new List<Point>();
            if (dist[targetY, targetX] != -1)  // Если цель достижима
            {
                // начинаем с точки, где находится наша финалка
                Point current = new Point(targetX, targetY);
                // пока наша проверяемая точка не является стартовой, ибо мы идем обратно от финалки к старту
                while (!(current.X == startX && current.Y == startY))
                {
                    //добавляем точку в путь, логично
                    path.Add(current);
                    // т.к. мы идем в обратную сторону, то следуующая наша точка - эта та, из которой мы попали в эту
                    current = prev[current.Y, current.X];
                }
                //реверсим потому что как раз таки у нас путь идет от финалки к старту, а не наоборот
                path.Reverse();
            }

            return path;
        }

        /// <summary>
        /// Получение следующего шага по BFS пути
        /// </summary>
        static Point GetNextStep(Mob mob, int targetX, int targetY)
        {
            // Проверяем, не рядом ли герой (диагональ тоже считается). Если ГГ гдето тут, то моб его атакует
            int[] checkDx = { -1, -1, 0, 1, 1, 1, 0, -1 };
            int[] checkDy = { 0, -1, -1, -1, 0, 1, 1, 1 };
            //Провекра на ГГ вокруг моба
            for (int i = 0; i < 8; i++)
            {
                int nx = mob.x + checkDx[i];
                int ny = mob.y + checkDy[i];
                if (ny >= 0 && ny < MapTool.World.GetLength(0) && nx >= 0 && nx < MapTool.World.GetLength(1))
                {
                    if (MapTool.World[ny, nx] == 'H')
                    {
                        return new Point(mob.x, mob.y); // Стоим на месте, герой рядом
                    }
                }
            }

            // Ищем путь до цели
            List<Point> path = FindPath(mob.x, mob.y, targetX, targetY);
            // Че? А, ну типо если путь есть, то мы делаем первый шаг по нему
            if (path.Count > 0)
            {
                return path[0]; // Возвращаем первый шаг
            }

            return new Point(mob.x, mob.y); // Путь не найден, стоим на месте
        }


        // Мобы со скоростью выше 1 могут тупить из-за точки назначения
        /// <summary>
        /// Обновленная логика движения моба с BFS
        /// </summary>
        private void Move(Mob mob, int destinationX, int destinationY)
        {
            // 1. Обновляем destination
            mob.destinationX = destinationX;
            mob.destinationY = destinationY;

            // Двигаемся на moveDistans шагов
            for (int step = 0; step < mob.moveDistans; step++)
            {
                // Получаем следующий шаг по BFS
                Point nextStep = GetNextStep(mob, mob.destinationX, mob.destinationY);

                // Если нужно двигаться
                if (nextStep.X != mob.x || nextStep.Y != mob.y)
                {
                    // Проверяем, свободна ли клетка
                    if (MapTool.World[nextStep.Y, nextStep.X] == '_')
                    {
                        // Перемещаем моба
                        MapTool.World[nextStep.Y, nextStep.X] = mob.skin;
                        MapTool.World[mob.y, mob.x] = '_';
                        mob.x = nextStep.X;
                        mob.y = nextStep.Y;
                    }
                }
                else
                {
                    break; // Не можем двигаться дальше
                }
            }
        }

        // Проверка прямой видимости (упрощенная)
        public static bool HasLineOfSight(Mob mob, Person hero)
        {
            // Проверка диагонали
            if ((Math.Abs(hero.x - mob.x) <= 1 && Math.Abs(hero.y - mob.y) <= 1) && hero.skin == 'H')
                return true;

            // По горизонтали
            if (mob.y == hero.y && hero.skin == 'H')
            {
                int stepX = Math.Sign(hero.x - mob.x);
                for (int x = mob.x + stepX; x != hero.x; x += stepX)
                {
                    if (MapTool.World[mob.y, x] != '_' && MapTool.World[mob.y, x] != mob.skin)
                        return false;
                }
                return true;
            }

            // По вертикали
            if (mob.x == hero.x && hero.skin == 'H')
            {
                int stepY = Math.Sign(hero.y - mob.y);
                for (int y = mob.y + stepY; y != hero.y; y += stepY)
                {
                    if (MapTool.World[y, mob.x] != '_' && MapTool.World[y, mob.x] != mob.skin)
                        return false;
                }
                return true;
            }
            
            return false;
        }


        public void AI(Mob mob, Hero hero)
        {
            if (HP <= 3)
                Logging(Name, LogWarning.Warning, Name + " Near death");

            //Проверка на смерть моба
            if (HP <= 0)
            {
                PassiveList.IsTriggered(Triggers.OnDeath, mob, hero);
                if (HP <= 0)
                {
                    Logging(Name, LogWarning.Death, " ");
                    Death(hero, MapTool.World);
                    BlessingLogic.OnMobKilled(hero, mob, hero.isCritical);
                    //Spawn(out mob, room);
                    return;
                }
                Logging(Name, LogWarning.Warning, Name + " Risen from the dead");
            }
            bool Checkhit = Attack(hero, mob);
            if (HP <= 0)
            {
                PassiveList.IsTriggered(Triggers.OnDeath, mob, hero);
                if (HP <= 0)
                {
                    Death(hero, MapTool.World);
                    return;
                }
            }
            if (!Checkhit && HasLineOfSight(mob, hero))
            {
                Logging(Name, LogWarning.Sees, "Hero");
                mob.destinationX = hero.x;
                mob.destinationY = hero.y;
                Move(mob, mob.destinationX, mob.destinationY);
                return;
            }
            else if (!Checkhit)
            {
                if (x == mob.destinationX && y == mob.destinationY)
                {
                    do
                    {
                        mob.destinationX = random.Next(1, MapTool.World.GetLength(1) - 1);
                        mob.destinationY = random.Next(1, MapTool.World.GetLength(0) - 1);
                    }
                    while (MapTool.World[mob.destinationY, mob.destinationX] != '_');
                }
                //    mob.destinationX = random.Next(1, room.GetLength(1) - 2);
                //    mob.destinationY = random.Next(1, room.GetLength(0) - 2);
                //    Move(room, mob.destinationX, mob.destinationY);
                //}
                Move(mob, mob.destinationX, mob.destinationY);
            }
        }

        public static void RoundMob(Hero hero)
        {
            List<int> MobIsVisible = new List<int>();
            for (int i = hero.y - 5; i <= hero.y + 5; i++)
            {

                for (int j = hero.x - 5; j <= hero.x + 5; j++)
                {
                    for (int k = 0; k < listSkin.Length; k++)
                    {
                        if (MapTool.World[i, j] == listSkin[k])
                            for (int l = 0; l < listOfCurentMobs.Count; l++)
                            {
                                if (listOfCurentMobs[l].y == i && listOfCurentMobs[l].x == j)
                                {
                                    MobIsVisible.Add(l);

                                }
                            }
                    }

                }

            }

            for (int i = 0; i < listOfCurentMobs.Count; i++)
            {
                listOfCurentMobs[i].AI(listOfCurentMobs[i], hero);

            }
            for (int i = 0; i < MobIsVisible.Count; i++)
            {
                if (listOfCurentMobs[MobIsVisible[i]].HP <= 0)
                {
                    listOfCurentMobs.RemoveAt(MobIsVisible[i]);
                    break;
                }

            }
        }

    }


}
