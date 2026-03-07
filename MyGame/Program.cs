using System;
using System.Xml;
using static System.Diagnostics.DebuggableAttribute;

namespace MyGame
{
    internal class Program
    {
        static bool GameOver(Stats stats)
        {
            byte choice = 0;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\v\v\t\t\t\tGame Over \v");
                Console.WriteLine($"\t\t\t      Total kills: {stats.killMob} \v");
                if (choice == 0)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine("\t\t\t\t Restart \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("\t\t\t\t Restart \v");
                }

                if (choice == 1)
                {
                    Console.Write("\t\t\t\t ");
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine(" Back \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("\t\t\t\t  Back \v");
                }
                var key = Console.ReadKey().Key;
                switch (key)
                {
                    case ConsoleKey.W:
                        if (choice > 0)
                            choice--;
                        break;
                    case ConsoleKey.S:
                        if (choice < 1)
                            choice++;
                        break;
                    case ConsoleKey.Enter:
                        switch (choice)
                        {
                            case 0:

                                return true;
                            case 1:

                                return false;

                        }
                        break;

                }
            }
        }
        static void Statistics(Stats stats)
        {
            Console.Clear();
            Console.WriteLine("\t\t\t       Statistics \v\v");
            Console.WriteLine($"\t\t\t      Total kills: {stats.killMob} \v");
            Console.WriteLine($"\t\t\t     Kills Skelets: {stats.killSkelet} \v");
            Console.WriteLine($"\t\t\t      Total death: {stats.death} \v");
            Console.Write("\t\t\t\t ");
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine(" Back \v");
            Console.ResetColor();
            Console.ReadKey();
            return;
        }
        static void Settings(ref bool debugingMode)
        {
            bool work = true;
            byte choiceY = 0;
            while (work)
            {
                Console.Clear();
                Console.Write("\t\t\t      ");
                Console.WriteLine("\v\v Settings \v\v");

                if (choiceY == 0)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"\t\t\t Debuging mode: {debugingMode} \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"\t\t\t Debuging mode: {debugingMode} \v");
                }

                if (choiceY == 1)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine("\t\t\t\t Back \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("\t\t\t\t Back \v");
                }
                var key = Console.ReadKey().Key;
                switch (key)
                {
                    case ConsoleKey.W:
                        if (choiceY > 0)
                            choiceY--;
                        break;
                    case ConsoleKey.S:
                        if (choiceY < 1)
                            choiceY++;
                        break;
                    case ConsoleKey.Enter:
                        switch (choiceY)
                        {
                            case 0:
                                if (debugingMode == false)
                                    debugingMode = true;
                                else if (debugingMode == true)
                                    debugingMode = false;
                                break;
                            case 1:
                                return;

                        }
                        break;
                }
            }
        }
        static void Main()
        {
            byte choice = 0;
            bool debugingMode = false;
            bool work = true;
            Stats gameStats;
            Stats stats = new Stats()
            {
                killMob = 0,
                death = 0,
                killSkelet = 0
            };
            while (work)
            {
                Console.Clear();
                Console.WriteLine("\v\v\t\t\t\t Menu \v\v");

                if (choice == 0)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine("\t\t\t\t Play \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("\t\t\t\t Play \v");
                }

                if (choice == 1)
                {
                    Console.Write("\t\t\t      ");
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine(" Settings \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("\t\t\t       Settings \v");
                }

                if (choice == 2)
                {
                    Console.Write("\t\t\t     ");
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine(" Statistics \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("\t\t\t      Statistics \v");
                }

                if (choice == 3)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine("\t\t\t\t Exit \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("\t\t\t\t Exit \v");
                }
                var key = Console.ReadKey().Key;
                switch (key)
                {
                    case ConsoleKey.W:
                        if (choice > 0)
                            choice--;
                        break;
                    case ConsoleKey.S:
                        if (choice < 3)
                            choice++;
                        break;
                    case ConsoleKey.Enter:
                        switch (choice)
                        {
                            case 0:
                                do
                                {
                                    Game.GameRun(debugingMode, stats, out gameStats);
                                }
                                while (GameOver(gameStats));
                                break;
                            case 1:
                                Settings(ref debugingMode);
                                break;
                            case 2:
                                Statistics(stats);
                                break;
                            case 3:
                                work = false;
                                break;
                        }
                        break;
                }

            }

        }
    }
}