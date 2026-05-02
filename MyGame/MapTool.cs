using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyGame
{

    internal class MapTool
    {
        public static char[,] World;

        public static void PrintWorld(int x, int y)
        {
            for (int i = y - 4; i <= y + 4; i++)
            {
                Console.Write("\t\t");
                for (int j = x - 4; j <= x + 4; j++)
                {
                    Console.Write(World[i, j]);
                    Console.Write(" ");

                }
                Console.WriteLine();
            }
        }

        public static void WriteArray()
        {
            for (int i = 0; i < World.GetLength(0); i++)
            {
                Console.Write("\t\t");
                for (int j = 0; j < World.GetLength(1); j++)
                {
                    Console.Write(World[i, j]);
                }
                Console.WriteLine();
            }
        }

        public static void WorldBase(Hero hero)
        {
            EmptyWorld();
            RoomSample.ProcedurGen();
            World[6, 8] = 'H';
            hero.y = 6;
            hero.x = 8;
        }
        public static void WorldBaseBoss(Hero hero)
        {
            EmptyWorld();
            World[6, 8] = 'H';
            hero.y = 6;
            hero.x = 8;
            Mob mob = new Mob();
            mob.Spawn(out mob, 5, World.GetLength(1) - 5, 5, World.GetLength(0) - 5);
            Mob.listOfCurentMobs.Add(mob);
        }
        public static void EmptyWorld()
        {
            for (int y = 0; y < World.GetLength(0); y++)
            {
                if (y < 4)
                {
                    for (int x = 0; x < World.GetLength(1); x++)
                    {
                        World[y, x] = ' ';
                    }
                }
                if (y == 4)
                {
                    for (int x = 0; x < World.GetLength(1); x++)
                    {
                        if (x < 4)
                        {
                            World[y, x] = ' ';
                        }
                        if (x >= 4 && x <= World.GetLength(1) - 5)
                        {
                            World[y, x] = '#';
                        }
                        if (x > World.GetLength(1) - 5)
                        {
                            World[y, x] = ' ';
                        }
                    }
                }
                if (y > 4 && y < World.GetLength(0) - 4)
                {
                    for (int x = 0; x < World.GetLength(1); x++)
                    {
                        if (x < 4)
                        {
                            World[y, x] = ' ';
                        }
                        if (x == 4)
                        {
                            World[y, x] = '#';
                        }
                        if (x > 4 && x < World.GetLength(1) - 5)
                        {
                            World[y, x] = '_';
                        }
                        if (x == World.GetLength(1) - 5)
                        {
                            World[y, x] = '#';
                        }
                        if (x > World.GetLength(1) - 5)
                        {
                            World[y, x] = ' ';
                        }
                    }
                }
                if (y == World.GetLength(0) - 5)
                {
                    for (int x = 0; x < World.GetLength(1); x++)
                    {
                        if (x < 4)
                        {
                            World[y, x] = ' ';
                        }
                        if (x >= 4 && x <= World.GetLength(1) - 5)
                        {
                            World[y, x] = '#';
                        }
                        if (x > World.GetLength(1) - 5)
                        {
                            World[y, x] = ' ';
                        }
                    }
                }
                if (y > World.GetLength(0) - 5)
                {
                    for (int x = 0; x < World.GetLength(1); x++)
                    {
                        World[y, x] = ' ';
                    }
                }
            }
        }
    }
}
