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
        public int highDamage;
        public int armorClass;
        public int EXP;
        public char skin;
        public int moveDistans;
        public int attackDistans;
        public int EXPmin;
        public int EXPmax;
        public int isBoss;

    }
    public enum Triggers
    {
        OnHit,
        OnDamageGain,
        OnDeath,
    }

    public class Passives
    {
        string Name;
        Triggers Conditions;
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
            armorClass = 10,
            HP = 20,
            HPmax = 20,
            skin = 'H',
            EXP = 0,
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
            isBoss = 0
        };

        public Person zombie = new Person()
        {
            Name = "Zombie",
            HP = 20,
            armorClass = 5,
            lowDamage = 2,
            highDamage = 4,
            skin = 'Z',
            moveDistans = 1,
            attackDistans = 1,
            EXPmin = 4,
            EXPmax = 6,
            isBoss = 0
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
            isBoss = 0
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
            isBoss = 1,
        };
    }

    internal class Cost
    {
        public int costUpgradeDamage = 2;
        public int costUpgradeArmorClass = 6;
        public int costHealPotion = 2;
        public int costUpgradeHPmax = 2;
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
