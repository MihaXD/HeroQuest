using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyGame
{
    internal static class KeyBinds
    {
        public static ConsoleKey Up = ConsoleKey.W;
        public static ConsoleKey Down = ConsoleKey.S;
        public static ConsoleKey Left = ConsoleKey.A;
        public static ConsoleKey Right = ConsoleKey.D;
        public static ConsoleKey Attack = ConsoleKey.E;
        public static ConsoleKey Pause = ConsoleKey.Escape;
        public static ConsoleKey Ok = ConsoleKey.Enter;
        public static ConsoleKey Stealth = ConsoleKey.Q;

        public static void SetupBinds()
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
                    Console.WriteLine($"\t Up: {Up} \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"\t Up: {Up} \v");
                }

                if (choiceY == 1)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"\t Down: {Down} \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"\t Down: {Down} \v");
                }

                if (choiceY == 2)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"\t Left: {Left} \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"\t Left: {Left} \v");
                }

                if (choiceY == 3)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"\t Right: {Right} \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"\t Right: {Right} \v");
                }

                if (choiceY == 4)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"\t Ok: {Ok} \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"\t Ok: {Ok} \v");
                }

                if (choiceY == 5)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"\t Attack: {Attack} \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"\t Attack: {Attack} \v");
                }

                if (choiceY == 6)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"\t Stealth: {Stealth} \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"\t Stealth: {Stealth} \v");
                }

                if (choiceY == 7)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"\t Pause: {Pause} \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"\t Pause: {Pause} \v");
                }

                if (choiceY == 8)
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

                if (key == Up)
                {
                    if (choiceY > 0)
                        choiceY--;
                }
                else if (key == Down)
                {
                    if (choiceY < 8)
                        choiceY++;
                }
                else if (key == Ok)
                {
                    switch (choiceY)
                    {
                        case 0:
                            Up = Console.ReadKey().Key;
                            break;
                        case 1:
                            Down = Console.ReadKey().Key;
                            break;
                        case 2:
                            Left = Console.ReadKey().Key;
                            break;
                        case 3:
                            Right = Console.ReadKey().Key;
                            break;
                        case 4:
                            Ok = Console.ReadKey().Key;
                            break;
                        case 5:
                            Attack = Console.ReadKey().Key;
                            break;
                        case 6:
                            Stealth = Console.ReadKey().Key;
                            break;
                        case 7:
                            Pause = Console.ReadKey().Key;
                            break;
                        case 8:

                            return;

                    }
                }
            }
        }
    }
}
