using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyGame
{
    internal abstract class UI
    {
        protected static void Button(byte ID, byte choice, string text)
        {
            if (choice == ID)
            {
                Console.BackgroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine($"\t {text} \v");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine($"\t {text} \v");
            }
        }

        protected static void ButtonOnOff(byte ID, byte choice, string text, bool checkOnOff)
        {
            if (!checkOnOff)
            {
                if (choice == ID)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"\t {text}: Off \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"\t {text}: Off \v");
                }
            }
            else
            {
                if (choice == ID)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"\t {text}: On \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"\t {text}: On \v");
                }
            }
        }

        protected static void ButtonShopProductMAX(byte ID, byte choice, string Product, string ProductQuantityAndPrice, bool checkProductMax)
        {
            if (checkProductMax)
            {
                if (choice == ID)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"\t {Product}: MAX \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"\t {Product}: MAX \v");
                }
            }
            else
            {
                if (choice == ID)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"\t {Product}: {ProductQuantityAndPrice} \v");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"\t {Product}: {ProductQuantityAndPrice} \v");
                }
            }
        }

        protected static void Label(string text)
        {
            Console.WriteLine($"\v\v\t\t {text} \v");
        }

        protected static void PrintStats(string text, int stats)
        {
            Console.WriteLine($"\t {text}: {stats} \v");
        }


    }
}
