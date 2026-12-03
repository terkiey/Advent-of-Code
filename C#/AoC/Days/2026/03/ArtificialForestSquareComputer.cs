using AoC.Days3;
using System.Data;
using System.Drawing;
using System.Runtime.Serialization.Formatters;

namespace AoC.Days;
internal class ArtificialForestSquareComputer : IArtificialForestSquareComputer
{
    public int CountAlignedSquares(string[] forest)
    {
        int forestHeight = forest.Length;
        int forestWidth = forest[0].Length;

        // For each row, iterate through and when you find a tree, check for a square with every prior tree in the row.
        int squareCount = 0;
        for (int row = 0; row < forestHeight - 1; row++)
        {
            string forestRow = forest[row];
            HashSet<int> treesInRow = [];
            
            for (int col = 0; col < forestWidth; col++)
            {
                if (forestRow[col] == '#')
                {
                    foreach (int cornerPairTree in treesInRow)
                    {
                        int sideLength = col - cornerPairTree;
                        if (sideLength + row >= forestHeight) { continue; }
                        if (forest[row+sideLength][col] == '#' && forest[row+sideLength][cornerPairTree] == '#') { squareCount++; }
                    }
                    treesInRow.Add(col);
                }
            }
        }
        return squareCount;
    }

    public int CountMisalignedSquares(string[] forest)
    {
        // Record positions of all trees.
        int forestHeight = forest.Length;
        int forestWidth = forest[0].Length;

        HashSet<(int X, int Y)> treeSet = [];
        for (int row = 0; row < forestHeight; row++)
        {
            string forestRow = forest[row];
            for (int col = 0; col < forestWidth; col++)
            {
                if (forestRow[col] == '#')
                {
                    treeSet.Add((col, row));
                }
            }
        }

        /* For each tree, pick another point that could the next clockwise point, and if all inferred points are trees, add to square counter. Pick the 'other point' with these criteria:
         * 1) (wouldn't cause an off-grid square)
         * 2) (not aligned)
         * 3) first point is highest point of square.
         */
        int squareCount = 0;
        foreach (var tree1 in treeSet)
        {
            // Cant be highest corner of misaligned square if you are touching left or bottom or right.
            if (tree1.X == 0 || tree1.X == forestWidth - 1 || tree1.Y == forestHeight - 1)  { continue; }

            // Find next point going clockwise, row must be lower than first point, and cant be further down away from first point than the first point is from left wall.
            // dropDistance <= tree1.X
            // tree2.Y - tree1.Y <= tree1.X
            // tree2.Y <= tree1.X + tree1.Y
            int minDistToBottom = forestHeight - tree1.X;
            for (int tree2Y = tree1.Y + 1; tree2Y <= tree1.X + tree1.Y; tree2Y++)
            {
                // The new point must be to the right of first point, and the gap to first point col cant exceed the remaining height space to bottom.
                int heightSpaceLeft = forestHeight - tree2Y;
                for (int tree2X = tree1.X + 1; tree2X - tree1.X < heightSpaceLeft; tree2X++)
                {
                    // If the second point is also a tree, check if it forms a proper square when inferred out.
                    if ( treeSet.Contains((tree2X, tree2Y)) )
                    {
                        // Figure out other two points and check each is in the treeset too.
                        int traverse = tree2X - tree1.X;
                        int drop = tree2Y - tree1.Y;

                        if (treeSet.Contains((tree2X - drop, tree2Y + traverse)) && treeSet.Contains((tree1.X - drop, tree1.Y + traverse)) )
                        {
                            squareCount++;
                        }
                    }
                }
            }
        }
        return squareCount;
    }

