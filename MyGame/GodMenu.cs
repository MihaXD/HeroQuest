using System;

namespace MyGame
{
    internal class GodMenu
    {
        private static bool endlessMoney = false;
        private static bool GodMode = false;
        private static int LastBalans;
        private static int LastHP;
        public static void Menu(Hero hero)
        {

            byte choice = 0;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\v\v\t\t God Menu \v");
                Console.WriteLine($"\t Total kills: {GameManager.killMob} \v");
                if (!endlessMoney)
                {
                    if (choice == 0)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine("\t Endless money: Off \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine("\t Endless money: Off \v");
                    }
                }
                else
                {
                    if (choice == 0)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine("\t Endless money: On \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine("\t Endless money: On \v");
                    }
                }

                if (!GodMode)
                {
                    if (choice == 1)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine("\t God Mode: Off \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine("\t God Mode: Off \v");
                    }
                }
                else
                {
                    if (choice == 1)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine("\t God Mode: On \v");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine("\t God Mode: On \v");
                    }
                }

                if (choice == 2)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine("\t Suicide \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("\t Suicide \v");
                }

                if (choice == 3)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine("\t Back \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("\t Back \v");
                }


                var key = Console.ReadKey().Key;

                if (key == KeyBinds.Up)
                {
                    if (choice > 0)
                        choice--;
                }

                else if (key == KeyBinds.Down)
                {
                    if (choice < 3)
                        choice++;
                }

                else if (key == KeyBinds.Ok)
                {
                    switch (choice)
                    {
                        case 0:
                            switch (endlessMoney)
                            {
                                case false:
                                    LastBalans = hero.Money;
                                    hero.Money = int.MaxValue;
                                    endlessMoney = true;
                                    break;
                                case true:
                                    hero.Money = LastBalans;
                                    endlessMoney = false;
                                    break;
                            }
                            break;

                        case 1:
                            switch (GodMode)
                            {
                                case false:
                                    LastHP = hero.HP;
                                    hero.HP = int.MaxValue;
                                    GodMode = true;
                                    break;
                                case true:
                                    hero.HP = LastHP;
                                    GodMode = false;
                                    break;
                            }
                            break;

                        case 2:
                            hero.HP = -1;
                            break;

                        case 3:

                            return;

                    }
                }
            }
        }
    }
}

