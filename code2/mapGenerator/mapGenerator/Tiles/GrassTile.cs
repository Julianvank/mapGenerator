using System.Windows.Media;

namespace mapGenerator.Tiles;

public class GrassTile : Tile
{
    public GrassTile() : base(2, Colors.LawnGreen)
    {
        AddAllowedAdjacent<BeachTile>();
        AddAllowedAdjacent<ForestTile>(); 
        AddAllowedAdjacent<GrassTile>(); 
    }

    public override string GetTileType()
    {
        return "Grass";
    }
    

}