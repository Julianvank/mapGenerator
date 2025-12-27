using System.Windows.Media;

namespace mapGenerator.Tiles
{
    public abstract class Tile
    {
        public int Weight { get; set; }
        public HashSet<Type> AllowedAdjacentTiles { get; private set; }

        public Color Color { get; private set; } = Colors.BlueViolet;

        protected Tile(int weight, Color color)
        {
            Weight = weight;
            Color = color;
            AllowedAdjacentTiles = new HashSet<Type>();
        }

        public void AddAllowedAdjacent<T>() where T : Tile
        {
            AllowedAdjacentTiles.Add(typeof(T));
        }

        public abstract string GetTileType();
    }
}

