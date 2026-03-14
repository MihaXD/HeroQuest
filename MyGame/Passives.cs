using System;
using System.Collections.Generic;
using System.ComponentModel;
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
            Name = "Double strike",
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

        public List<Passives> CheckPassive(Mob mob, Triggers Condition)
        {
            List <Passives> Checked = new List<Passives> (); 
            for (int i = 0; i < mob.Passive.Length; i++)
            {
                string name = mob.Passive[i];
                foreach (Passives Passive in Ability)
                {
                    if (Passive.Name == name)
                        if (Condition == Passive.Conditions)
                            Checked.Add (Passive);
                }
            }
                return Checked;
        }

        public static void IsTriggered(Triggers Trigger, Mob User, Person Opponent, int damage = 0)
        {
                if (User?.Passive == null)
                    return;
                PassiveList List = new PassiveList();
                List<Passives> passives = List.CheckPassive(User, Trigger);
                foreach (Passives p in passives)
                {
                    switch (p.Conditions)
                    {
                        case Triggers.OnDeath:
                            OnDeathActivation(User, Opponent);
                            break;
                        case Triggers.OnHit:
                            OnHitActivation(User, Opponent, ref damage);
                            break;
                        case Triggers.OnDamageGain:
                            OnDamageGain(User, Opponent, ref damage);
                            break;
                    }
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
                            Hero.HP -= 5;
                        else
                            Hero.HP -= 2;
                        break;
                    case "Venomous":
                        Hero.HPmax-= rand.Next (1,3);
                        break;
                    case "Rich":
                        Hero.EXP += rand.Next(mob.EXPmin, mob.EXPmax + 1);
                        break;
                    case "Tasty":
                        Hero.HP += rand.Next(mob.EXPmin, mob.EXPmax);
                        break;
                    default:
                        break;

                }
            }

        }
        //Активация пассивки при попадании
        static void OnHitActivation(Mob mob, Person hero, ref int damage)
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
                        damage += (mob.EXPmax - mob.EXPmin) / 2;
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

        static void OnDamageGain(Mob mob, Person hero, ref int damage)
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
                    case "Two heads":
                        if (mob.HP <= mob.HP/2)
                        mob.Passive = new string[] { "Endurance", "Fragile"};
                        break;
                    default:
                        break;

                }
            }

        }

    }

}
