using AlgorithmExercise;
using System;

namespace ProcGenFollowAlong
{
    enum TileType
    {
        Water,
        Grass,
        Ice,
        DeepWater,
        None
    }

    internal class Program
    {
        static Dictionary<TileType, ConsoleColor> tileColors = new Dictionary<TileType, ConsoleColor>()
        {
            {TileType.Water, ConsoleColor.Blue },
            {TileType.Grass, ConsoleColor.Green },
            {TileType.Ice, ConsoleColor.White },
            {TileType.DeepWater, ConsoleColor.DarkBlue },
            {TileType.None, ConsoleColor.Cyan },
        };


        static public int mapWidth = 20;
        static public int mapHeight = 20;

        static Random random = new Random();

        
        static int minIsland = 2;
        static int maxIsland = 5;

        static int minIslandGrowth = 5;
        static int maxIslandGrowth = 15;

        static TileType massTile = TileType.Grass; 

        static TileType[,] mapBaseLayer = new TileType[mapWidth, mapHeight];
        static public TileType[,] islandLayer = new TileType[mapWidth, mapHeight];

        static public List<(int, int)> islandStartingCoords = new List<(int, int)>(); 

        static public BigIsland bigIsland = new BigIsland();
        static public SmallIsland smallIsland = new SmallIsland();

        

        static void ExpandIsland(TileType massTile, (int, int) islandGrowthRange) 
        {
            foreach((int, int) coord in islandStartingCoords) 
            {
                (int, int) currentCoord = coord;
                int expansion = random.Next(islandGrowthRange.Item1, islandGrowthRange.Item2);
                
                for(int i = 0; i < expansion; i++) 
                {
                    (int, int) expDir = (random.Next(-1, 2), random.Next(-1, 2));
                    if (expDir.Item1 + currentCoord.Item1 < 0) continue;
                    if (expDir.Item1 + currentCoord.Item1 > mapWidth - 1) continue;
                    if (expDir.Item2 + currentCoord.Item2 < 0) continue;
                    if (expDir.Item2 + currentCoord.Item2 > mapHeight - 1) continue;

                    currentCoord = (currentCoord.Item1 + expDir.Item1, currentCoord.Item2 + expDir.Item2);

                    islandLayer[currentCoord.Item1, currentCoord.Item2] = massTile; 
                }
            }
        }

        static void InitializeMap() 
        {
            // loop through both dimensions, set to water color
            for (int i = 0; i < mapBaseLayer.GetLength(0); i++) 
            {
                for(int j = 0;  j < mapBaseLayer.GetLength(1); j++) 
                {
                    mapBaseLayer[j, i] = TileType.DeepWater;
                    islandLayer[j, i] = TileType.None; 
                }
            }
        }

        static void DrawMap(TileType[][,] mapLayers) 
        {
            foreach (TileType[,] map in mapLayers) 
            {
                for(int i = 0; i < map.GetLength(0); i++) 
                {
                    for(int j = 0; j < map.GetLength(1); j++) 
                    {
                        // set cursor position
                        // Print the correct color
                        // set background color
                        if (map[j, i] == TileType.None) continue;
                        Console.SetCursorPosition(j * 2, i);
                        Console.BackgroundColor = tileColors[map[j, i]];
                        Console.Write("  "); 

                    }
                }
            }
        }

        static void AddTrimToIslands(TileType trimType, TileType islandType) 
        {
            for(int i = 0; i < islandLayer.GetLength(0); i++) 
            {
                for(int j = 0; j < islandLayer.GetLength(1); j++) 
                {
                    if (islandLayer[j,i] == islandType) 
                    {
                        List<(int, int)> neighbours = GetNeighbourCoords((j, i));
                        foreach ((int, int) coord in neighbours) 
                        {
                            if (islandLayer[j + coord.Item1, i + coord.Item2] != islandType)
                            {
                                islandLayer[j + coord.Item1, i + coord.Item2] = trimType;
                            }
                        }
                    }
                }
            }
        }

        static List<(int, int)> GetNeighbourCoords((int, int) inputCoord) 
        {
            List<(int, int)> neighbours = new List<(int, int)>();

            for(int i = -1; i < 2; i++) 
            {
                for(int j = -1; j < 2; j++) 
                {
                    if(i == 0  && j == 0) continue;
                    if (inputCoord.Item1 + j < 0) continue;
                    if(inputCoord.Item1 + j > mapWidth - 1) continue;
                    if(inputCoord.Item2 + i < 0) continue;
                    if(inputCoord.Item2 + i > mapHeight - 1) continue;

                    neighbours.Add((j, i)); 
                }
            }

            return neighbours; 
        }


        static (int, int) SeedIsland(TileType tileType) 
        {
            // Choose random x / y
            int randX = random.Next(0, mapWidth); 
            int randY = random.Next(0, mapHeight);

            islandLayer[randX, randY] = tileType; 
            return (randX, randY);
        }

        static void MergeLayer(TileType[,] destination, TileType[,] source) 
        {
            if (source.GetLength(0) != destination.GetLength(0) || source.GetLength(1) != destination.GetLength(1)) 
            {
                throw new ArgumentException("Destinarion and Source should be same size"); 
            }

            for(int i = 0; i < destination.GetLength(0); i++) 
            {
                for(int j = 0; j < destination.GetLength(1); j++) 
                {
                    if (source[j,i] == TileType.None) continue;

                    destination[j,i] = source[j,i];
                }
            }
        }


        static void CreateIslands(TileType massTile, TileType trimTile, (int,int) islandAmtRange, (int,int) islandGrowthRange)
        {
            islandStartingCoords.Clear();
            amountOfIslands = random.Next(minIsland, maxIsland);

            for (int i = 0; i < amountOfIslands; i++)
            {
                islandStartingCoords.Add(SeedIsland(massTile));
            }

            // Choose to expand to be a small island or big island
            bigIsland.ExpandIsland(massTile, (islandGrowthRange));
            //smallIsland.ExpandIsland(massTile,(islandGrowthRange));

            // Add trim
            AddTrimToIslands(trimTile, massTile);
            MergeLayer(mapBaseLayer, islandLayer); 


        }

        static int amountOfIslands; 

        static void Main(string[] args)
        {
            while (true)
            {
                InitializeMap();

                //CreateIslands(TileType.Water, TileType.DeepWater, (2, 4), (3, 12));

                int islands = random.Next(minIsland, maxIsland);
                CreateIslands(TileType.Grass, TileType.Water, (2, 5), (5, 15));

                DrawMap(new TileType[][,] { mapBaseLayer, islandLayer });

                Console.ReadKey();
            }

        }
    }
}