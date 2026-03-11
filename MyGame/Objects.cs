using System;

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
        public int EXP;
        public char skin;
        public int moveDistans;
        public int attackDistans;

    }
    internal class Stats
    {
        public int killMob;
        public int death;
        public int killSkelet;
        public int killZombie;
    }
    internal class PersonList
    {
        public Person hero = new Person()
        {
            Name = "Hero",
            lowDamage = 1,
            highDamage = 4,
            armorClass = 10,
            HP = 20,
            skin = 'H',
            EXP = 0,
            moveDistans = 1,
            attackDistans = 1
        };

        public Person skelet = new Person()
        {
            Name = "Skelet",
            HP = 10,
            armorClass = 5,
            lowDamage = 0,
            highDamage = 3,
            skin = 'S',
            moveDistans = 1,
            attackDistans = 1
        };

        public Person zombie = new Person()
        {
            Name = "Zombie",
            HP = 15,
            armorClass = 7,
            lowDamage = 1,
            highDamage = 6,
            skin = 'Z',
            moveDistans = 1,
            attackDistans = 1
        };
    }

    internal class Cost
    {
        public int costUpgradeDamage = 2;
        public int costUpgradeArmorClass = 6;
        public int costHealPotion = 2;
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
