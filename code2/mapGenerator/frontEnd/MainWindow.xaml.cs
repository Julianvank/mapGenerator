using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using mapGenerator;
using mapGenerator.Tiles;

namespace frontEnd;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private TileGrid tileGrid; // Declare the TileGrid
    private int TileSize = 40; // Define size of each tile
    private const int Border = 5; // Define border size

    public MainWindow()
    {
        InitializeComponent();

        GenerateMap(1, 1);
    }

    private void GenerateMap(int rows, int columns)
    {
        List<Tile> tiles = new List<Tile>
        {
            new SeaTile(),
            new BeachTile(),
            new GrassTile(),
            new ForestTile()
        };

        tileGrid = new TileGrid(rows, columns, tiles); // Create new TileGrid
        DrawMap(); // Call draw method to visualize the new grid
        // PrintGrid();
    }

    private void GenerateButton_Click(object sender, RoutedEventArgs e)
    {
        if (int.TryParse(RowInput.Text, out int rows) && int.TryParse(ColInput.Text, out int columns))
        {
            TileSize = calculateSquareSize(MapCanvas, rows, columns);
            // if (TileSize <= 0)
            // {
            //     MessageBox.Show(
            //         "Calculated TileSize is invalid for. A part of the map might not be shown");
            //     TileSize = 1;
            // }

            GenerateMap(rows, columns);
        }
        else
        {
            MessageBox.Show("Please enter valid numbers for rows and columns."); // Error handling for input
        }
    }

    private int calculateSquareSize(Canvas canvas, int rows, int columns)
    {
        double currentHeight = canvas.ActualHeight;
        double currentWidth = canvas.ActualWidth;

        // var posWidth = (int)Math.Round((currentWidth - Border * 2) / 5 * 4) / columns;
        var posWidth = Math.Floor((currentWidth) / columns);
        // var posHeight = (int)Math.Round((currentHeight - Border * 2)) / rows;
        var posHeight = Math.Floor((currentHeight) / rows);

        var squareSize = posWidth <= posHeight ? posWidth : posHeight;
        if (squareSize < 1)
        {
            MessageBox.Show(
                $"The generated map has a higher resolution {columns}, {rows}" +
                $" than possible space. {Math.Floor(currentWidth)}, {Math.Floor(currentHeight)} " +
                $"A part of the map is not shown");
            squareSize = 1;
        }

        return (int)squareSize;
    }

    private void DrawMap()
    {
        // Clear previous elements from the canvas if necessary
        MapCanvas.Children.Clear(); // Assuming you have a MapCanvas defined in your XAML
        var xPos = Border;
        var yPos = Border;

        for (var i = 0; i < tileGrid.Height; i++)
        {
            for (var j = 0; j < tileGrid.Width; j++)
            {
                var tile = tileGrid.GetTile(j, i);

                var rect = new Rectangle
                {
                    Width = TileSize,
                    Height = TileSize,
                    Fill = new SolidColorBrush(tile.Color)
                };

                MapCanvas.Children.Add(rect);
                Canvas.SetTop(rect, yPos);
                Canvas.SetLeft(rect, xPos);
                
                xPos += TileSize; // Move to the next column
            }

            yPos += TileSize; // Move to the next row
            xPos = Border; // Reset x position for the new row
        }
    }
}