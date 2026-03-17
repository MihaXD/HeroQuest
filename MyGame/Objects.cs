using System;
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
    }


    internal class Stats
    {
        public int killMob = 0;
        public int death;
        public int killSkelet;
        public int killZombie;
        public int killArcher;
        public int killVampyr;
        public int killThief;
        public int killCreeper;
        public int killLootbug;
        public int killGhoul;
        public int killSlime;
        public int killRottedCorpse;
        public int killBat;
        public int killFighter;
        public int killHunter;
        public int killDragon;
        public int killMage;
        public int killBoss;
        public int yourd20;
        public int enemyd20;
        public int yourdamage;
        public int enemydamage;
        public bool win;

    }
    internal class PersonList
    {
        public Person hero = new Person()
        {
            Name = "Hero",
            lowDamage = 2,
            highDamage = 4,
            armorClass = 7,
            CritChance = -1,
            BreakthroughArmor = -1,
            HP = 15,
            HPmax = 15,
            skin = 'H',
            EXP = 25,
            moveDistans = 1,
            attackDistans = 1,
            Trophy = new bool[] { false, false, false, false },
            Passive = new string[] { "" },
            BadLuck = 1,
            FailChance = 10
        };
        }

    

        //internal class PassiveList
        //{
        //    public Passives[] Ability = new Passives[]
        //    {
        //         new Passives()
        //         {
        //             Name = "Undead",
        //             Conditions = Triggers.OnDeath
        //         },
        //        new Passives()
        //        {
        //        Name = "Explosive",
        //        Conditions = Triggers.OnDeath
        //        },
        //        new Passives()
        //        {
        //        Name = "Vampirism",
        //        Conditions = Triggers.OnHit
        //        },
        //        new Passives()
        //        {
        //        Name = "Venomous",
        //        Conditions = Triggers.OnDeath
        //        },
        //        new Passives()
        //        {
        //        Name = "Rich",
        //        Conditions = Triggers.OnDeath
        //        },
        //        new Passives()
        //        {
        //        Name = "Tasty",
        //        Conditions = Triggers.OnDeath
        //        },
        //        new Passives()
        //        {
        //        Name = "Stealer",
        //        Conditions = Triggers.OnHit
        //        },
        //        new Passives()
        //        {
        //        Name = "Thrust",
        //        Conditions = Triggers.OnHit
        //        },
        //        new Passives()
        //        {
        //        Name = "Double atack",
        //        Conditions = Triggers.OnHit
        //        },
        //        new Passives()
        //        {
        //        Name = "Dissolution",
        //        Conditions = Triggers.OnDamageGain
        //        },
        //        new Passives()
        //        {
        //        Name = "Thorns",
        //        Conditions = Triggers.OnDamageGain
        //        },
        //        new Passives()
        //        {
        //        Name = "Endurance",
        //        Conditions = Triggers.OnDamageGain
        //        },
        //        new Passives()
        //        {
        //        Name = "Fragile",
        //        Conditions = Triggers.OnDamageGain
        //        },

        //    };
        //public Passives CheckPassive(Mob mob, Triggers Condition)
        //{
        //    for (int i = 0; i < mob.Passive.Length; i++)
        //    {
        //        string name = mob.Passive[i];
        //        foreach (Passives Passive in Ability)
        //        {
        //            if (Passive.Name == name)
        //                if (Condition == Passive.Conditions)
        //                    return Passive;
        //        }
        //    }
        //    return null;
        //}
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
        public int costUpgradeCritChance = 2;
        public int costUpgradeBreakthroughArmor = 2;
        public int costUpgradeBadLuck = 5;
        public int costUpgradeFailChance = 5;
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

