using System;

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

        static bool Win (in Stats stats)
        {
            byte choice = 0;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\v\v\t\t You WON !!! \v");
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

        static void Statistics(in Stats stats)
        {
            Console.Clear();
            Console.WriteLine("\v\v\t\t Statistics \v");

            Console.WriteLine($"\t Total kills: {stats.killMob} \v");
            Console.WriteLine($"\t Total deaths: {stats.death} \v");

            Console.WriteLine($"\t Skeletons: {stats.killSkelet}");
            Console.WriteLine($"\t Zombies: {stats.killZombie}");
            Console.WriteLine($"\t Archers: {stats.killArcher}");
            Console.WriteLine($"\t Vampyrs: {stats.killVampyr}");
            Console.WriteLine($"\t Thieves: {stats.killThief}");
            Console.WriteLine($"\t Creepers: {stats.killCreeper}");
            Console.WriteLine($"\t Lootbugs: {stats.killLootbug}");
            Console.WriteLine($"\t Ghouls: {stats.killGhoul}");
            Console.WriteLine($"\t Slimes: {stats.killSlime}");
            Console.WriteLine($"\t Rotted Corpses: {stats.killRottedCorpse}");
            Console.WriteLine($"\t Bats: {stats.killBat}");
            Console.WriteLine($"\t Fighters: {stats.killFighter}");
            Console.WriteLine($"\t Hunters: {stats.killHunter}");
            Console.WriteLine($"\t Dragons: {stats.killDragon}");
            Console.WriteLine($"\t Mages: {stats.killMage}");
            Console.WriteLine($"\t Bosses: {stats.killBoss} \v");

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
                    Console.WriteLine("\t Back \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("\t Back \v");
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

                                    if (gameStats.win)
                                    {
                                        // Если победили — показываем экран победы
                                        if (!Win(gameStats))  // Если выбрали "Back"
                                            break;  // Выходим в меню
                                                    // Если выбрали "Restart" — продолжаем цикл
                                    }
                                    else
                                    {
                                        // Если проиграли — показываем Game Over
                                        if (!GameOver(gameStats))  // Если выбрали "Back"
                                            break;  // Выходим в меню
                                                    // Если выбрали "Restart" — продолжаем цикл
                                    }
                                }
                                while (true);  // Бесконечный цикл, выход через break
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