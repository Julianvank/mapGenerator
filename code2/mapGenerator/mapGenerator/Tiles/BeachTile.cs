using System.Windows.Media;

namespace mapGenerator.Tiles;

public class BeachTile : Tile
{
    /// <inheritdoc />
    public BeachTile() : base(5, Colors.SandyBrown)
    {
        AddAllowedAdjacent<BeachTile>();
        AddAllowedAdjacent<SeaTile>();
        AddAllowedAdjacent<GrassTile>();
    }

    public override string GetTileType()
    {
        return "Beach";
    }
}