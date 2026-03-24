using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace MyGame
{

    internal class Person : BattleLog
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


    internal class GameStats : Stats
    {
        public static int yourd20;
        public static int enemyd20;
        public static int yourdamage;
        public static int enemydamage;
        public static bool[] Trophy;
        public static bool isBossFight = false;
        public static BlessingType? CurrentBlessing { get; set; } = null;
        public static bool BlessingUsed { get; set; } = false; // Для False Immortality
        public static List<string> AllBattleLog = new List<string>();
        public static List<string> RoundBattleLog = new List<string>();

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
            isBossFight = false;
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
    }





    internal class Cost
    {
        readonly static Random Random = new Random();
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
        public static void RaiseCost(int Increment)
        {
            Cost.UpgradeBreakthroughArmor += Increment;
            Cost.UpgradeBadLuck += Increment;
            Cost.UpgradeCritChance += Increment;
            Cost.UpgradeFailChance += Increment;
            Cost.UpgradeArmorClass += Increment;
            Cost.UpgradeDamage += Increment;
            Cost.UpgradeHPmax += Increment;
            Cost.HealPotion += Increment;
        }
    }
}