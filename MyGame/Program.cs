using System;
using static System.Diagnostics.DebuggableAttribute;

namespace MyGame
{
    internal class Program
    {
        static bool GameOver(in Stats stats)
        {
            byte choice = 0;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\v\v\t\t Game Over \v");
                Console.WriteLine($"\t Total kills: {stats.killMob} \v");
                if (choice == 0)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine("\t Restart \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("\t Restart \v");
                }

                if (choice == 1)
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
                    if (choice < 1)
                        choice++;
                }

                else if (key == KeyBinds.Ok)
                {
                    switch (choice)
                    {
                        case 0:
                            return true;

                        case 1:
                            return false;
                    }
                }

            }
        }

        static void Statistics(in Stats stats)
        {
            Console.Clear();
            Console.WriteLine("\v\v\t\t Statistics \v");
            Console.WriteLine($"\t Total kills: {stats.killMob} \v");
            Console.WriteLine($"\t Kills Skelets: {stats.killSkelet} \v");
            Console.WriteLine($"\t Kills Zombie: {stats.killZombie} \v");
            Console.WriteLine($"\t Kills Archers: {stats.killArcher} \v");
            Console.WriteLine($"\t Total death: {stats.death} \v");
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine("\t Back \v");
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
                Console.WriteLine("\v\v\t\t Settings \v\v");

                if (choiceY == 0)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"\t Debuging mode: {debugingMode} \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"\t Debuging mode: {debugingMode} \v");
                }

                if (choiceY == 1)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"\t Setup imput keybord \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"\t Setup imput keybord \v");
                }

                if (choiceY == 2)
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
                    if (choiceY > 0)
                        choiceY--;
                }
                else if (key == KeyBinds.Down)
                {
                    if (choiceY < 2)
                        choiceY++;
                }
                else if (key == KeyBinds.Ok)
                {
                    switch (choiceY)
                    {
                        case 0:
                            if (debugingMode == false)
                                debugingMode = true;
                            else if (debugingMode == true)
                                debugingMode = false;
                            break;
                        case 1:
                            KeyBinds.SetupBinds();
                            break;
                        
                        case 2:

                            return;

                    }
                }
            }
        }

        

        static void Main(string[] agrs)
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
                Console.WriteLine("\v\v\t\t Menu \v\v");

                if (choice == 0)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine("\t Play \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("\t Play \v");
                }

                if (choice == 1)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine("\t Settings \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("\t Settings \v");
                }

                if (choice == 2)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine("\t Statistics \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("\t Statistics \v");
                }

                if (choice == 3)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine("\t Exit \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("\t Exit \v");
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
                }
            }

        }
    }
}