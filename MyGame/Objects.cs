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
            lowDamage = 1,
            highDamage = 4,
            armorClass = 10,
            CritDamage = 1,
            BreakthroughArmor = 0,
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
            EXPmin = 3,
            EXPmax = 7,
        };

        public Person archer = new Person()
        {
            Name = "Archer",
            HP = 6,
            armorClass = 7,
            lowDamage = 1,
            highDamage = 8,
            skin = 'A',
            moveDistans = 1,
            attackDistans = 2,
            EXPmin = 3,
            EXPmax = 5,
        };
    }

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
