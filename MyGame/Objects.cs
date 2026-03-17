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
        public int killMob;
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
            EXP = 500,
            moveDistans = 1,
            attackDistans = 1,
            Trophy = new bool[] { false, false, false, false },
            Passive = new string[] { "" },
            BadLuck = 1,
            FailChance = 10
        };
    }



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
}