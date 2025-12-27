using System.Windows.Media;

namespace MapVisualisation
{
    public class Water : ITile
    {
        public Water()
        {
            
        }
        /// <inheritdoc />
        public Water(int x, int y) : base(x, y)
        {
        }

        /// <inheritdoc />
        public SolidColorBrush GetColour()
        {
            return Brushes.Aqua;
        }
    }
}