using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyGame
{
    internal class Hero
    {
        static Random Random = new Random();

        public string Name;
        public int HP;
        public int HPmax;
        public int x;
        public int y;
        public int lowDamage;
        public int BreakthroughArmor;
        public int CritChance;
        public int highDamage;
        public int armorClass;
        public int EXP;
        public char skin;
        public int moveDistans;
        public int attackDistans;
        public bool[] Trophy;
        public string[] Passive;
        public int BadLuck;
        public int FailChance;

        public void Move(int x, int y)
        {
            if (MapTool.World[y, x] == '_')
            {
                MapTool.World[y, x] = skin;
                MapTool.World[this.y, this.x] = '_';
                this.x = x;
                this.y = y;
            }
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
                            for (int l = 0; l < Mob.list.Count; l++)
                            {
                                if (Mob.list[l].y == i && Mob.list[l].x == j)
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
                        else if ((d20 + hero.BreakthroughArmor) >= Mob.list[index].armorClass)
                        {
                            PassiveList.IsTriggeredHero(Triggers.OnHitHero, Mob.list[index], hero, damage);
                            GameStats.yourdamage = damage;
                            PassiveList.IsTriggered(Triggers.OnDamageGain, Mob.list[index], hero, damage);
                            if (d20 >= 20 - hero.CritChance - HiddenCrit)
                            {
                                Mob.list[index].HP -= damage * 2;
                            }
                            else
                            {
                                Mob.list[index].HP -= damage;
                            }
                        }
                        return;
                    }

                }
            }
        }
    }
}
