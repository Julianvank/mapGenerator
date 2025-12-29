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


    private void GenerateButton_Click(object sender, RoutedEventArgs e)
    {
        if (int.TryParse(RowInput.Text, out int rows) && int.TryParse(ColInput.Text, out int columns))
        {
            TileSize = calculateSquareSize(MapCanvas, rows, columns);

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

        var posWidth = Math.Floor((currentWidth) / columns);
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
    
    private void MapCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        // TileSize = CalculateNewTileSize(MapCanvas.ActualWidth, MapCanvas.ActualHeight, tileGrid.Height, tileGrid.Width);
        // DrawMap(); // Redraw the map with the new tile size
    }

    private int CalculateNewTileSize(double canvasWidth, double canvasHeight, int rows, int columns)
    {
        var posWidth = Math.Floor(canvasWidth / columns);
        var posHeight = Math.Floor(canvasHeight / rows);
        var squareSize = Math.Min(posWidth, posHeight);
    
        return squareSize < 1 ? 1 : (int)squareSize; // Ensure size is at least 1
    }

    private void DrawMap()
    {
        // Clear existing children only if we are not caching the bitmap
        MapCanvas.Children.Clear();

        int tileCount = tileGrid.Width * tileGrid.Height;

        var bitmapSource = new RenderTargetBitmap(tileGrid.Width * TileSize, tileGrid.Height * TileSize, 96, 96,
            PixelFormats.Pbgra32);
        var drawingVisual = new DrawingVisual();

        using (var dc = drawingVisual.RenderOpen())
        {
            for (var i = 0; i < tileGrid.Height; i++)
            {
                for (var j = 0; j < tileGrid.Width; j++)
                {
                    var tile = tileGrid.GetTile(j, i);
                    // var brush = new SolidColorBrush(tile.Color);
                    var brush = GetBrush(tile.Color);

                    var rect = new Rect(j * TileSize, i * TileSize, TileSize, TileSize);
                    dc.DrawRectangle(brush, null, rect);
                }
            }
        }

        bitmapSource.Render(drawingVisual);

        // Create an Image and set its Source to the RenderTargetBitmap
        var mappedImage = new Image
        {
            Source = bitmapSource
        };

        MapCanvas.Children.Add(mappedImage);
    }

// Adjust the GenerateMap method to clear the Canvas only once if necessary.
    private void GenerateMap(int rows, int columns)
    {
        var tiles = new List<Tile>
        {
            new SeaTile(),
            new BeachTile(),
            new GrassTile(),
            new ForestTile()
        };

        tileGrid = new TileGrid(columns, rows, tiles);
        DrawMap();
    }
    
    private Dictionary<Color, SolidColorBrush> brushCache = new Dictionary<Color, SolidColorBrush>();

    private SolidColorBrush GetBrush(Color color)
    {
        if (!brushCache.TryGetValue(color, out var brush))
        {
            brush = new SolidColorBrush(color);
            brushCache[color] = brush; // Cache it
        }
        return brush;
    }
}