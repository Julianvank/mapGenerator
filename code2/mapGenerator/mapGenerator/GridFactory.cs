// using mapGenerator.Tiles;
//
// namespace mapGenerator
// {
//     public record Coordinate(int x, int y);
//
//     public enum TileTypes
//     {
//         GRASS,
//         WATER,
//         SAND,
//         FOREST
//     };
//
//     public class GridFactory(int width, int height)
//     {
//         // tiles
//         private int width = width, height = height;
//
//         private Dictionary<Coordinate, double> entropy = new();
//
//         
//         public void GenerateGrid(List<(TileTypes, int)> weightedChance)
//         {
//             
//         }
//         
//         private List<Coordinate> GetNeighbours(Coordinate coord)
//         {
//             List<Coordinate> neighbours = [];
//
//             var directions = new (int x, int y)[]
//             {
//                 (1, 0),  // Up
//                 (-1, 0), // Down
//                 (0, 1),  // Right
//                 (0, -1)  // Left
//             };
//
//             foreach (var (dx, dy) in directions)
//             {
//                 var possibleNeighbour = new Coordinate(x: coord.x + dx, y: coord.y + dy);
//                 if (CheckBounds(possibleNeighbour))
//                 {
//                     neighbours.Add(possibleNeighbour);
//                 }
//             }
//             
//             return neighbours;
//         }
//         
//         
//
//         private bool CheckBounds(Coordinate coord)
//         {
//             return coord.x >= 0 && coord.x < width && coord.y >= 0 && coord.y < height;
//         }
//
//         private HashSet<Tile> PossibleOptions()
//         {
//             var set = new HashSet<Tile>();
//         }
//     }
// }