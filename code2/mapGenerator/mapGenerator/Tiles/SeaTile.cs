using System.Windows.Media;

namespace mapGenerator.Tiles
{
    public class SeaTile : Tile
    {
        public SeaTile() : base(2, Colors.Blue)
        {
            AddAllowedAdjacent<SeaTile>();
            AddAllowedAdjacent<BeachTile>();
        }

        public override string GetTileType()
        {
            return "Sea";
        }
    }
}