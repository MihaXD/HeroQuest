using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyGame
{
    internal class BlessingScreen
    {
        readonly static Random Random = new Random();
        public static BlessingType ShowBlessingSelection()
        {
            int selectedIndex = 0;
            BlessingType[] blessings = new BlessingType[]
            {
                BlessingType.SpiritOfLife,
                BlessingType.Mercenary,
                BlessingType.FalseImmortality,
                BlessingType.DeathEdge,
                BlessingType.Bloodlust,
            };

            bool confirmed = false;
            bool inConfirmMode = false;
            Blessing SelectedBless = null;
            while (!confirmed)
            {
                Console.Clear();

                if (!inConfirmMode)
                {
                    // Заголовок
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("\v\v\t\tChoose Your Blessing\v");
                    Console.ResetColor();
                    Console.WriteLine("\tEnter to choose, Esc to auto pick up\v\n");

                    // Отображаем все варианты
                    for (int i = 0; i < blessings.Length; i++)
                    {
                        Blessing blessing = Blessing.GetBlessing(blessings[i]);

                        if (i == selectedIndex)
                        {
                            Console.BackgroundColor = ConsoleColor.DarkBlue;
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"\t► {blessing.Name}");
                            Console.ResetColor();
                            Console.ForegroundColor = ConsoleColor.Gray;
                            Console.WriteLine($"\t  {blessing.Description}\v");
                            Console.ResetColor();
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.WriteLine($"\t  {blessing.Name}");
                            Console.WriteLine($"\t  {blessing.Description}\v");
                            Console.ResetColor();
                        }
                    }

                    var key = Console.ReadKey(true).Key;

                    if (key == KeyBinds.Up)
                    {
                        selectedIndex = (selectedIndex - 1 + blessings.Length) % blessings.Length;
                    }
                    else if (key == KeyBinds.Down)
                    {
                        selectedIndex = (selectedIndex + 1) % blessings.Length;
                    }
                    else if (key == KeyBinds.Ok)
                    {
                        inConfirmMode = true;
                        SelectedBless = Blessing.GetBlessing(blessings[selectedIndex]);
                    }
                    else if (key == ConsoleKey.Escape)
                    {
                        // Возвращаем первый вариант по умолчанию
                        return blessings[Random.Next (0,4)];
                    }
                }
                else // Режим подтверждения
                {
                    // Заголовок подтверждения
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"\v\v\t\tARE U SURE ABOUT THAT??????\v");
                    Console.ResetColor();

                    // Показываем выбранное благословение
                    Console.BackgroundColor = ConsoleColor.DarkBlue;
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine($"\t► {SelectedBless.Name}");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Gray;
                    Console.WriteLine($"\t  {SelectedBless.DetailedDescription}\v\n");
                    Console.ResetColor();

                    Console.WriteLine("\tChoose an option:\v");

                    // Кнопки Confirm/Cancel
                    if (selectedIndex == 0) // Для навигации используем 0=Confirm, 1=Cancel
                    {
                        Console.BackgroundColor = ConsoleColor.Green;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine("\t  YES, SIR!!!!!!");
                        Console.ResetColor();
                        Console.WriteLine("\t►  NO! NO! NO!");
                    }
                    else
                    {
                        Console.WriteLine("\t► YES! YES! YES!");
                        Console.BackgroundColor = ConsoleColor.Red;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine("\t  HELL NO!!!!!");
                        Console.ResetColor();
                    }

                    int confirmChoice = selectedIndex;
                    var key = Console.ReadKey(true).Key;

                    if (key == KeyBinds.Up || key == KeyBinds.Down)
                    {
                        confirmChoice = confirmChoice == 0 ? 1 : 0;
                        // Обновляем selectedIndex для навигации в confirm mode
                        selectedIndex = confirmChoice;
                    }
                    else if (key == ConsoleKey.Enter)
                    {
                        if (confirmChoice == 0) // Confirm
                        {
                            confirmed = true;
                            return SelectedBless.Type;
                        }
                        else // Cancel
                        {
                            inConfirmMode = false;
                            selectedIndex = Array.IndexOf(blessings, blessings[selectedIndex]);
                        }
                    }
                    else if (key == ConsoleKey.Escape)
                    {
                        inConfirmMode = false;
                    }
                }
            }

            return blessings[0]; // Fallback
        }
    }
}
