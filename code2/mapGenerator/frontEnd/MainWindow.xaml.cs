using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using mapGenerator;
using mapGenerator.Tiles;

namespace frontEnd;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private TileGrid _tileGrid; 
    private int _tileSize = 40; 
    private const int ChunkSize = 32; 
    private const int Dpi = 96;
    
    public MainWindow(TileGrid tileGrid)
    {
        this._tileGrid = tileGrid;
        InitializeComponent();

        GenerateMap(1, 1);
    }

    private void GenerateButton_Click(object sender, RoutedEventArgs e)
    {
        if (int.TryParse(RowInput.Text, out int rows) && int.TryParse(ColInput.Text, out int columns))
        {
            _tileSize = CalculateSquareSize(MapCanvas, rows, columns);

            GenerateMap(rows, columns);
        }
        else
        {
            MessageBox.Show("Please enter valid numbers for rows and columns."); // Error handling for input
        }
    }

    private int CalculateSquareSize(Canvas canvas, int rows, int columns)
    {
        var currentHeight = canvas.ActualHeight;
        var currentWidth = canvas.ActualWidth;

        var posWidth = Math.Floor((currentWidth) / columns);
        var posHeight = Math.Floor((currentHeight) / rows);

        var squareSize = posWidth <= posHeight ? posWidth : posHeight;
        
        if (!(squareSize < 1)) return (int)squareSize;
        MessageBox.Show(
            $"The generated map has a higher resolution {columns}, {rows}" +
            $" than possible space. {Math.Floor(currentWidth)}, {Math.Floor(currentHeight)} " +
            $"A part of the map is not shown");
        squareSize = 1;

        return (int)squareSize;
    }

    private void DrawMap()
    {
        // Clear existing children only if we are not caching the bitmap
        MapCanvas.Children.Clear();

        var chunkCountX = (int)Math.Ceiling((double)_tileGrid.Width / ChunkSize);
        var chunkCountY = (int)Math.Ceiling((double)_tileGrid.Height / ChunkSize);

        for (var chunkY = 0; chunkY < chunkCountY; chunkY++)
        {
            for (var chunkX = 0; chunkX < chunkCountX; chunkX++)
            {
                var chunkWidth = Math.Min(ChunkSize, _tileGrid.Width - chunkX * ChunkSize);
                var chunkHeight = Math.Min(ChunkSize, _tileGrid.Height - chunkY * ChunkSize);

                var bitmapSource = RenderChunk(chunkX, chunkY, chunkWidth, chunkHeight);
                var mappedImage = new Image
                {
                    Source = bitmapSource
                };

                MapCanvas.Children.Add(mappedImage);
                Canvas.SetLeft(mappedImage, chunkX * ChunkSize * _tileSize);
                Canvas.SetTop(mappedImage, chunkY * ChunkSize * _tileSize);
            }
        }
    }

    private RenderTargetBitmap RenderChunk(int chunkX, int chunkY, int chunkWidth, int chunkHeight)
    {
        var bitmapSource = new RenderTargetBitmap(chunkWidth * _tileSize, chunkHeight * _tileSize, Dpi, Dpi,
            PixelFormats.Pbgra32);
        var drawingVisual = new DrawingVisual();

        using (var dc = drawingVisual.RenderOpen())
        {
            for (var i = 0; i < chunkHeight; i++)
            {
                for (var j = 0; j < chunkWidth; j++)
                {
                    var tile = _tileGrid.GetTile(chunkX * ChunkSize + j, chunkY * ChunkSize + i);
                    var brush = GetBrush(tile.Color);

                    var rect = new Rect(j * _tileSize, i * _tileSize, _tileSize, _tileSize);
                    dc.DrawRectangle(brush, null, rect);
                }
            }
        }

        bitmapSource.Render(drawingVisual);

        return bitmapSource;
    }

    private void GenerateMap(int rows, int columns)
    {
        var tiles = new List<Tile>
        {
            new SeaTile(),
            new BeachTile(),
            new GrassTile(),
            new ForestTile()
        };

        _tileGrid = new TileGrid(columns, rows, tiles);
        DrawMap();
    }

    private readonly Dictionary<Color, SolidColorBrush> _brushCache = new Dictionary<Color, SolidColorBrush>();

    private SolidColorBrush GetBrush(Color color)
    {
        if (_brushCache.TryGetValue(color, out var brush)) return brush;
        brush = new SolidColorBrush(color);
        _brushCache[color] = brush; // Cache it

        return brush;
    }
}