using System;
using System.Collections.Generic;
using AssetGame;

namespace MyGame
{
    internal class RoomSample
    {
        private bool upDoor;
        private bool downDoor;
        private bool rightDoor;
        private bool leftDoor;
        private char[,] room = new char[7, 12];
        private bool spawn = true;

        static RoomSample[] List()
        {
            RoomSample[] list = new RoomSample[]
            {
                new RoomSample()//1111
                {
                    upDoor = true,
                    downDoor = true,
                    rightDoor = true,
                    leftDoor = true,
                    room = new char[7, 12]
                    {
                        {'#','#','#','#','#','_','_','#','#','#','#','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'_','_','_','_','_','_','_','_','_','_','_','_'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','#','#','#','#','_','_','#','#','#','#','#'}
                    }
                },

                new RoomSample()//0111
                {
                    upDoor = false,
                    downDoor = true,
                    rightDoor = true,
                    leftDoor = true,
                    room = new char[7, 12]
                    {
                        {'#','#','#','#','#','#','#','#','#','#','#','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'_','_','_','_','_','_','_','_','_','_','_','_'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','#','#','#','#','_','_','#','#','#','#','#'}
                    }
                },

                new RoomSample()//1011
                {
                    upDoor = true,
                    downDoor = false,
                    rightDoor = true,
                    leftDoor = true,
                    room = new char[7, 12]
                    {
                        {'#','#','#','#','#','_','_','#','#','#','#','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'_','_','_','_','_','_','_','_','_','_','_','_'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','#','#','#','#','#','#','#','#','#','#','#'}
                    }
                },

                new RoomSample()//1101
                {
                    upDoor = true,
                    downDoor = true,
                    rightDoor = false,
                    leftDoor = true,
                    room = new char[7, 12]
                    {
                        {'#','#','#','#','#','_','_','#','#','#','#','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'_','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','#','#','#','#','_','_','#','#','#','#','#'}
                    }
                },

                new RoomSample()//1110
                {
                    upDoor = true,
                    downDoor = true,
                    rightDoor = true,
                    leftDoor = false,
                    room = new char[7, 12]
                    {
                        {'#','#','#','#','#','_','_','#','#','#','#','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','_'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','#','#','#','#','_','_','#','#','#','#','#'}
                    }
                },

                new RoomSample()//0011
                {
                    upDoor = false,
                    downDoor = false,
                    rightDoor = true,
                    leftDoor = true,
                    room = new char[7, 12]
                    {
                        {'#','#','#','#','#','#','#','#','#','#','#','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'_','_','_','_','_','_','_','_','_','_','_','_'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','#','#','#','#','#','#','#','#','#','#','#'}
                    }
                },

                new RoomSample()//1100
                {
                    upDoor = true,
                    downDoor = true,
                    rightDoor = false,
                    leftDoor = false,
                    room = new char[7, 12]
                    {
                        {'#','#','#','#','#','_','_','#','#','#','#','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','#','#','#','#','_','_','#','#','#','#','#'}
                    }
                },

                new RoomSample()//0101
                {
                    upDoor = false,
                    downDoor = true,
                    rightDoor = false,
                    leftDoor = true,
                    room = new char[7, 12]
                    {
                        {'#','#','#','#','#','#','#','#','#','#','#','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'_','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','#','#','#','#','_','_','#','#','#','#','#'}
                    }
                },

                new RoomSample()//1010
                {
                    upDoor = true,
                    downDoor = false,
                    rightDoor = true,
                    leftDoor = false,
                    room = new char[7, 12]
                   {
                        {'#','#','#','#','#','_','_','#','#','#','#','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','_'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','#','#','#','#','#','#','#','#','#','#','#'}
                   }
                },

                new RoomSample()//0110
                {
                    upDoor = false,
                    downDoor = true,
                    rightDoor = true,
                    leftDoor = false,
                    room = new char[7, 12]
                   {
                        {'#','#','#','#','#','#','#','#','#','#','#','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','_'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','#','#','#','#','_','_','#','#','#','#','#'}
                   }
                },

                new RoomSample()//1001
                {
                    upDoor = true,
                    downDoor = false,
                    rightDoor = false,
                    leftDoor = true,
                    room = new char[7, 12]
                   {
                        {'#','#','#','#','#','_','_','#','#','#','#','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'_','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','#','#','#','#','#','#','#','#','#','#','#'}
                   }
                },

                new RoomSample()//0100
                {
                    upDoor = false,
                    downDoor = true,
                    rightDoor = false,
                    leftDoor = false,
                    room = new char[7, 12]
                   {
                        {'#','#','#','#','#','#','#','#','#','#','#','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','#','#','#','#','_','_','#','#','#','#','#'}
                   }
                },

                new RoomSample()//0001
                {
                    upDoor = false,
                    downDoor = false,
                    rightDoor = false,
                    leftDoor = true,
                    room = new char[7, 12]
                   {
                        {'#','#','#','#','#','#','#','#','#','#','#','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'_','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','#','#','#','#','#','#','#','#','#','#','#'}
                   }
                },

                new RoomSample()//0010
                {
                    upDoor = false,
                    downDoor = false,
                    rightDoor = true,
                    leftDoor = false,
                    room = new char[7, 12]
                   {
                        {'#','#','#','#','#','#','#','#','#','#','#','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','_'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','#','#','#','#','#','#','#','#','#','#','#'}
                   }
                },

                new RoomSample()//1000
                {
                    upDoor = true,
                    downDoor = false,
                    rightDoor = false,
                    leftDoor = false,
                    room = new char[7, 12]
                   {
                        {'#','#','#','#','#','_','_','#','#','#','#','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','_','_','_','_','_','_','_','_','_','_','#'},
                        {'#','#','#','#','#','#','#','#','#','#','#','#'}
                   }
                },

                new RoomSample()//0000
                {
                    upDoor = false,
                    downDoor = false,
                    rightDoor = false,
                    leftDoor = false,
                    room = new char[7, 12]
                   {
                        {'#','#','#','#','#','#','#','#','#','#','#','#'},
                        {'#','#','#','#','#','#','#','#','#','#','#','#'},
                        {'#','#','#','#','#','#','#','#','#','#','#','#'},
                        {'#','#','#','#','#','#','#','#','#','#','#','#'},
                        {'#','#','#','#','#','#','#','#','#','#','#','#'},
                        {'#','#','#','#','#','#','#','#','#','#','#','#'},
                        {'#','#','#','#','#','#','#','#','#','#','#','#'}
                   },
                   spawn = false
                },

            };

            return list;
        }




        public static void ProcedurGen()
        {
            Random random = new Random();
            RoomSample[] list = List();
            RoomSample[,] worldGen = new RoomSample[4, 4];
            for (int i = 0; i < 4; i++)
            {

                for (int j = 0; j < 4; j++)
                {
                    //Начало генерации верхний левый угол
                    if (i == 0 && j == 0)
                    {
                        List<RoomSample> variat = new List<RoomSample>();
                        int iter = 0;
                        for (int k = 0; k < list.Length; k++)
                        {

                            if (list[k].upDoor == false && list[k].leftDoor == false && list[k].downDoor == true && list[k].rightDoor == true)
                            {
                                variat.Add(list[k]);
                                iter++;
                            }

                        }
                        worldGen[i, j] = variat[random.Next(iter)];

                    }
                    //Верхний правый угол
                    else if (i == 0 && j == 3)
                    {
                        List<RoomSample> variat = new List<RoomSample>();
                        int iter = 0;
                        if (worldGen[0, 2].rightDoor == true)
                        {
                            for (int k = 0; k < list.Length; k++)
                            {
                                if (list[k].upDoor == false && list[k].leftDoor == true && list[k].rightDoor == false)
                                {
                                    variat.Add(list[k]);
                                    iter++;
                                }
                            }
                        }
                        if (iter != 0)
                            worldGen[i, j] = variat[random.Next(iter)];
                        else
                            worldGen[i, j] = list[15];
                    }
                    //Между углами с вверху
                    else if (i == 0 && 0 < j && j < 3)
                    {
                        List<RoomSample> variat = new List<RoomSample>();
                        int iter = 0;
                        if (worldGen[0, j - 1].rightDoor == true)
                        {
                            for (int k = 0; k < list.Length; k++)
                            {
                                if (list[k].upDoor == false && list[k].leftDoor == true)
                                {
                                    variat.Add(list[k]);
                                    iter++;
                                }
                            }
                        }
                        if (iter != 0)
                            worldGen[i, j] = variat[random.Next(iter)];
                        else
                            worldGen[i, j] = list[15];
                    }
                    //Нижний левый угол
                    else if (i == 3 && j == 0)
                    {
                        List<RoomSample> variat = new List<RoomSample>();
                        int iter = 0;
                        if (worldGen[i - 1, 0].downDoor == true)
                        {
                            for (int k = 0; k < list.Length; k++)
                            {
                                if (list[k].upDoor == true && list[k].leftDoor == false && list[k].downDoor == false)
                                {
                                    variat.Add(list[k]);
                                    iter++;
                                }
                            }
                        }
                        if (iter != 0)
                            worldGen[i, j] = variat[random.Next(iter)];
                        else
                            worldGen[i, j] = list[15];
                    }
                    //Конец генерации нижний правый угол
                    else if (i == 3 && j == 3)
                    {
                        List<RoomSample> variat = new List<RoomSample>();
                        int iter = 0;

                        if (worldGen[3, 2].rightDoor == true && worldGen[2, 3].downDoor == true)
                        {

                            for (int k = 0; k < list.Length; k++)
                            {
                                if (list[k].downDoor == false && list[k].rightDoor == false && list[k].leftDoor == true && list[k].upDoor == true)
                                {
                                    variat.Add(list[k]);
                                    iter++;
                                }
                            }

                        }
                        else if (worldGen[2, 3].downDoor == true)
                        {

                            for (int k = 0; k < list.Length; k++)
                            {
                                if (list[k].downDoor == false && list[k].rightDoor == false && list[k].leftDoor == false && list[k].upDoor == true)
                                {
                                    variat.Add(list[k]);
                                    iter++;
                                }
                            }

                        }
                        else if (worldGen[3, 2].rightDoor == true)
                        {
                            for (int k = 0; k < list.Length; k++)
                            {
                                if (list[k].downDoor == false && list[k].rightDoor == false && list[k].leftDoor == true && list[k].upDoor == false)
                                {
                                    variat.Add(list[k]);
                                    iter++;
                                }
                            }
                        }
                        if (iter != 0)
                            worldGen[i, j] = variat[random.Next(iter)];
                        else
                            worldGen[i, j] = list[15];
                    }
                    //Левый край карты
                    else if (j == 0 && 0 < i && i < 3)
                    {
                        List<RoomSample> variat = new List<RoomSample>();
                        int iter = 0;
                        if (worldGen[i - 1, 0].downDoor == true)
                        {
                            for (int k = 0; k < list.Length; k++)
                            {
                                if (list[k].upDoor == true && list[k].leftDoor == false)
                                {
                                    variat.Add(list[k]);
                                    iter++;
                                }
                            }
                        }
                        if (iter != 0)
                            worldGen[i, j] = variat[random.Next(iter)];
                        else
                            worldGen[i, j] = list[15];
                    }
                    //Правый край карты
                    else if (j == 3 && 0 < i && i < 3)
                    {
                        List<RoomSample> variat = new List<RoomSample>();
                        int iter = 0;

                        if (worldGen[i - 1, j].downDoor == true && worldGen[i, j - 1].rightDoor == true)
                        {
                            for (int k = 0; k < list.Length; k++)
                            {
                                if (list[k].upDoor == true && list[k].leftDoor == true && list[k].rightDoor == false)
                                {
                                    variat.Add(list[k]);
                                    iter++;
                                }
                            }
                        }
                        else if (worldGen[i, j - 1].rightDoor == true)
                        {
                            for (int k = 0; k < list.Length; k++)
                            {
                                if (list[k].rightDoor == false && list[k].upDoor == false && list[k].leftDoor == true)
                                {
                                    variat.Add(list[k]);
                                    iter++;
                                }
                            }
                        }
                        else if (worldGen[i - 1, j].downDoor == true)
                        {
                            for (int k = 0; k < list.Length; k++)
                            {
                                if (list[k].leftDoor == false && list[k].upDoor == true && list[k].rightDoor == false)
                                {
                                    variat.Add(list[k]);
                                    iter++;
                                }
                            }
                        }
                        if (iter != 0)
                            worldGen[i, j] = variat[random.Next(iter)];
                        else
                            worldGen[i, j] = list[15];
                    }
                    //Нижняя граница середина
                    else if (i == 3 && 0 < j && j < 3)
                    {
                        List<RoomSample> variat = new List<RoomSample>();
                        int iter = 0;

                        if (worldGen[2, j].downDoor == true && worldGen[3, j - 1].rightDoor == true)
                        {
                            for (int k = 0; k < list.Length; k++)
                            {
                                if (list[k].upDoor == true && list[k].leftDoor == true && list[k].downDoor == false)
                                {
                                    variat.Add(list[k]);
                                    iter++;
                                }
                            }
                        }
                        else if (worldGen[3, j - 1].rightDoor == true)
                        {
                            for (int k = 0; k < list.Length; k++)
                            {
                                if (list[k].leftDoor == true && list[k].downDoor == false && list[k].upDoor == false)
                                {
                                    variat.Add(list[k]);
                                    iter++;
                                }
                            }
                        }
                        else if (worldGen[2, j].downDoor == true)
                        {
                            for (int k = 0; k < list.Length; k++)
                            {
                                if (list[k].leftDoor == false && list[k].downDoor == false && list[k].upDoor)
                                {
                                    variat.Add(list[k]);
                                    iter++;
                                }
                            }
                        }
                        if (iter != 0)
                            worldGen[i, j] = variat[random.Next(iter)];
                        else
                            worldGen[i, j] = list[15];
                    }
                    //Середина
                    else if (0 < j && j < 3 && 0 < i && i < 3)
                    {
                        List<RoomSample> variat = new List<RoomSample>();
                        int iter = 0;

                        if (worldGen[(i - 1), j].downDoor == true && worldGen[i, j - 1].rightDoor == true)
                        {
                            for (int k = 0; k < list.Length; k++)
                            {
                                if (list[k].upDoor == true && list[k].leftDoor == true)
                                {
                                    variat.Add(list[k]);
                                    iter++;
                                }
                            }
                        }
                        else if (worldGen[i, j - 1].rightDoor == true)
                        {
                            for (int k = 0; k < list.Length; k++)
                            {
                                if (list[k].leftDoor == true && list[k].upDoor == false)
                                {
                                    variat.Add(list[k]);
                                    iter++;
                                }
                            }
                        }
                        else if (worldGen[(i - 1), j].downDoor == true)
                        {
                            for (int k = 0; k < list.Length; k++)
                            {
                                if (list[k].upDoor == true && list[k].leftDoor == false)
                                {
                                    variat.Add(list[k]);
                                    iter++;
                                }
                            }
                        }
                        if (iter != 0)
                            worldGen[i, j] = variat[random.Next(iter)];
                        else
                            worldGen[i, j] = list[15];
                    }

                }
            }

            List <Obstacles> listObstracles = Obstacles.GetObstracles();
            int rand;
            for (int i = 0; i < 4; i++)
            {
                for(int j = 0; j < 4; j++)
                {
                    if (i == 0 && j == 0)
                        continue;
                    rand = random.Next(listObstracles.Count);
                    for (int y  = 1, _y = 0; y < 6; y++, _y++)
                    {
                        for (int x = 1, _x = 0; x < 11; x++, _x++)
                        {
                            if (worldGen[i,j].spawn == true)  
                                worldGen[i, j].room[y,x] = listObstracles[rand].roomObstacles[_y,_x];
                        }
                    }
                }
            }

            int[] nextY1 = new int[] { 5, 12, 19, 26 };
            int[] nextX1 = new int[] { 5, 17, 29, 41 };
            int[] nextY2 = new int[] { 11, 18, 25, 32 };
            int[] nextX2 = new int[] { 16, 28, 40, 52 };
            for (int i = 0; i <= 3; i++)
            {
                for (int j = 0; j <= 3; j++)
                {

                    for (int y = nextY1[i], _y = 0; y <= nextY2[i]; y++, _y++)
                    {
                        for (int x = nextX1[j], _x = 0; x <= nextX2[j]; x++, _x++)
                        {
                            MapTool.World[y, x] = worldGen[i, j].room[_y, _x];
                        }
                        
                    }

                    if (worldGen[i, j].spawn == true && !(i == 0 && j == 0))
                    {
                        Mob mob = new Mob();
                        mob.Spawn(out mob, nextX1[j] + 1, nextX2[j] - 1, nextY1[i] + 1, nextY2[i] - 1);
                        Mob.listOfCurentMobs.Add(mob);
                        if (GameStats.killBoss > 2)
                        {
                            for (i = 1; i < GameStats.killBoss - 1; i++)
                            {
                                mob.Spawn(out mob, nextX1[j] + 1, nextX2[j] - 1, nextY1[i] + 1, nextY2[i] - 1);
                                Mob.listOfCurentMobs.Add(mob);
                            }
                        }
                    }
      
                }
            }
        }
    }
}
