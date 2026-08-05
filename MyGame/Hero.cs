using System;
using System.Collections.Generic;

namespace MyGame
{
    internal class Hero : Person
    {
        readonly static Random Random = new Random();

        public int HPmax;
        public int Money;
        public int BadLuck;
        public int FailChance;
        public int BreakthroughArmor;
        public int CritChance;
        public bool isCritical;

        public static List<Hero> list = new List<Hero>()
        {
            new Hero()
            {
                Name = "Hero",
                lowDamage = 2,
                highDamage = 4,
                armorClass = 9,
                CritChance = 0,
                BreakthroughArmor = -1,
                HP = 20,
                HPmax = 20,
                skin = 'H',
                Money = 25,
                moveDistans = 1,
                attackDistans = 1,
                Passive = new string[] { "" },
                BadLuck = 1,
                FailChance = 10,
                isCritical = false
            }
        };

        public void Reset()
        {
            lowDamage = 2;
            highDamage = 4;
            armorClass = 9;
            CritChance = 0;
            BreakthroughArmor = -1;
            HP = 20;
            HPmax = 20;
            skin = 'H';
            Money = 25;
            moveDistans = 1;
            attackDistans = 1;
            Passive = new string[] { "" };
            BadLuck = 1;
            FailChance = 10;
        }

        public void Move(int targetX, int targetY, Hero hero)
        {
            // Вычисляем направление движения
            int deltaX = Math.Sign(targetX - this.x); // -1, 0 или 1
            int deltaY = Math.Sign(targetY - this.y); // -1, 0 или 1

            // Двигаемся на moveDistans шагов
            for (int step = 0; step < hero.moveDistans; step++)
            {
                int newX = this.x + deltaX;
                int newY = this.y + deltaY;

                // Проверяем границы карты
                if (newY < 0 || newY >= MapTool.World.GetLength(0) ||
                    newX < 0 || newX >= MapTool.World.GetLength(1))
                    break;

                // Проверяем, свободна ли клетка
                if (MapTool.World[newY, newX] == '_')
                {
                    // Перемещаем героя
                    MapTool.World[newY, newX] = skin;
                    MapTool.World[this.y, this.x] = '_';
                    this.x = newX;
                    this.y = newY;
                }
                else
                {
                    // Встретили препятствие — останавливаемся
                    break;
                }
            }

            FailStealth(hero);
        }
        public void Stealth(Hero hero)
        {

            if (skin == 'H')
            {
                if (Random.Next(1, 21) > 2+FailChance)
                {
                    Logging(Name, LogWarning.Invisible, Name + " going dark");
                    skin = '0';
                    hero.moveDistans = 2;
                }
            }
            else
            {
                Logging(Name, LogWarning.Warning, Name + " Visible again");
                skin = 'H';
                hero.moveDistans = 1;
            }
            MapTool.World[y, x] = skin;
            return;
        }

        private void FailStealth(Hero hero)
        {
            if (skin != 'H')
            {
                if (Random.Next(1, 21) < 4+FailChance)
                {
                    Logging(Name, LogWarning.Warning, Name + " Visible again");
                    skin = 'H';
                    MapTool.World[y, x] = skin;
                    hero.moveDistans = 1;
                }
            }
        }

        //Алгоритм битв
        public static void FightMob(Hero hero)
        {

            //Сразу прокинул д20 чтобы каждый шаг цикла не считать его
            int d20 = Random.Next(1, 21) + BlessingLogic.GetRollBuffForDE (hero);
            GameStats.yourd20 = d20;
            int HiddenCrit = 0;
            if (hero.skin == '0')
                HiddenCrit = Random.Next (1,3);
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
                        int damage = Random.Next(hero.lowDamage, hero.highDamage) + BlessingLogic.GetDamageBonusForDE (hero);
                        if (Random.Next(1, 101) <= hero.FailChance)
                        {
                            hero.Logging(hero.Name, LogWarning.Attack, "Himself");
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
                                hero.Logging(hero.Name, LogWarning.Attack, "Deals a critical hit to " + Mob.listOfCurentMobs[index].Name);
                                Mob.listOfCurentMobs[index].HP -= damage * 2;
                                hero.isCritical = true;
                                BlessingLogic.HealForBL(hero);
                            }
                            else
                            {
                                hero.Logging(hero.Name, LogWarning.Attack, "Deals damage to " + Mob.listOfCurentMobs[index].Name);
                                Mob.listOfCurentMobs[index].HP -= damage;
                            }
                        }
                        if (hero.skin != 'H')
                        {
                            hero.skin = 'H';
                            MapTool.World[hero.y, hero.x] = hero.skin;
                            hero.moveDistans = 1;
                        }
                        else
                            hero.Logging(hero.Name, LogWarning.Attack, "Missed");
                        return;
                    }

                }
            }
        }
    }
}
