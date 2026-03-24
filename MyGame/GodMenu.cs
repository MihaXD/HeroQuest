using System;

namespace MyGame
{
    internal class GodMenu : UI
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
                Label("God Menu");

                Print($"Total kills: {GameManager.killMob}");

                ButtonOnOff(0, choice, "Endless money", endlessMoney);

                ButtonOnOff(1, choice, "God Mode", GodMode);

                Button(2, choice, "Suicide");

                Button(3, choice, "Back")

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

