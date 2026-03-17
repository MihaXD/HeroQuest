using System;

namespace MyGame
{
    enum MobID
    {
        skelet = 0,
        zombie = 1,
        archer = 2,
        vampyr = 3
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
        public int moveDistans;
        public int attackDistans;
        public int EXPmin;
        public int EXPmax;
        public bool isBoss;
        public string[] Passive;
        private int destinationX;
        private int destinationY;
        public static char[] listSkin = new char[] { 'S','Z','A','V'};


        private Mob List(MobID ID)
        {
            switch ((int)ID)
            {
                case 0:
                    Mob skelet = new Mob()
                    {
                        Name = "Skelet",
                        HP = 10,
                        armorClass = 9,
                        lowDamage = 1,
                        highDamage = 3,
                        skin = 'S',
                        moveDistans = 1,
                        attackDistans = 1,
                        EXPmin = 2,
                        EXPmax = 4,
                        isBoss = false,
                        Passive = new string[] { "" }
                    };
                    return skelet;
                case 1:
                    Mob zombie = new Mob()
                    {// 2-4 5
                        Name = "Zombie",
                        HP = 15,
                        armorClass = 5,
                        lowDamage = 2,
                        highDamage = 3,
                        skin = 'Z',
                        moveDistans = 1,
                        attackDistans = 1,
                        EXPmin = 4,
                        EXPmax = 6,
                        isBoss = false,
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
                        isBoss = false,
                        Passive = new string[] { "" }
                    };
                    return archer;
                case 3:
                    Mob Vampyr = new Mob()
                    {
                        Name = "Vampyr",
                        HP = 50,
                        armorClass = 10,
                        lowDamage = 5,
                        highDamage = 15,
                        skin = 'V',
                        moveDistans = 1,
                        attackDistans = 1,
                        EXPmin = 20,
                        EXPmax = 35,
                        isBoss = true,
                        Passive = new string[] { "Vampirism" }
                    };
                    return Vampyr;

                default:
                    return null;
            }
        }

        private void Death(Person hero, Stats gameStats, char[,] room)
        {
            Random rand = new Random();

            //Сбор статистики
            gameStats.killMob++;
            switch (skin)
            {
                case 'S':
                    gameStats.killSkelet++;
                    hero.EXP += rand.Next(EXPmin, EXPmax + 1);
                    break;

                case 'Z':
                    gameStats.killZombie++;
                    hero.EXP += rand.Next(EXPmin, EXPmax + 1);
                    break;
                case 'A':
                    gameStats.killArcher++;
                    hero.EXP += rand.Next(EXPmin, EXPmax + 1);
                    break;
            }
            //Убираем моба с карты
            room[y, x] = '_';
        }

        public void Spawn(out Mob mob, char[,] room, int x1, int x2, int y1, int y2)
        {
            Random rand = new Random();
            //Рандомим моба
            //Проверка на босса
            /* if (gameStats.killMob % 45 == 0 && gameStats.killMob > 30)
                mob.List.vampyr;
            else
            {*/
            byte spawn = (byte)rand.Next(1, 101);
            if (spawn > 45)
                mob = List(MobID.skelet);
            else if (spawn > 75)
                mob = List(MobID.zombie);
            else
                mob = List(MobID.archer);
            //}
            //Респавн моба
            while (true)
            {
                mob.y = rand.Next(y1, y2);
                mob.x = rand.Next(x1, x2);
                
                //Проверка на то свободно ли место
                if (room[mob.y, mob.x] == '_')
                {
                    room[mob.y, mob.x] = mob.skin;
                    mob.destinationX = mob.x;
                    mob.destinationY = mob.y;
                    return;
                }
            }
            
        }

        private bool Attack(Person hero, char[,] room)
        {
            Random rand = new Random();
            //Проверка области атаки 2 ным циклом
            for (int i = y - attackDistans; i <= y + attackDistans; i++)
            {
                for (int j = x - attackDistans; j <= x + attackDistans; j++)
                {
                    //Проверка обьекта на скин героя
                    if (room[i, j] == hero.skin)
                    {
                        //Проверка КД
                        byte diceCheck = (byte)(rand.Next(1, 21));
                        if (diceCheck > hero.armorClass || diceCheck == 20)
                        {
                            int damage = rand.Next(lowDamage, highDamage + 1);
                            //isTriggered(Triggers.OnHit, mob, hero, damage);
                            //Проверка крита
                            if (diceCheck == 20)
                                hero.HP -= damage * 2;
                            else
                                //Непосредственно атака
                                hero.HP -= damage;
                            // Прроверка на пассивку при попадании

                        }
                        //После того как был найден враг не важнр успешная атака или нет завершает ход
                        return true;
                    }
                }
            }
            return false;
        }

        private void Move(char[,] room, int destinationX,int destinationY)
        {
            int[] dx = { 0, 0, -1, 1 };
            int[] dy = { -1, 1, 0, 0 };

            int bestDist = int.MaxValue;
            int bestDir = -1;

            for (int i = 0; i < 4; i++)
            {
                int nx = x + dx[i];
                int ny = y + dy[i];
                // Проверяем, что клетка в пределах карты и свободна
                if (nx >= 0 && nx < room.GetLength(1) - 1 && ny >= 0 && ny < room.GetLength(0) - 1 && room[ny, nx] == '_')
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
                room[newY, newX] = skin;
                room[y, x] = '_';
                x = newX;
                y = newY;
            }
        }

        bool HasLineOfSight(in Person hero,in char[,] room, int range = 1)
        {
            if (x == hero.x)
            {
                int stepY = Math.Sign(hero.y - y) * range;
                for (int _y = y + stepY; _y != hero.y; _y += stepY)
                    if (room[_y, x] != '_')
                        return false;
                return true;
            }
            else if (y == hero.y)
            {
                int stepX = Math.Sign(hero.x - x) * range;
                for (int _x = x + stepX; _x != hero.x; _x += stepX)
                    if (room[y, _x] != '_')
                        return false;
                return true;
            }
            return false; // не на одной линии – нет прямой видимости
        }

        public void AI(Mob mob, Person hero, Stats gameStats, char[,] room)
        {
            Random random = new Random();
            
            //Проверка на смерть моба
            if (HP <= 0)
            {
                //Game.isTriggered(Triggers.OnDeath, mob, hero);
                if (HP <= 0)
                {
                    Death(hero, gameStats, room);
                    //Spawn(out mob, room);
                    return;
                }
            }

            bool AttackIsSuccess = Attack(hero, room);

            if (!AttackIsSuccess && HasLineOfSight(hero, room))
            {
                mob.destinationX = hero.x;
                mob.destinationY = hero.y;
                Move(room, hero.x, hero.y);
                return;
            }
            else if (!AttackIsSuccess)
            {
                if (x == mob.destinationX && mob.y == destinationY)
                {
                    mob.destinationX = random.Next(5, room.GetLength(1) - 6);
                    mob.destinationY = random.Next(5, room.GetLength(0) - 6);
                    Move(room, mob.destinationX, mob.destinationY);
                }
                else
                {
                    Move(room, mob.destinationX, mob.destinationY);
                }
            }

        }

    }


}
