using System;
using System.Collections.Generic;
using MapVisualisation;

namespace MapVisualisation
{
    public class TileSpawner
    {
        // private List<ITile> tiles;
        // private List<int> cumulativeWeights;
        //
        // private static Random _rnd = new Random();
        //
        // private List<WeightedTile> tiles;
        // public TileSpawner()
        // {
        //     tiles = new List<WeightedTile>();
        //     tiles.Add(new WeightedTile(new Water(), 60));
        //     tiles.Add(new WeightedTile(new Grass(), 20));
        //     tiles.Add(new WeightedTile(new Forest(), 20));
        //
        //     int totalWeight = 0;
        //     foreach (WeightedTile tile in tiles)
        //     {
        //         totalWeight += tile.Weight;
        //     }
        //
        // }
        //
        // private void testMethod()
        // {
        //     int totalWeight = 0;
        //     foreach (WeightedTile tile in tiles)
        //     {
        //         totalWeight += tile.Weight;
        //     }
        //     
        //     Dictionary<ITile, int> result = new Dictionary<ITile, int>();
        //
        //     for (int i = 0; i < 1000; i++)
        //     {
        //         var selectedTile = GetWeightedTile(tiles, totalWeight);
        //         if (selectedTile != null)
        //         {
        //             if (result.ContainsKey(selectedTile.Tile))
        //             {
        //                 result[selectedTile.Tile] += 1;
        //             }
        //             else
        //             {
        //                 result.Add(selectedTile.Tile, 1);
        //             }
        //         }
        //     }
        //     Console.WriteLine("Water: " + result[0]);
        //     Console.WriteLine("Grass: " + result[new Grass()]);
        //     Console.WriteLine("Forest: " + result[new Forest()]);
        // }
        //
        // public static WeightedTile GetWeightedTile(List<WeightedTile> tiles, int totalWeight)
        // {
        //     int randomNumber = _rnd.Next(0, totalWeight);
        //
        //     WeightedTile selectedTile = null;
        //     foreach (WeightedTile tile in tiles)
        //     {
        //         if (randomNumber < tile.Weight)
        //         {
        //             selectedTile = tile;
        //             break;
        //         }
        //         randomNumber -= tile.Weight;
        //     }
        //     return selectedTile;
        // }
        //
    }

}

public class WeightedTile
{
    public ITile Tile { get; set; }
    public int Weight { get; set; }

    public WeightedTile(ITile tile, int weight)
    {
        Tile = tile;
        Weight = weight;
    }
}