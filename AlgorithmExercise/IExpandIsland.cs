using ProcGenFollowAlong;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmExercise
{
    internal interface IExpandIsland
    {
        public void ExpandIsland(TileType massTile, (int, int) islandGrowthRange); 

    }

    class BigIsland : IExpandIsland 
    {
        public void ExpandIsland(TileType massTile, (int, int) islandGrowthRange)
        {
            Random random = new Random();

            foreach((int,int) coord in Program.islandStartingCoords) 
            {
                (int, int) currentCoord = coord;
                int expansion = islandGrowthRange.Item2 + islandGrowthRange.Item1;

                for (int i = 0; i < expansion; i++) 
                {
                    for (int j = 0; j < 10; j++)
                    {
                        (int, int) expDir = (random.Next(-1, 2), random.Next(-1, 2));
                        if (expDir.Item1 + currentCoord.Item1 < 0) continue;
                        if (expDir.Item1 + currentCoord.Item1 > Program.mapWidth - 1) continue;
                        if (expDir.Item2 + currentCoord.Item2 < 0) continue;
                        if (expDir.Item2 + currentCoord.Item2 > Program.mapHeight - 1) continue;

                        currentCoord = (currentCoord.Item1 + expDir.Item1, currentCoord.Item2 + expDir.Item2);

                        Program.islandLayer[currentCoord.Item1, currentCoord.Item2] = massTile;
                    }
                }
            }
        }
    }

    class SmallIsland : IExpandIsland 
    {
        Random random = new Random(); 

        public void ExpandIsland(TileType massTile, (int, int) islandGrowthRange)
        {
            foreach ((int, int) coord in Program.islandStartingCoords)
            {
                (int, int) currentCoord = coord;
                int expansion = random.Next(islandGrowthRange.Item1, islandGrowthRange.Item2);

                for (int i = 0; i < expansion; i++)
                {
                    (int, int) expDir = (random.Next(-1, 2), random.Next(-1, 2));
                    if (expDir.Item1 + currentCoord.Item1 < 0) continue;
                    if (expDir.Item1 + currentCoord.Item1 > Program.mapWidth - 1) continue;
                    if (expDir.Item2 + currentCoord.Item2 < 0) continue;
                    if (expDir.Item2 + currentCoord.Item2 > Program.mapHeight - 1) continue;

                    currentCoord = (currentCoord.Item1 + expDir.Item1, currentCoord.Item2 + expDir.Item2);

                    Program.islandLayer[currentCoord.Item1, currentCoord.Item2] = massTile;
                }
            }
        }
    }
}
