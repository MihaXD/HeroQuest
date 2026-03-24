using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyGame
{
    //Исключмтельно для наследования
    internal abstract class UI // расшифровка User Interface АКА пользовательский интерфейс
    {
        /// <summary>
        /// Позваляет создать простую кнопку
        /// </summary>
        /// <param name="ID">Порядковый номер</param>
        /// <param name="choice">Текущий выбор</param>
        /// <param name="text">Текст внутри кнопки</param>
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
        /// <summary>
        /// Позваляет создать кнопку Вкл Выкл
        /// </summary>
        /// <param name="ID">Порядковый номер</param>
        /// <param name="choice">Текущий выбор</param>
        /// <param name="text">Текст внутри кнопки</param>
        /// <param name="checkOnOff">Проверка вкл выкл</param>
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
        /// <summary>
        /// Позволяет создать кнопку для закупки с максимальным значением
        /// </summary>
        /// <param name="ID">Порядковый номер</param>
        /// <param name="choice">Текущий выбор</param>
        /// <param name="Product">Название продукта</param>
        /// <param name="ProductQuantityAndPrice">Цена и количество</param>
        /// <param name="checkProductMax">Проверка на макс значение</param>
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
        /// <summary>
        /// Позволяет создать заголовок
        /// </summary>
        /// <param name="text">Текст заголовка</param>
        protected static void Label(string text)
        {
            Console.WriteLine($"\v\v\t\t {text} \v");
        }
        /// <summary>
        /// Позволяет создать вывод статистики
        /// </summary>
        /// <param name="text">Название статистики</param>
        /// <param name="stats">статистика</param>
        protected static void PrintStats(string text, int stats)
        {
            Console.WriteLine($"\t {text}: {stats} \v");
        }
        /// <summary>
        /// Печатает текст
        /// </summary>
        /// <param name="text">Текст</param>
        protected static void Print(string text)
        {
            Console.WriteLine($"\t {text} \v");
        }

    }
}
