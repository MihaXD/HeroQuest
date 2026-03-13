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
            Spawn(room);
        }

        public Mob Spawn(char[,] room)
        {
            Random rand = new Random();
            Mob mob = new Mob();
            //Рандомим моба
            //Проверка на босса
            /* if (gameStats.killMob % 45 == 0 && gameStats.killMob > 30)
                mob = list.Vampyr;
            else
            {*/
            byte spawn = (byte)rand.Next(1, 101);
            if (spawn > 45)
                mob.List(MobID.skelet);
            else if (spawn > 75)
                mob.List(MobID.zombie);
            else
                mob.List(MobID.archer);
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
                    return mob;
                }
            }
        }

        private void Attack(Person hero, char[,] room)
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
                        return;
                    }
                }
            }
        }

        private void Move(char[,] room, int NextY, int NextX)
        {
            if (room[NextY, NextX] == '_')
            {
                room[NextY, NextX] = skin;
                room[y, x] = '_';
                x = NextX;
                y = NextY;
            }
        }

        public void AI(Person hero, Stats gameStats, char[,] room)
        {
            //Проверка на смерть моба
            if (HP <= 0)
            {
                //Game.isTriggered(Triggers.OnDeath, mob, hero);
                if (HP <= 0)
                {
                    Death(hero, gameStats, room);
                    Spawn(room);
                    return;
                }
            }

        }

    }



}
