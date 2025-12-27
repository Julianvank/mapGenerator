using System;
using System.Collections.Generic;
using System.Windows.Media;
using MapVisualisation;

namespace MapVisualisation
{
    public abstract class ITile
    {
        
        private int x, y;

        protected ITile()
        {
            
        }
        
        protected ITile(int x = 0, int y = 0)
        {
            this.x = x;
            this.y = y;
        }
        
        public SolidColorBrush GetColour()
        {
            return Brushes.BlueViolet;
        }
        

       
    }
}

