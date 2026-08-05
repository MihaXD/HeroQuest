using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyGame
{
    static class BlessingLogic
    {
        // Вызывается в конце каждого раунда
        public static void OnRoundEnd(Hero hero)
        {
            Random Random = new Random();
            if (GameStats.CurrentBlessing == BlessingType.SpiritOfLife)
            {
                // Дух жизни: восстанавливает HP как зелье лечения
                int healAmount = Random.Next (2, 9) + 2;
                hero.HP = Math.Min(hero.HP + healAmount, hero.HPmax);
                int mindamagebuff = hero.lowDamage + 1;
                if (hero.HP >= hero.HPmax)
                    hero.lowDamage = Math.Min(mindamagebuff, hero.highDamage);
            }
        }

        // Вызывается при убийстве моба (в Mob.Death)
        public static void OnMobKilled(Hero hero, Mob mob, bool isCritical)
        {
            Random Random = new Random();
            if (GameStats.CurrentBlessing == BlessingType.Mercenary && isCritical)
            {
                // Наемник: бонусное золото при критическом убийстве
                int bonusGold = mob.EXPmax - mob.EXPmin; // Разница между мин и макс наградой за противника
                hero.Money += bonusGold;
            }
            if (GameStats.CurrentBlessing == BlessingType.Bloodlust)
            {
                hero.HPmax += Random.Next(1,3);
                int Blood = Random.Next(2, 7);
                if (hero.HP + Blood <= hero.HPmax)
                {
                    hero.HP += Blood;
                }
                else
                {
                    hero.HP = hero.HPmax;
                }
            }
        }

        // Вызывается, когда герой должен умереть (HP <= 0)
        public static bool OnDeathPrevention(Hero hero)
        {
            if (GameStats.CurrentBlessing == BlessingType.FalseImmortality && !GameStats.BlessingUsed)
            {
                // Ложное бессмертие: первая смерть предотвращается
                int halfMaxHP = hero.HPmax / 2;
                int goldSpent = hero.Money;

                // Сколько HP восстановить
                int restoreHP = Math.Max(halfMaxHP, goldSpent);
                restoreHP = Math.Min(restoreHP, hero.HPmax);

                hero.HP = restoreHP;
                hero.Money = 0;
                GameStats.BlessingUsed = true;

                return true; // Смерть предотвращена
            }
            return false; // Смерть не предотвращена
        }

        //Лечение при попадании для Bloodlust
        public static int HealForBL(Hero hero)
        {
            Random Random = new Random();
            if (GameStats.CurrentBlessing == BlessingType.Bloodlust)
            {
                int Blood = Random.Next(1, 5);
                if (hero.HP + Blood <= hero.HPmax)
                {
                    hero.HP += Blood;
                }
                else
                {
                    hero.HP = hero.HPmax;
                }
            }
            return 0;
        }

        // Вызывается при расчёте урона героя
        public static int GetDamageBonusForDE(Hero hero)
        {
            if (GameStats.CurrentBlessing == BlessingType.DeathEdge)
            {
                // Граница смерти: бонус к урону в зависимости от HP
                int DamageBuffDE = (hero.HPmax - hero.HP) / 5;
                return DamageBuffDE;
            }
            return 0;
        }

        public static int GetRollBuffForDE(Hero hero)
        {
            if (GameStats.CurrentBlessing == BlessingType.DeathEdge)
            {
                // Граница смерти: бонус к попаданию в зависимости от HP
                if (hero.HPmax / 4 >= hero.HP)
                    return 2;
                else if (hero.HPmax / 2 >= hero.HP)
                    return 1;
            }
            return 0;
        }

        public static void SOLDebuff ()
        {
            Random Random = new Random();
            if (GameStats.CurrentBlessing == BlessingType.SpiritOfLife)
                Cost.HealPotion = (Random.Next(1, 5));
        }

        // Вызывается при получении урона героем
        public static int GetDamageReductionForDE(Hero hero)
        {
            if (GameStats.CurrentBlessing == BlessingType.DeathEdge)
            {
                // Граница смерти: уменьшение урона в зависимости от убитых боссов
                return GameStats.killBoss + 1; // -1 урона за каждого босса
            }
            return 0;
        }
        public static void BlessingDebuff (Hero hero)
        {
            switch (GameStats.CurrentBlessing)
            {
                case BlessingType.Mercenary:
                    {
                        hero.CritChance++;
                        Cost.UpgradeCritChance += Cost.UpgradeCritChance;
                        hero.highDamage += 2;
                        Cost.UpgradeDamage += Cost.UpgradeDamage;
                        hero.lowDamage += 2;
                        hero.FailChance++;
                        Cost.UpgradeFailChance += Cost.UpgradeFailChance;
                        Cost.RaiseCost(1);
                        break;
                    }
                case BlessingType.DeathEdge:
                    {
                        hero.HPmax += 5;
                        hero.Money -= 5;
                        Cost.HealPotion++;
                        break;
                    }
                case BlessingType.SpiritOfLife:
                    {
                        hero.HPmax = 15;
                        hero.HP = 15;
                        break;
                    }
                case BlessingType.Bloodlust:
                    {
                        hero.HPmax -= 5;
                        hero.HP /= 2;
                        Cost.HealPotion += 8;
                        Cost.UpgradeHPmax = 999;
                        break;
                    }
                default:
                    {
                        break;
                    }
            }
        }
        public static void DEDebuff(Hero hero)
        {
            if (GameStats.CurrentBlessing == BlessingType.DeathEdge)
            {
                hero.HP = hero.HPmax / 2;
            }
        }
    }
}