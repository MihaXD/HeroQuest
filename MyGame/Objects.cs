using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace MyGame
{

    internal class Person
    {
        public string Name;
        public int HP;
        public int x;
        public int y;
        public int lowDamage;
        public int highDamage;
        public int armorClass;
        public char skin;
        protected int moveDistans;
        protected int attackDistans;
        public string[] Passive;
    }


    internal class GameStats
    {
        public static int killMob;
        public static int death;
        public static int killSkelet;
        public static int killZombie;
        public static int killArcher;
        public static int killVampyr;
        public static int killThief;
        public static int killCreeper;
        public static int killLootbug;
        public static int killGhoul;
        public static int killSlime;
        public static int killRottedCorpse;
        public static int killBat;
        public static int killFighter;
        public static int killHunter;
        public static int killDragon;
        public static int killMage;
        public static int killBoss;
        public static int yourd20;
        public static int enemyd20;
        public static int yourdamage;
        public static int enemydamage;
        public static bool win;
        public static bool[] Trophy;

        public static void ResetGameStats()
        {
            killMob = 0;
            death = 0;
            killSkelet = 0;
            killZombie = 0;
            killArcher = 0;
            killVampyr = 0;
            killThief = 0;
            killCreeper = 0;
            killLootbug = 0;
            killGhoul = 0;
            killSlime = 0;
            killRottedCorpse = 0;
            killBat = 0;
            killFighter = 0;
            killHunter = 0;
            killDragon = 0;
            killMage = 0;
            killBoss = 0;
            yourd20 = 0;
            enemyd20 = 0;
            yourdamage = 0;
            enemydamage = 0;
            win = false;
            Trophy = new bool[] { false, false, false, false };
    }

    }

    internal class Stats
    {
        public static int killMob;
        public static int death;
        public static int killSkelet;
        public static int killZombie;
        public static int killArcher;
        public static int killVampyr;
        public static int killThief;
        public static int killCreeper;
        public static int killLootbug;
        public static int killGhoul;
        public static int killSlime;
        public static int killRottedCorpse;
        public static int killBat;
        public static int killFighter;
        public static int killHunter;
        public static int killDragon;
        public static int killMage;
        public static int killBoss;
        public static bool win = false;

        public static void GetStats()
        {
            killMob += GameStats.killMob;
            killSkelet += GameStats.killSkelet;
            killZombie += GameStats.killZombie;
            killArcher += GameStats.killArcher;
            killVampyr += GameStats.killVampyr;
            killThief += GameStats.killThief;
            killCreeper += GameStats.killCreeper;
            killLootbug += GameStats.killLootbug;
            killGhoul += GameStats.killGhoul;
            killSlime += GameStats.killSlime;
            killRottedCorpse += GameStats.killRottedCorpse;
            killBat += GameStats.killBat;
            killFighter += GameStats.killFighter;
            killHunter += GameStats.killHunter;
            killDragon += GameStats.killDragon;
            killMage += GameStats.killMage;
            killBoss += GameStats.killBoss;
        }
    }





    internal class Cost
    {
        
        public static int UpgradeDamage = 2;
        public static int UpgradeArmorClass = 4;
        public static int HealPotion = 2;
        public static int UpgradeHPmax = 2;
        public static int UpgradeCritChance = 2;
        public static int UpgradeBreakthroughArmor = 2;
        public static int UpgradeBadLuck = 5;
        public static int UpgradeFailChance = 5;

        public static void ResetCost()
        {
            UpgradeDamage = 2;
            UpgradeArmorClass = 4;
            HealPotion = 2;
            UpgradeHPmax = 2;
            UpgradeCritChance = 2;
            UpgradeBreakthroughArmor = 2;
            UpgradeBadLuck = 5;
            UpgradeFailChance = 5;
        }
    }
}