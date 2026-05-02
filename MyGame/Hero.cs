using System;
using System.Collections.Generic;

namespace MyGame
{
    internal class Hero : Person
    {
        readonly static Random Random = new Random();

        public int HPmax;
        public int EXP;
        public int BadLuck;
        public int FailChance;
        public int BreakthroughArmor;
        public int CritChance;

        public static List<Hero> list = new List<Hero>()
        {
            new Hero()
            {
                Name = "Hero",
                lowDamage = 2,
                highDamage = 4,
                armorClass = 9,
                CritChance = 0,
                BreakthroughArmor = -2,
                HP = 15,
                HPmax = 15,
                skin = 'H',
                EXP = 30,
                moveDistans = 1,
                attackDistans = 1,
                Passive = new string[] { "" },
                BadLuck = 1,
                FailChance = 10
            }
        };

        public void Reset()
        {
            lowDamage = 2;
            highDamage = 4;
            armorClass = 9;
            CritChance = 0;
            BreakthroughArmor = -2;
            HP = 15;
            HPmax = 15;
            skin = 'H';
            EXP = 30;
            moveDistans = 1;
            attackDistans = 1;
            Passive = new string[] { "" };
            BadLuck = 1;
            FailChance = 10;
        }

        public void Move(int x, int y)
        {
            if (MapTool.World[y, x] == '_')
            {
                MapTool.World[y, x] = skin;
                MapTool.World[this.y, this.x] = '_';
                this.x = x;
                this.y = y;
            }
            FailStealth();
        }
        public void Stealth()
        {

            if (skin == 'H')
            {
                if (Random.Next(1, 21) > FailChance / 2)
                    skin = '0';
            }
            else
                skin = 'H';
            MapTool.World[y, x] = skin;
            return;
        }

        private void FailStealth()
        {
            if (skin != 'H')
            {
                if (Random.Next(1, 21) < FailChance)
                {
                    skin = 'H';
                    MapTool.World[y, x] = skin;
                }
            }
        }

        //Алгоритм битв
        public static void FightMob(Hero hero)
        {

            //Сразу прокинул д20 чтобы каждый шаг цикла не считать его
            int d20 = Random.Next(1, 21);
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
                    for (int k = 0; k < Mob.listSkin.Length; k++)
                    {
                        if (MapTool.World[i, j] == Mob.listSkin[k])
                            for (int l = 0; l < Mob.listOfCurentMobs.Count; l++)
                            {
                                if (Mob.listOfCurentMobs[l].y == i && Mob.listOfCurentMobs[l].x == j)
                                {
                                    index = l;
                                    isMob = true;
                                }
                            }
                    }
                    //Проверка на наличие в территоррии врага и сразу на пробитие

                    if (isMob)
                    {
                        int damage = Random.Next(hero.lowDamage, hero.highDamage);
                        if (Random.Next(1, 101) <= hero.FailChance)
                        {
                            GameStats.yourdamage = damage;
                            hero.HP -= damage / 2;
                        }
                        else if ((d20 + hero.BreakthroughArmor) >= Mob.listOfCurentMobs[index].armorClass)
                        {
                            PassiveList.IsTriggeredHero(Triggers.OnHitHero, Mob.listOfCurentMobs[index], hero, damage);
                            GameStats.yourdamage = damage;
                            PassiveList.IsTriggered(Triggers.OnDamageGain, Mob.listOfCurentMobs[index], hero, damage);
                            if (d20 >= 20 - hero.CritChance - HiddenCrit)
                            {
                                Mob.listOfCurentMobs[index].HP -= damage * 2;
                            }
                            else
                            {
                                Mob.listOfCurentMobs[index].HP -= damage;
                            }
                        }
                        return;
                    }

                }
            }
        }
    }
}
