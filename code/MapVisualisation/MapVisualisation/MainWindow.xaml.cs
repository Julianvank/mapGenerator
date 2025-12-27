using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace MapVisualisation
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int maxColumns = 10;
        private int maxRows = 10;
        private int TileSize = 40;
        private ITile[,] map = new ITile[10, 10];
        int border = 5;


        private void Window_ContentRendered(object sender, EventArgs e)
        {
            TileSize = (int)Math.Round((MapCanvas.Height - border * 2) / 5 * 4) / maxRows;
            // DrawGameArea();
            GenerateMap();
            DrawMap();
        }

        private void DrawGameArea()
        {
            bool doneDrawingBackground = false;
            int nextX = 0;
            int nextY = 0;
            int rowCounter = 0;
            int columnCounter = 0;
            bool nextIsOdd = false;

            while (!doneDrawingBackground)
            {
                Rectangle rect = new Rectangle
                {
                    Width = TileSize,
                    Height = TileSize,
                    Fill = nextIsOdd ? Brushes.White : Brushes.Black
                };

                MapCanvas.Children.Add(rect);
                Canvas.SetTop(rect, nextY);
                Canvas.SetLeft(rect, nextX);

                nextIsOdd = !nextIsOdd;
                nextX += TileSize;
                columnCounter++;

                if (columnCounter >= maxColumns)
                {
                    nextX = 0;
                    columnCounter = 0;
                    nextY += TileSize;
                    rowCounter++;
                    nextIsOdd = (rowCounter % 2 != 0);
                }

                if (rowCounter >= maxRows)
                {
                    doneDrawingBackground = true;
                }
            }
        }

        private void GenerateMap()
        {
            var algo = new GenerateWFC();
            map = algo.GenerateMap(maxRows, maxColumns);
            // for (int i = 0; i < map.GetLength(0); i++)
            // {
            //     for (int j = 0; j < map.GetLength(1); j++)
            //     {
            //         map[j, i] = new Grass();
            //     }
            // }
        }

        private void DrawMap()
        {
            TileSize = (int)Math.Round((MapCanvas.Height - border * 2) / 5 * 4) / maxRows;
            int xPos = border;
            int yPos = border;


            for (int i = 0; i < maxRows; i++)
            {
                for (int j = 0; j < maxColumns; j++)
                {
                    ITile tile = map[i, j];

                    Rectangle rect = new Rectangle
                    {
                        Width = TileSize,
                        Height = TileSize,
                        Fill = tile.GetColour()
                    };

                    MapCanvas.Children.Add(rect);
                    Canvas.SetTop(rect, yPos);
                    Canvas.SetLeft(rect, xPos);

                    xPos += TileSize;
                }

                yPos += TileSize;
                xPos = border;
            }
        }
    }
}