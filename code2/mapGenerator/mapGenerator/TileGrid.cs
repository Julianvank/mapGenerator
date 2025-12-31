using mapGenerator.Tiles;

namespace mapGenerator;

public class TileGrid
{
    private Tile[,] grid;
    private int width, height;
    private List<Tile> tiles;

    public int Width => width;
    public int Height => height;

    public TileGrid(int width, int height, List<Tile> tileList)
    {
        this.width = width;
        this.height = height;
        this.tiles = tileList;
        grid = new Tile[width, height];
        GenerateGrid();
    }
    
    Dictionary<(int,int), double> _entropies = new Dictionary<(int, int), double>();

    private Dictionary<(int, int), double> InitialiseEntropies()
    {
        return null;
    }


    private void GenerateGrid()
    {
        // Initialize the first tile
        grid[0, 0] = PickRandomTile();
        
        // Fill the rest of the grid
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (grid[x, y] == null) // Only fill empty tiles
                {
                    grid[x, y] = PlaceTile(x, y);
                }
            }
        }
    }
    
    private Tile PlaceTile(int x, int y)
    {
        List<Tile> possibleTiles = tiles.ToList(); // Start with all tile options

        // Check adjacent tiles for allowed types
        if (x > 0 && grid[x - 1, y] != null) // Check left
            possibleTiles = possibleTiles
                .Where(t => t.AllowedAdjacentTiles.Contains(grid[x - 1, y].GetType())).ToList();
        if (y > 0 && grid[x, y - 1] != null) // Check down
            possibleTiles = possibleTiles
                .Where(t => t.AllowedAdjacentTiles.Contains(grid[x, y - 1].GetType())).ToList();
        if (x < width - 1 && grid[x + 1, y] != null) // Check right
            possibleTiles = possibleTiles
                .Where(t => t.AllowedAdjacentTiles.Contains(grid[x + 1, y].GetType())).ToList();
        if (y < height - 1 && grid[x, y + 1] != null) // Check up
            possibleTiles = possibleTiles
                .Where(t => t.AllowedAdjacentTiles.Contains(grid[x, y + 1].GetType())).ToList();

        return PickWeightedRandomTile(possibleTiles);
    }
    
    public Tile GetTile(int x, int y)
    {
        return grid[x, y];
    }

    private Tile PickWeightedRandomTile(List<Tile> possibleTiles)
    {
        if (possibleTiles == null || possibleTiles.Count == 0)
            return null;

        Random rand = new Random();
        int maxWeight = possibleTiles.Max(t => t.Weight);
    
        while (true)
        {
            // Randomly select a tile
            Tile candidate = possibleTiles[rand.Next(possibleTiles.Count)];
        
            // Probability check
            if (rand.Next(maxWeight) < maxWeight / candidate.Weight)
            {
                return candidate;
            }
        }
    }

    private Tile PickRandomTile()
    {
        return PickWeightedRandomTile(tiles);
    }
    
    private Tile CalculateAndSelectTileByEntropy(int x, int y)
{
    // Get possible tiles for this location based on constraints
    List<Tile> possibleTiles = GetPossibleTilesForLocation(x, y);

    if (possibleTiles == null || possibleTiles.Count == 0)
        return null;

    // Calculate entropy for each possible tile
    List<(Tile tile, double entropy)> tileEntropies = CalculateTileEntropies(possibleTiles);

    // Sort tiles by entropy (lowest entropy first)
    tileEntropies.Sort((a, b) => a.entropy.CompareTo(b.entropy));

    // Select a tile from the lowest entropy tiles
    return SelectTileWithLowestEntropy(tileEntropies);
}

private List<(Tile tile, double entropy)> CalculateTileEntropies(List<Tile> possibleTiles)
{
    var tileEntropies = new List<(Tile tile, double entropy)>();

    foreach (Tile tile in possibleTiles)
    {
        double totalWeight = possibleTiles.Sum(t => t.Weight);
        double tileWeight = tile.Weight;

        // Shannon Entropy Calculation
        // log(sum(weight)) - (sum(weight * log(weight)) / sum(weight))
        double entropy = Math.Log(totalWeight) - 
                         (tileWeight * Math.Log(tileWeight) / totalWeight);

        tileEntropies.Add((tile, entropy));
    }

    return tileEntropies;
}

private Tile SelectTileWithLowestEntropy(List<(Tile tile, double entropy)> tileEntropies)
{
    // Find the lowest entropy value
    double lowestEntropy = tileEntropies[0].entropy;

    // Collect all tiles with the lowest entropy
    var lowestEntropyTiles = tileEntropies
        .Where(te => Math.Abs(te.entropy - lowestEntropy) < 0.0001)
        .ToList();

    // Randomly select from tiles with lowest entropy
    Random rand = new Random();
    return lowestEntropyTiles[rand.Next(lowestEntropyTiles.Count)].tile;
}

// Modified grid generation method
private void GenerateGridWithEntropy()
{
    // Initialize the first tile randomly
    grid[0, 0] = PickRandomTile();
    
    // Fill the rest of the grid using entropy-based selection
    for (int x = 0; x < width; x++)
    {
        for (int y = 0; y < height; y++)
        {
            if (grid[x, y] == null) // Only fill empty tiles
            {
                grid[x, y] = CalculateAndSelectTileByEntropy(x, y);
            }
        }
    }
}
    
    // private Tile PickRandomTile()
    // {
    //     Random rand = new Random();
    //     int totalWeight = tiles.Sum(t => t.Weight);
    //     int randomNumber = rand.Next(0, totalWeight);
    //
    //     foreach (var tile in tiles)
    //     {
    //         if (randomNumber < tile.Weight)
    //         {
    //             return tile; // Select the tile based on weight
    //         }
    //         randomNumber -= tile.Weight;
    //     }
    //     return tiles[0]; // Fallback to the first tile if none are selected
    // }

    // private Tile PickWeightedRandomTile(List<Tile> possibleTiles)
    // {
    //     if (possibleTiles.Count == 0)
    //         return null; // No available tile
    //
    //     Random rand = new Random();
    //     int totalWeight = possibleTiles.Sum(t => t.Weight);
    //     int randomNumber = rand.Next(0, totalWeight);
    //
    //     foreach (var tile in possibleTiles)
    //     {
    //         if (randomNumber < tile.Weight)
    //         {
    //             return tile; // Select based on possible tiles' weights
    //         }
    //         randomNumber -= tile.Weight;
    //     }
    //     return possibleTiles[0]; // Fallback
    // }
    // private Tile PickWeightedRandomTile(List<Tile> possibleTiles)
    // {
    //     // Early exit for empty list
    //     if (possibleTiles == null || possibleTiles.Count == 0)
    //         return null;
    //
    //         // Ensure thread-safe random number generation
    //         Random rand = new Random();
    //
    //         // Calculate total weight efficiently
    //         int totalWeight = possibleTiles.Sum(t => t.Weight);
    //
    //         // Generate a random number within the total weight range
    //         int randomNumber = rand.Next(totalWeight);
    //
    //         // Cumulative weight selection
    //         int cumulativeWeight = 0;
    //     foreach (var tile in possibleTiles)
    //     {
    //         cumulativeWeight += tile.Weight;
    //         if (randomNumber < cumulativeWeight)
    //         {
    //             return tile;
    //         }
    //     }
    //
    //         // Fallback to last tile if something unexpected occurs
    //         return possibleTiles[^1]; // C# 8.0+ index from end syntax
    // }
}