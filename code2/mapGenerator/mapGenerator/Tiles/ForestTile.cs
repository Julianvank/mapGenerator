using System.Windows.Media;

namespace mapGenerator.Tiles;

public class ForestTile : Tile
{
    public ForestTile() : base(2, Colors.ForestGreen)
    {
        AddAllowedAdjacent<GrassTile>();
        AddAllowedAdjacent<ForestTile>();
    }

    public override string GetTileType()
    {
        return "Forest";
    }
}