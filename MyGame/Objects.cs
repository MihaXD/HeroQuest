using System.Collections.Generic;
using System.Xml.Linq;

namespace MyGame
{
    internal class Person
    {

        public string Name;
        public int HP;
        public int HPmax;
        public int x;
        public int y;
        public int lowDamage;
        public int BreakthroughArmor;
        public double CritDamage;
        public int highDamage;
        public int armorClass;
        public int EXP;
        public char skin;
        public int moveDistans;
        public int attackDistans;
        public int EXPmin;
        public int EXPmax;
        public bool isBoss;
        public string[] Passive;

    }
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

    internal class Stats
    {
        public int killMob;
        public int death;
        public int killSkelet;
        public int killZombie;
        public int killArcher;
    }
    internal class PersonList
    {
        public Person hero = new Person()
        {
            Name = "Hero",
            lowDamage = 2,
            highDamage = 4,
            armorClass = 7,
            CritDamage = 1,
            BreakthroughArmor = 0,
            HP = 15,
            HPmax = 15,
            skin = 'H',
            EXP = 20,
            moveDistans = 1,
            attackDistans = 1
        };

        public Person skelet = new Person()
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

        public Person zombie = new Person()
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
            Passive = new string [] { "Undead" }
        };

        public Person archer = new Person()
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
            Passive = new string[] {""}
        };
        public Person Vampyr = new Person()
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
        public Passives CheckPassive(Person mob, Triggers Condition)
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
    }
    
        /*public Passives FindPassive(string name)
        {
            if (Undead.Name == name) return Undead;
            if (Vampirism.Name == name) return Vampirism;
            if (Explosive.Name == name) return Explosive;

            return null;
        }

        public Passives Undead = new Passives()
        { /// Нормально работает
            Name = "Undead",
            Conditions = Triggers.OnDeath
        };
        public Passives Explosive = new Passives()
        {/// Не работает
            Name = "Explosive",
            Conditions = Triggers.OnDeath
        };
        public Passives Vampirism = new Passives()
        {/// Не работает
            Name = "Vampirism",
            Conditions = Triggers.OnHit
        };
    } */

    internal class Cost
    {
        public int costUpgradeDamage = 2;
        public int costUpgradeArmorClass = 4;
        public int costHealPotion = 2;
        public int costUpgradeHPmax = 2;
        public int costUpgradeCritDamage = 2;
        public int costUpgradeBreakthroughArmor = 2;
    }
    //internal class KeyBinds
    //{
    //    public ConsoleKey Up = ConsoleKey.W;
    //    public ConsoleKey Down = ConsoleKey.S;
    //    public ConsoleKey Left = ConsoleKey.A;
    //    public ConsoleKey Right = ConsoleKey.D;
    //    public ConsoleKey Attack = ConsoleKey.E;
    //    public ConsoleKey Pause = ConsoleKey.Escape;
    //    public ConsoleKey Ok = ConsoleKey.Enter;
    //}
}
