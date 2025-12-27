using System.Windows.Media;

namespace MapVisualisation
{
    public class Grass : ITile
    {

        public Grass()
        {
            
        }
        /// <inheritdoc />
        public Grass(int x, int y) : base(x, y)
        {
        }

        /// <inheritdoc />
        public SolidColorBrush GetColour()
        {
            return Brushes.Green;
        }
    }
}