    // This method is extremely inefficient (and the height and width are wrong way around)
    private int OldCountMisalignedSquares(string[] forest)
    {
        /* Define the potential 'top' of a misaligned square to form pairs is any two points where x1 < x2 && y1 < y2, find all pairs of potential tops. 
         * Save info required to match pairs later:
         * 1) vector (x diff and y diff as a tuple)
         * 2) position (right point location)
         */
        int forestWidth = forest.Length;
        int forestHeight = forest[0].Length;

        // Start by finding every tree, and searching every prior row to make pairs.
        HashSet<int>[] treesPerRow = new HashSet<int>[forestHeight];
        List<(Point, Point)> pairPosAndVectors = [];
        for (int row = 0; row < forestHeight; row++)
        {
            string forestRow = forest[row];
            HashSet<int> treesInRow = [];
            for (int col = 0; col < forestWidth; col++)
            {
                if (forestRow[col] == '#') 
                {
                    Point pairPosition = new(col, row);
                    for (int priorRow = 0; priorRow < row; priorRow++)
                    {
                        int vectorY = row - priorRow;
                        foreach (int priorCol in treesPerRow[priorRow])
                        {
                            if (priorCol < col)
                            {
                                Point pairVector = new(col - priorCol, vectorY);
                                pairPosAndVectors.Add((pairPosition, pairVector));
                            }
                        }
                    }
                    treesInRow.Add(col);
                }
            }
            treesPerRow[row] = treesInRow;
        }

        /* To determine if another pair matches, it needs to fit these criteria:
         * 1) same vector (i.e. x difference and y difference, across the pair)
         * 2) positioned to form a square (i.e. if you rotate the vector by 90 degrees from the first pair, you should land on the second pair)
         */
        int squareCount = 0;
         for (int pairIndex1 = 0; pairIndex1 < pairPosAndVectors.Count - 1; pairIndex1++)
         {
            (Point position1, Point vector1) = pairPosAndVectors[pairIndex1];
            for (int pairIndex2 = pairIndex1 + 1; pairIndex2 < pairPosAndVectors.Count; pairIndex2++)
            {
                (Point position2, Point vector2) = pairPosAndVectors[pairIndex2];
                // If the pairs are grid-aligned, then they cant form a misaligned square.
                if (position1.X == position2.X || position1.Y == position2.Y) { continue; }

                // Check they form a square.
                if (vector1 == vector2)
                {
                    // Check they form a square by seeing if we rotate the vector of the 'top' by 90 degrees clockwise and apply it, we should hit the bottom pair.
                    Point rotatedVector = new Point(vector1.Y, vector1.X * -1);
                    if (position1.X - vector1.Y == position2.X && position1.Y + vector1.X == position2.Y)
                    {
                        squareCount++;
                    }
                }
            }
         }
        return squareCount;
    }

    // Mistaken method gives rectangle count (and the height and width are wrong way around)
    private int CountRectangles(string[] forest)
    {
        int forestWidth = forest.Length;
        int forestHeight = forest[0].Length;

        // Track tree coordinates as a dictionary entry giving every pair of trees on a given row.
        Dictionary<int, HashSet<(int, int)>> treePairsPerRow = new();
        for (int row = 0; row < forestWidth; row++)
        {
            string forestRow = forest[row];
            HashSet<int> treesInRow = [];
            HashSet<(int, int)> pairsInRow = [];
            for (int col = 0; col < forestHeight; col++)
            {
                if (forestRow[col] == '#')
                {
                    foreach (int tree in treesInRow)
                    {
                        pairsInRow.Add((col, tree));
                    }
                    treesInRow.Add(col);
                }
            }
            treePairsPerRow.Add(row, pairsInRow);
        }

        // For each row, check each pair of trees against each pair in every other (larger index) row, and if a match is found, add 1 to squares.
        int squareCount = 0;
        for (int row = 0; row < forestWidth - 1; row++)
        {
            foreach ((int, int) treePair in treePairsPerRow[row])
            {
                for (int otherRow = row + 1; otherRow < forestWidth; otherRow++)
                {
                    foreach ((int, int) otherTreePair in treePairsPerRow[otherRow])
                    {
                        if (treePair == otherTreePair) { squareCount++; }
                    }
                }
            }
        }
        return squareCount;
    }
}
