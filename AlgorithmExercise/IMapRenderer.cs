using ProcGenFollowAlong;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmExercise
{
    internal interface IMapRenderer
    {
        public void DrawMap(TileType[][,] mapLayers);
        
    }
}
