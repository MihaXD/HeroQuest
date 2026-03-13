using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyGame
{
    public enum Triggers
    {
        OnHit,
        OnDamageGain,
        OnDeath,
    }

    public class Passives
    {
        public string Name;
        public Triggers Conditions;
    }
    internal class PassiveList
    {
        public Passives[] Ability = new Passives[]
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
            Name = "Double atack",
            Conditions = Triggers.OnHit
            },
            new Passives()
            {
            Name = "Dissolution",
            Conditions = Triggers.OnDamageGain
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

        };

        public Passives CheckPassive(Mob mob, Triggers Condition)
        {
            for (int i = 0; i < mob.Passive.Length; i++)
            {
                string name = mob.Passive[i];
                foreach (Passives Passive in Ability)
                {
                    if (Passive.Name == name)
                        if (Condition == Passive.Conditions)
                            return Passive;
                }
            }
            return null;
        }

        public static void IsTriggered(Triggers Trigger, Mob User, Person Opponent, int damage = 0)
        {
            if (User.Name != null)
            {
                PassiveList List = new PassiveList();
                Passives check = List.CheckPassive(User, Trigger);
                if (check != null)
                    if (Trigger == Triggers.OnDeath)
                        OnDeathActivation(User, Opponent);
                    else if (Trigger == Triggers.OnHit)
                        OnHitActivation(User, Opponent, damage);
                    else OnDamageGain(User, Opponent, damage);
                return;
            }
            return;
        }

        static void OnDeathActivation(Mob mob, Person Hero)
        {
            Random rand = new Random();
            for (int i = 0; i < mob.Passive.Length; i++)
            {
                switch (mob.Passive[i])
                {
                    case "Undead":
                        if (rand.Next(1, 21) >= 8 - mob.HP)
                            mob.HP = 1;
                        break;
                    case "Explosive":
                        if (rand.Next(1, 21) >= Hero.armorClass)
                            Hero.HP -= 10;
                        else
                            Hero.HP -= 5;
                        break;
                    case "Venomous":
                        Hero.HPmax--;
                        break;
                    case "Rich":
                        Hero.EXP += rand.Next(mob.EXPmin, mob.EXPmax + 1);
                        break;
                    case "Tasty":
                        Hero.HP += rand.Next(1, 9);
                        break;
                    default:
                        break;

                }
            }

        }
        //Активация пассивки при попадании
        static void OnHitActivation(Mob mob, Person hero, int damage)
        {
            Random rand = new Random();
            for (int i = 0; i < mob.Passive.Length; i++)
            {
                switch (mob.Passive[i])
                {
                    case "Vampirism":
                        mob.HP += damage;
                        continue;
                    case "Thrust":
                        mob.HP++;
                        continue;
                    case "Stealer":
                        hero.EXP--;
                        mob.EXPmax++;
                        continue;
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
                        continue;
                    default:
                        continue;
                }
            }

        }

        static void OnDamageGain(Mob mob, Person hero, int damage)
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
                        damage /= 2;
                        break;
                    case "Fragile":
                        damage++;
                        break;
                    default:
                        break;

                }
            }

        }

    }

}
