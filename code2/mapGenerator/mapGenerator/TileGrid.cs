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

    private Tile PickRandomTile()
    {
        Random rand = new Random();
        int totalWeight = tiles.Sum(t => t.Weight);
        int randomNumber = rand.Next(0, totalWeight);

        foreach (var tile in tiles)
        {
            if (randomNumber < tile.Weight)
            {
                return tile; // Select the tile based on weight
            }
            randomNumber -= tile.Weight;
        }
        return tiles[0]; // Fallback to the first tile if none are selected
    }

    private Tile PickWeightedRandomTile(List<Tile> possibleTiles)
    {
        if (possibleTiles.Count == 0)
            return null; // No available tile

        Random rand = new Random();
        int totalWeight = possibleTiles.Sum(t => t.Weight);
        int randomNumber = rand.Next(0, totalWeight);

        foreach (var tile in possibleTiles)
        {
            if (randomNumber < tile.Weight)
            {
                return tile; // Select based on possible tiles' weights
            }
            randomNumber -= tile.Weight;
        }
        return possibleTiles[0]; // Fallback
    }
}