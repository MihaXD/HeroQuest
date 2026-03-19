using System;
using System.Collections.Generic;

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
    internal class Mob
    {
        public string Name;
        public int HP;
        public int x;
        public int y;
        public int lowDamage;
        public int highDamage;
        public int armorClass;
        public char skin;
        private int moveDistans;
        private int attackDistans;
        public int EXPmin;
        public int EXPmax;
        private int tier;
        public string[] Passive;
        private int destinationX;
        private int destinationY;
        public static char[] listSkin = new char[] { 'S','Z','A','V','r','T','b','s','C','G','B','F','h','D','M','L'};

        public static List<Mob> list = new List<Mob>();

        private Mob List(MobID ID)
        {
            switch ((int)ID)
            {
                case 0:
                    Mob skelet = new Mob()
                    {
                        Name = "Skelet",
                        HP = 10,
                        armorClass = 10,
                        lowDamage = 1,
                        highDamage = 2,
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
                        lowDamage = 1,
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
                        armorClass = 7,
                        lowDamage = 1,
                        highDamage = 6,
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
                        HP = 50,
                        armorClass = 10,
                        lowDamage = 5,
                        highDamage = 10,
                        skin = 'V',
                        moveDistans = 1,
                        attackDistans = 1,
                        EXPmin = 15,
                        EXPmax = 30,
                        tier = 3,
                        Passive = new string[] { "Vampirism", "Undead", "Thrust", "Vampyr" }
                    };
                    return Vampyr;
                case 4:
                    Mob Thief = new Mob()
                    {
                        Name = "Thief",
                        HP = 10,
                        armorClass = 12,
                        lowDamage = 2,
                        highDamage = 2,
                        skin = 'T',
                        moveDistans = 1,
                        attackDistans = 1,
                        EXPmin = 1,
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
                        armorClass = 2,
                        lowDamage = 0,
                        highDamage = 1,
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
                        armorClass = 8,
                        lowDamage = 3,
                        highDamage = 6,
                        skin = 'G',
                        moveDistans = 1,
                        attackDistans = 1,
                        EXPmin = 6,
                        EXPmax = 10,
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
                        Passive = new string[] { "Dissolution" }
                    };
                    return Slime;
                case 9:
                    Mob RottedCorpse = new Mob()
                    {
                        Name = "Rotted Corpse",
                        HP = 11,
                        armorClass = 5,
                        lowDamage = 1,
                        highDamage = 3,
                        skin = 'r',
                        moveDistans = 0,
                        attackDistans = 1,
                        EXPmin = 2,
                        EXPmax = 4,
                        tier = 1,
                        Passive = new string[] { "Venomous", "Fragile" }
                    };
                    return RottedCorpse;
                case 10:
                    Mob Bat = new Mob()
                    {
                        Name = "Bat",
                        HP = 8,
                        armorClass = 12,
                        lowDamage = 1,
                        highDamage = 3,
                        skin = 'B',
                        moveDistans = 2,
                        attackDistans = 2,
                        EXPmin = 3,
                        EXPmax = 7,
                        tier = 2,
                        Passive = new string[] { "Thrust", "Double strike" }
                    };
                    return Bat;
                case 11:
                    Mob Fighter = new Mob()
                    {
                        Name = "Fighter",
                        HP = 15,
                        armorClass = 10,
                        lowDamage = 5,
                        highDamage = 5,
                        skin = 'F',
                        moveDistans = 1,
                        attackDistans = 1,
                        EXPmin = 6,
                        EXPmax = 10,
                        tier = 2,
                        Passive = new string[] { "Endurance", "Rich" }
                    };
                    return Fighter;
                case 12:
                    Mob Hunter = new Mob()
                    {
                        Name = "Hunter",
                        HP = 25,
                        armorClass = 13,
                        lowDamage = 3,
                        highDamage = 7,
                        skin = 'h',
                        moveDistans = 3,
                        attackDistans = 1,
                        EXPmin = 15,
                        EXPmax = 30,
                        tier = 3,
                        Passive = new string[] { "Stealer", "Double strike", "Hunter", "Thrust" }
                    };
                    return Hunter;
                case 13:
                    Mob Dragon = new Mob()
                    {
                        Name = "Dragon",
                        HP = 50,
                        armorClass = 10,
                        lowDamage = 5,
                        highDamage = 10,
                        skin = 'D',
                        moveDistans = 2,
                        attackDistans = 2,
                        EXPmin = 25,
                        EXPmax = 40,
                        tier = 3,
                        Passive = new string[] { "Double strike", "Two heads", "Dragon", "Dissolution"}
                    };
                    return Dragon;
                case 14:
                    Mob Mage = new Mob()
                    {
                        Name = "Mage",
                        HP = 20,
                        armorClass = 10,
                        lowDamage = 1,
                        highDamage = 13,
                        skin = 'M',
                        moveDistans = 1,
                        attackDistans = 3,
                        EXPmin = 20,
                        EXPmax = 45,
                        tier = 3,
                        Passive = new string[] { "Endurance", "Dissolution", "Thorns", "Explosive", "Fragile", "Thrust", "Mage"}
                    };
                    return Mage;
                case 15:
                    Mob Lex = new Mob()
                    {
                        Name = "L .E. X.",
                        HP = 100,
                        armorClass = 15,
                        lowDamage = 1,
                        highDamage = 25,
                        skin = 'L',
                        moveDistans = 1,
                        attackDistans = 3,
                        EXPmin = 999,
                        EXPmax = 999,
                        tier = 0,
                        Passive = new string[] { "Endurance", "Dissolution", "Thorns", "Explosive", "Fragile", "Thrust", "Undead", "Vampirism", "Venomous", "Tasty", "Rich", "Stealer", "Double strike", "LEX", "Mirror" }
                    };
                    return Lex;
                default:
                    return null;
            }

        }
        private Mob[] GetMobsByTier(int targetTier)
        {
            Array mobIDs = Enum.GetValues(typeof(MobID));
            List<Mob> result = new List<Mob>();

            foreach (MobID id in mobIDs)
            {
                Mob mob = new Mob().List(id);
                if (mob != null && mob.tier == targetTier)
                {
                    result.Add(mob);
                }
            }

            return result.ToArray();
        }

        private void Death(Hero hero, char[,] room)
        {
            Random rand = new Random();

            //Сбор статистики
            GameStats.killMob++;
            if (tier == 3)
            {
                GameStats.killBoss++;
                tier = 0;
            }
            switch (skin)
            {
                case 'S': // Skelet
                    GameStats.killSkelet++;
                    hero.EXP += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'Z': // Zombie
                    GameStats.killZombie++;
                    hero.EXP += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'A': // Archer
                    GameStats.killArcher++;
                    hero.EXP += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'V': // Vampyr
                    GameStats.killVampyr++;
                    hero.EXP += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'T': // Thief
                    GameStats.killThief++;
                    hero.EXP += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'C': // Creeper
                    GameStats.killCreeper++;
                    hero.EXP += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'b': // Lootbug 
                    GameStats.killLootbug++;
                    hero.EXP += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'G': // Ghoul
                    GameStats.killGhoul++;
                    hero.EXP += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 's': // Slime 
                    GameStats.killSlime++;
                    hero.EXP += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'r': // Rotted Corpse
                    GameStats.killRottedCorpse++;
                    hero.EXP += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'B': // Bat
                    GameStats.killBat++;
                    hero.EXP += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'F': // Fighter
                    GameStats.killFighter++;
                    hero.EXP += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'H': // Hunter
                    GameStats.killHunter++;
                    hero.EXP += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'D': // Dragon
                    GameStats.killDragon++;
                    hero.EXP += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'M': // Mage
                    GameStats.killMage++;
                    hero.EXP += rand.Next(EXPmin, EXPmax + 1);
                    break;
            }
            //Убираем моба с карты
            if (y != 0 && x != 0 )
            room[y, x] = '_';
        }

        public void Spawn(out Mob mob, int x1, int x2, int y1, int y2)
        {
            Random rand = new Random();
            //Рандомим моба
            //Проверка на босса
            /* if (gameStats.killMob % 45 == 0 && gameStats.killMob > 30)
                mob.List.vampyr;
            else
            {*/
            //if (hero.Trophy[0] == true && hero.Trophy[1] == true && hero.Trophy[2] == true && hero.Trophy[3] == true)
            //    mob = new Mob().List(MobID.Lex);
            if (GameStats.killMob % 25 == 0 && GameStats.killMob >= 50)
            {
                Mob[] moblist = GetMobsByTier(3);
                byte spawn = (byte)rand.Next(0, moblist.Length);
                mob = moblist[spawn];
            }
            else if (GameStats.killMob <= 35)
            {
                Mob[] moblist = GetMobsByTier(1);
                byte spawn = (byte)rand.Next(0, moblist.Length);
                mob = moblist[spawn];
            }
            else
            {
                Mob[] moblist = GetMobsByTier(2);
                byte spawn = (byte)rand.Next(0, moblist.Length);
                mob = moblist[spawn];
            }

            //if (spawn >= 40 && spawn < 70)
            //    mob = List(MobID.archer);
            //else if (spawn >= 70 && spawn < 100)
            //    mob = List(MobID.zombie);
            //else if (spawn == 100)
            //    mob = List(MobID.vampyr);
            //else
            //    mob = List(MobID.skelet);
            //}
            //Респавн моба
            while (true)
            {
                mob.y = rand.Next(y1, y2);
                mob.x = rand.Next(x1, x2);
                
                //Проверка на то свободно ли место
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
            Random rand = new Random();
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
                            if (MapTool.World[i, j] == hero.skin && HasLineOfSight(hero))
                            {
                                //Проверка КД
                                int diceCheck = (rand.Next(1, 21));
                                GameStats.enemyd20 = diceCheck;
                                if (diceCheck <= hero.BadLuck)
                                {
                                    int damage = rand.Next(lowDamage, highDamage + 1);
                                    GameStats.enemydamage = damage;
                                    mob.HP -= damage;
                                }
                                else if (diceCheck > hero.armorClass || diceCheck == 20)
                                {
                                    int damage = rand.Next(lowDamage, highDamage + 1);
                                    GameStats.enemydamage = damage;
                                    PassiveList.IsTriggered(Triggers.OnHit, mob, hero, damage);
                                    PassiveList.IsTriggeredHero(Triggers.OnDamageGainHero, mob, hero, damage);
                                    //Проверка крита
                                    if (diceCheck == 20)
                                        hero.HP -= damage * 2;
                                    else
                                        //Непосредственно атака
                                        hero.HP -= damage;
                                    // Прроверка на пассивку при попадании

                                }
                                return true;
                                //После того как был найден враг не важнр успешная атака или нет завершает ход
                            }
                            GameStats.enemydamage = 0;
                            GameStats.enemyd20 = 0;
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

        
        
            
        // Мобы со скоростью выше 1 могут тупить из-за точки назначения
        private void Move( int destinationX,int destinationY)
        {
            int[] dx = { 0, 0, -1, 1 };
            int[] dy = { -1, 1, 0, 0 };

            int bestDist = int.MaxValue;
            int bestDir = -1;

            for (int i = 0; i < 4; i++)
            {
                int nx = x + dx[i];
                int ny = y + dy[i];
                if (MapTool.World[ny, nx] == 'H')
                {
                    // Игрок прямо рядом - стоим на месте
                    return;
                }
            }

            for (int i = 0; i < 4; i++)
            {
                int nx = x + dx[i];
                int ny = y + dy[i];

                // Проверяем, что клетка в пределах карты и свободна
                if (nx >= 0 && nx < MapTool.World.GetLength(1) - 1 && ny >= 0 && ny < MapTool.World.GetLength(0) - 1 && MapTool.World[ny, nx] == '_')
                {
                    int dist = Math.Abs(destinationX - nx) + Math.Abs(destinationY - ny);
                    if (dist < bestDist)
                    {
                        bestDist = dist;
                        bestDir = i;
                    }
                }
            }

            if (bestDir != -1)
            {
                // Перемещаем моба в bestDir
                int newX = x + dx[bestDir];
                int newY = y + dy[bestDir];
                MapTool.World[newY, newX] = skin;
                MapTool.World[y, x] = '_';
                x = newX;
                y = newY;
            }
        }

        public bool HasLineOfSight(in Hero hero)
        {
            if (hero.skin == '0')
                return false;
            if (x == hero.x)
            {
                int stepX = Math.Sign(hero.x - x) ;
                for (int _x = x + stepX; _x != hero.x; _x += stepX)
                    if (MapTool.World[y, _x] != '_')
                        return false;
                return true;
            }
            else if (y == hero.y)
            {
                int stepY = Math.Sign(hero.y - y);
                for (int _y = y + stepY; _y != hero.y; _y += stepY)
                    if (MapTool.World[_y, x] != '_')
                        return false;
                return true;
            }
            return false; // не на одной линии – нет прямой видимости
        }

        public void AI(Mob mob, Hero hero, char[,] room)
        {
            Random random = new Random();
            
            //Проверка на смерть моба
            if (HP <= 0)
            {
                PassiveList.IsTriggered(Triggers.OnDeath, mob, hero);
                if (HP <= 0)
                {
                    Death(hero, room);
                    //Spawn(out mob, room);
                    return;
                }
            }
            bool Checkhit = Attack(hero, mob);
            if (!Checkhit && HasLineOfSight(hero))
            {
                mob.destinationX = hero.x;
                mob.destinationY = hero.y;
                for (int step = 0; step < mob.moveDistans; step++)
                {
                    Move(mob.destinationX, mob.destinationY);
                }
                return;
            }
            else if (!Checkhit)
            {
                if (x == mob.destinationX && mob.y == destinationY)
                {
                    do
                    {
                        mob.destinationX = random.Next(1, room.GetLength(1) - 1);
                        mob.destinationY = random.Next(1, room.GetLength(0) - 1);
                    }
                    while (room[mob.destinationY, mob.destinationX] == '#');
                }
                //    mob.destinationX = random.Next(1, room.GetLength(1) - 2);
                //    mob.destinationY = random.Next(1, room.GetLength(0) - 2);
                //    Move(room, mob.destinationX, mob.destinationY);
                //}
                for (int step = 0; step < mob.moveDistans; step++)
                {
                    Move(mob.destinationX, mob.destinationY);
                }
            }

        }

        public static void RoundMob(Hero hero)
        {
            List<int> MobInVisible = new List<int>();
            for (int i = hero.y - 5; i <= hero.y + 5; i++)
            {

                for (int j = hero.x - 5; j <= hero.x + 5; j++)
                {
                    for (int k = 0; k < listSkin.Length; k++)
                    {
                        if (MapTool.World[i, j] == listSkin[k])
                            for (int l = 0; l < list.Count; l++)
                            {
                                if (list[l].y == i && list[l].x == j)
                                {
                                    MobInVisible.Add(l);

                                }
                            }
                    }

                }

            }

            for (int i = 0; i < MobInVisible.Count; i++)
            {
                list[MobInVisible[i]].AI(list[MobInVisible[i]], hero, MapTool.World);

            }
            for (int i = 0; i < MobInVisible.Count; i++)
            {
                if (list[MobInVisible[i]].HP <= 0)
                {
                    list.RemoveAt(MobInVisible[i]);
                    break;
                }

            }
        }

    }


}
