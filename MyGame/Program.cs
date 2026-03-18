using System;
using static System.Diagnostics.DebuggableAttribute;

namespace MyGame
{
    internal class Program
    {
        static bool GameOver()
        {
            byte choice = 0;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\v\v\t\t Game Over \v");
                Console.WriteLine($"\t Total kills: {Stats.killMob} \v");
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

        static bool Win ()
        {
            byte choice = 0;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\v\v\t\t You WON !!! \v");
                Console.WriteLine($"\t Total kills: {GameStats.killMob} \v");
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

        static void Statistics()
        {
            Console.Clear();
            Console.WriteLine("\v\v\t\t Statistics \v");

            Console.WriteLine($"\t Total kills: {Stats.killMob} \v");
            Console.WriteLine($"\t Total deaths: {Stats.death} \v");

            Console.WriteLine($"\t Skeletons: {Stats.killSkelet}");
            Console.WriteLine($"\t Zombies: {Stats.killZombie}");
            Console.WriteLine($"\t Archers: {Stats.killArcher}");
            Console.WriteLine($"\t Vampyrs: {Stats.killVampyr}");
            Console.WriteLine($"\t Thieves: {Stats.killThief}");
            Console.WriteLine($"\t Creepers: {Stats.killCreeper}");
            Console.WriteLine($"\t Lootbugs: {Stats.killLootbug}");
            Console.WriteLine($"\t Ghouls: {Stats.killGhoul}");
            Console.WriteLine($"\t Slimes: {Stats.killSlime}");
            Console.WriteLine($"\t Rotted Corpses: {Stats.killRottedCorpse}");
            Console.WriteLine($"\t Bats: {Stats.killBat}");
            Console.WriteLine($"\t Fighters: {Stats.killFighter}");
            Console.WriteLine($"\t Hunters: {Stats.killHunter}");
            Console.WriteLine($"\t Dragons: {Stats.killDragon}");
            Console.WriteLine($"\t Mages: {Stats.killMage}");
            Console.WriteLine($"\t Bosses: {Stats.killBoss} \v");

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
                                Game.GameRun(debugingMode);

                                if (GameStats.win)
                                {
                                    // Если победили — показываем экран победы
                                    if (!Win())  // Если выбрали "Back"
                                        break;  // Выходим в меню
                                                // Если выбрали "Restart" — продолжаем цикл
                                }
                                else
                                {
                                    // Если проиграли — показываем Game Over
                                    if (!GameOver())  // Если выбрали "Back"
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
                }
            }

        }
    }
}