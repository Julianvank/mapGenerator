using System;

namespace MapVisualisation
{
    public class TileFactory
    {
        
        private ITile[] neighbourTiles;

        public TileFactory(ITile[] neighbourTiles)
        {
            if (neighbourTiles.Length != 4) throw new Exception("Received incorrect neighbours");
            this.neighbourTiles = neighbourTiles;
        }
        
        
    }
}