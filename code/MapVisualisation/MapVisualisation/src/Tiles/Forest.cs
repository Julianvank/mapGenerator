using System.Windows.Media;

namespace MapVisualisation
{
    public class Forest : ITile
    {
        public Forest()
        {
            
        }
        
        /// <inheritdoc />
        public Forest(int x, int y) : base(x, y)
        {
        }

        public SolidColorBrush GetColour()
        {
            return Brushes.ForestGreen;
        }
    }
}