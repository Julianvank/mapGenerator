using System.Collections.Generic;

namespace MapVisualisation
{
    public class GenerateWFC
    {
        public ITile[,] GenerateMap(int  width, int height)
        {
            var tiles = new ITile[height, width];

            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    var tempTile = new TileSpawner();
                    // tiles[i, j] = TileSpawner.GetWeightedTile();
                }
            }
            return  tiles;
        }
    }
}