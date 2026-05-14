using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyGame
{
    public enum Triggers  //здесь все триггеры, определяющие, что будет вызывать срабатывание пассивок
        //в будущем будут заменены ивентами
    {
        OnHit, //при попадании моба по кому-нибудь
        OnDamageGain, //при получении дамага мобом
        OnDeath, // при смерти моба
        OnHitHero, //при попадании гг
        OnDamageGainHero //при получении дамага ггг
    }

    public class Passives // в пассивках хранится название и триггер
    {
        public string Name;
        public Triggers Conditions;
    }
    internal class PassiveList
    {
        public Passives[] Ability = new Passives[] // просто список ВСЕХ пассивок
        {
             new Passives()
             {
                 Name = "Undead",
                 Conditions = Triggers.OnDeath
             },
            new Passives()
            {
            Name = "Explosive",
            Conditions = Triggers.OnDeath
            },
            new Passives()
            {
            Name = "Vampirism",
            Conditions = Triggers.OnHit
            },
            new Passives()
            {
            Name = "Venomous",
            Conditions = Triggers.OnDeath
            },
            new Passives()
            {
            Name = "Rich",
            Conditions = Triggers.OnDeath
            },
            new Passives()
            {
            Name = "Tasty",
            Conditions = Triggers.OnDeath
            },
            new Passives()
            {
            Name = "Stealer",
            Conditions = Triggers.OnHit
            },
            new Passives()
            {
            Name = "Thrust",
            Conditions = Triggers.OnHit
            },
            new Passives()
            {
            Name = "Double strike",
            Conditions = Triggers.OnHit
            },
            new Passives()
            {
            Name = "Dissolution",
            Conditions = Triggers.OnHit
            },
            new Passives()
            {
            Name = "Thorns",
            Conditions = Triggers.OnDamageGain
            },
            new Passives()
            {
            Name = "Endurance",
            Conditions = Triggers.OnDamageGain
            },
            new Passives()
            {
            Name = "Fragile",
            Conditions = Triggers.OnDamageGain
            },
            new Passives()
            {
            Name = "Vampyr",
            Conditions = Triggers.OnDeath
            },
            new Passives()
            {
            Name = "Hunter",
            Conditions = Triggers.OnDeath
            },
            new Passives()
            {
            Name = "Dragon",
            Conditions = Triggers.OnDeath
            },
            new Passives()
            {
            Name = "Mage",
            Conditions = Triggers.OnDeath
            },
            new Passives()
            {
            Name = "ThrustHero",
            Conditions = Triggers.OnHitHero
            },
            new Passives()
            {
            Name = "ThornsHero",
            Conditions = Triggers.OnDamageGainHero
            },
            new Passives()
            {
            Name = "FragileHero",
            Conditions = Triggers.OnDamageGainHero
            },
            new Passives()
            {
            Name = "Greed",
            Conditions = Triggers.OnHitHero
            },
            new Passives()
            {
            Name = "LEX",
            Conditions = Triggers.OnDeath
            },
            new Passives()
            {
            Name = "Mirror",
            Conditions = Triggers.OnDamageGain
            },
            new Passives()
            {
            Name = "Emergency",
            Conditions = Triggers.OnDamageGain
            },
            new Passives()
            {
            Name = "EmergencyHero",
            Conditions = Triggers.OnDamageGainHero
            },
            new Passives()
            {
            Name = "Money bag",
            Conditions = Triggers.OnDamageGain
            },
        };
        static string[] AddPassive(Hero hero, string newPassive) //метод для добавления пассивок герою
        {
            // Проверяем, есть ли уже такая пассивка
            for (int i = 0; i < hero.Passive.Length; i++)
            {
                if (hero.Passive[i] == newPassive)
                    return hero.Passive;  // Уже есть — ничего не делаем
            }

            // Создаём новый массив на 1 больше
            string[] result = new string[hero.Passive.Length + 1];

            // Копируем все старые пассивки
            for (int i = 0; i < hero.Passive.Length; i++)
            {
                result[i] = hero.Passive[i];
            }

            // Новую пассивку кладём в последнюю ячейку
            result[hero.Passive.Length] = newPassive;

            return result;
        }
        public List<Passives> CheckPassive(Mob mob, Triggers Condition) //чеккер пассивок у мобов
        {
            List <Passives> Checked = new List<Passives> (); 
            for (int i = 0; i < mob.Passive.Length; i++)
            {
                string name = mob.Passive[i]; //берет название пассивки
                foreach (Passives Passive in Ability) //ищет по имени эту пассивку в базе данных
                {
                    if (Passive.Name == name)
                        if (Condition == Passive.Conditions)
                            Checked.Add (Passive); //если она найдена и ее триггер соответсвует сработанному, он добавляется в список
                }
            }
                return Checked; // итоговый список
        }

        public List<Passives> CheckPassive(Hero hero, Triggers Condition) // то же самое, но для гг
        {
            List<Passives> Checked = new List<Passives>();
            for (int i = 0; i < hero.Passive.Length; i++)
            {
                string name = hero.Passive[i];
                foreach (Passives Passive in Ability)
                {
                    if (Passive.Name == name)
                        if (Condition == Passive.Conditions)
                            Checked.Add(Passive);
                }
            }
            return Checked;
        }

        public static void IsTriggeredHero(Triggers Trigger, Mob mob, Hero hero, int damage = 0) 
            // этот алгоритм активирует все методы, соответвующие триггеру, которые и будут активировать пассивки
        {
                if (hero?.Passive == null)
                    return;
                PassiveList List = new PassiveList();
                List<Passives> passives = List.CheckPassive(hero, Trigger);
                bool OnHitActivated, OnDamageActivated;
                OnHitActivated = false;
                OnDamageActivated = false;
            //мы должны добавить эти две булевые переменные, чтобы у нас не было бесконечной активации...
            //...из-за того что и тут, и в методе активации у нас список пассивок прогоняется с нуля...
            //говоря короче, этот метод сигнализирует методам, что их триггер сработал, делая это строго один раз за триггер одного типа
                foreach (Passives p in passives)
                {
                    switch (p.Conditions)
                    {
                        case Triggers.OnHitHero:
                        if (!OnHitActivated)
                        {
                            OnHitHeroActivation(mob, hero, ref damage);
                            OnHitActivated = true;
                        }
                            break;
                        case Triggers.OnDamageGainHero:
                        if (!OnDamageActivated)
                        {
                            OnDamageGainHeroActivation(mob, hero, ref damage);
                            OnDamageActivated = true;
                        }
                            break;
                    }
                }
            }

        public static void IsTriggered(Triggers Trigger, Mob mob, Hero hero, int damage = 0) //тот же метод, но для мобов
        {
                if (mob?.Passive == null)
                    return;
                PassiveList List = new PassiveList();
                List<Passives> passives = List.CheckPassive(mob, Trigger);
            bool OnDeathActivated, OnHitActivated, OnDamageActivated;
            OnDeathActivated = false;
            OnHitActivated = false;
            OnDamageActivated = false;
                foreach (Passives p in passives)
                {
                    switch (p.Conditions)
                    {
                        case Triggers.OnDeath:
                        if (OnDeathActivated == false)
                        {
                            OnDeathActivation(mob, hero);
                            OnDeathActivated = true;
                        }
                            break;
                        case Triggers.OnHit:
                        if (OnHitActivated == false)
                        {
                            OnHitActivation(mob, hero, ref damage);
                            OnHitActivated = true;
                        }
                            break;
                        case Triggers.OnDamageGain:
                        if (OnDamageActivated == false)
                        {
                            OnDamageGainActivation(mob, hero, ref damage);
                            OnDamageActivated = true;
                        }
                            break;
                    }
                }
                return;

        }

        static void OnDeathActivation(Mob mob, Hero Hero) //активация при смерти моба
        {
            bool near = Mob.HasLineOfSight(mob, Hero);
            Random rand = new Random();
            for (int i = 0; i < mob.Passive.Length; i++)
            {
                switch (mob.Passive[i])
                {
                    case "Undead":
                        if (rand.Next(1, 21) >= 8 - mob.HP)
                            mob.HP = 1;
                        break;
                    case "LEX":
                        GameStats.win = true;
                        break;
                    case "Explosive":
                        if (near) {
                            if (rand.Next(1, 21) >= Hero.armorClass)
                                Hero.HP -= rand.Next (5, 8);
                            else
                                Hero.HP -= rand.Next(1, 5);
                        }
                        break;
                    case "Venomous":
                        if (near)
                        {
                            if (rand.Next (1, Hero.HPmax) > Hero.HP)
                                Hero.HPmax -= rand.Next(0, 4);
                        }
                        break;
                    case "Rich":
                        Hero.Money += rand.Next(mob.EXPmin, mob.EXPmax + 1);
                        break;
                    case "Tasty":
                        Hero.HP += rand.Next(mob.EXPmin, mob.EXPmax);
                        break;
                    case "Vampyr":
                        GameStats.Trophy[0] = true;
                        Hero.Passive = AddPassive(Hero, "ThrustHero");
                        Hero.Passive = AddPassive(Hero, "FragileHero");
                        break;
                    case "Hunter":
                        Cost.UpgradeCritChance /= 2;
                        Cost.UpgradeBreakthroughArmor /= 2;
                        Cost.UpgradeHPmax /= 2;
                        Cost.UpgradeDamage /= 2;
                        Hero.Passive = AddPassive(Hero, "Greed");
                        GameStats.Trophy[1] = true;
                        break;
                    case "Dragon":
                        Hero.lowDamage = Math.Max (Hero.highDamage / 2, Hero.lowDamage);
                        GameStats.Trophy[2] = true;
                        break;
                    case "Mage":
                        GameStats.Trophy[3] = true;
                        Hero.Passive = AddPassive(Hero, "ThornsHero");
                        break;
                    default:
                        break;

                }
            }

        }
        //Активация пассивки при попадании
        static void OnHitActivation(Mob mob, Hero hero, ref int damage)
        {
            Random rand = new Random();
            bool stop = false;
            for (int i = 0; i < mob.Passive.Length; i++)
            {
                switch (mob.Passive[i])
                {
                    case "Vampirism":
                        mob.HP += damage / 2;
                        continue;
                    case "Thrust":
                        mob.HP++;
                        continue;
                    case "Stealer":
                        hero.Money--;
                        mob.EXPmax++;
                        mob.highDamage++;
                        damage += (mob.EXPmax - mob.EXPmin) / 2;
                        continue;
                    case "Double strike":
                        if (!stop)
                        {
                            stop = true;
                            // Проверка КД
                            int diceCheck = (rand.Next(1, 21));
                            GameStats.enemyd20 = diceCheck;
                            if (diceCheck <= hero.BadLuck)
                            {
                                damage = rand.Next(mob.lowDamage, mob.highDamage + 1);
                                GameStats.enemydamage = damage;
                                mob.HP -= damage;
                            }
                            else if (diceCheck > hero.armorClass || diceCheck == 20)
                            {
                                damage = rand.Next(mob.lowDamage, mob.highDamage + 1);
                                GameStats.enemydamage = damage;
                                PassiveList.IsTriggeredHero(Triggers.OnDamageGainHero, mob, hero, damage);
                                //Проверка крита
                                if (diceCheck == 20)
                                    hero.HP -= damage * 2;
                                else
                                    //Непосредственно атака
                                    hero.HP -= damage;
                                // Прроверка на пассивку при попадании

                            }
                        }
                        else
                            stop = false;
                        //После того как был найден враг не важнр успешная атака или нет завершает ход
                        continue;
                    default:
                        continue;
                }
            }

        }

        static void OnDamageGainActivation(Mob mob, Hero hero, ref int damage) //при получении урона
        {
            Random rand = new Random();
            for (int i = 0; i < mob.Passive.Length; i++)
            {
                switch (mob.Passive[i])
                {
                    case "Dissolution":
                        int damagereduction = rand.Next(1, 5);
                        if (rand.Next(1, 21) + hero.BadLuck > 10)
                            if (hero.armorClass > 10)
                                hero.armorClass--;
                        if ((rand.Next(1, 21) + hero.BadLuck > 10) & (hero.highDamage - damagereduction >= hero.lowDamage))
                                hero.highDamage = Math.Max(hero.highDamage - damagereduction, hero.lowDamage);
                        break;
                    case "Thorns":
                        hero.HP--;
                        break;
                    case "Emergency":
                        mob.HP++;
                        break;
                    case "Endurance":
                        damage /= 2;
                        break;
                    case "Fragile":
                        damage++;
                        break;
                    case "Money bag":
                        hero.Money++;
                        break;
                    case "Two heads":
                        if (mob.HP <= 25)
                        mob.Passive = new string[] { "Stealer", "Fragile", "Endurance"};
                        break;
                    case "Mirror":
                        mob.highDamage = hero.lowDamage + mob.lowDamage + rand.Next (0,5);
                        break;
                    default:
                        break;

                }
            }

        }
        static void OnDamageGainHeroActivation(Mob mob, Hero hero, ref int damage) //при получении урона гг
        {
            
            for (int i = 0; i < hero.Passive.Length; i++)
            {
                switch (hero.Passive[i])
                {
                    case "ThornsHero":
                        mob.HP--;
                        break;
                    case "FragileHero":
                        hero.HP--;
                        break;
                    case "EmergencyHero":
                        hero.HP++;
                        break;
                    default:
                        break;

                }
            }

        }
        static void OnHitHeroActivation(Mob mob, Hero hero, ref int damage) //при попадании гг
        {
            
            for (int i = 0; i < hero.Passive.Length; i++)
            {
                switch (hero.Passive[i])
                {
                    case "ThrustHero":
                        if (hero.HP < hero.HPmax)
                            hero.HP++;
                        break;
                    case "Greed":
                        hero.Money++;
                        break;
                    default:
                        break;

                }
            }

        }

    }

}
