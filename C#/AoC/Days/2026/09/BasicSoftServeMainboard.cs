using System.Collections.Frozen;
using System.Text;

namespace AoC.Days;

internal class BasicSoftServeMainboard : ISoftServeMainboard
{
    private static readonly FrozenDictionary<char, int> _tracePrintMs = new Dictionary<char, int>()
    {
        ['.'] = 0,
        ['#'] = 0,
        ['|'] = 2,
        ['-'] = 3,
        ['F'] = 5,
        ['7'] = 7,
        ['L'] = 11,
        ['J'] = 13
    }.ToFrozenDictionary();

    [Flags]
    internal enum Direction
    {
        None = 0,
        U = 1 << 0,
        D = 1 << 1,
        L = 1 << 2,
        R = 1 << 3,
        All = U | D | L | R
    }

    private static readonly FrozenDictionary<Direction, char> traceConnections = new Dictionary<Direction, char>()
    {
        [Direction.U | Direction.D] = '|',
        [Direction.L | Direction.R] = '-',
        [Direction.D | Direction.R] = 'F',
        [Direction.D | Direction.L] = '7',
        [Direction.U | Direction.R] = 'L',
        [Direction.U | Direction.L] = 'J'
    }.ToFrozenDictionary();

    private static readonly FrozenDictionary<char, Direction[]> _traceToDirections =
        traceConnections.ToFrozenDictionary(
            kvp => kvp.Value,
            kvp => new[] { Direction.U, Direction.D, Direction.L, Direction.R }
                .Where(d => (kvp.Key.HasFlag(d)))
                .ToArray()
    );


    private SoftServeBoardTile[][] _mainBoardState = [];
    private int Height => _mainBoardState.Length;
    private int Width => _mainBoardState[0].Length;

    public BasicSoftServeMainboard(string[] starterBoard)
    {
        // Initialise arrays
        _mainBoardState = new SoftServeBoardTile[starterBoard.Length][];
        int width = starterBoard[0].Length;

        for (int rowIndex = 0; rowIndex < starterBoard.Length; rowIndex++)
        {
            _mainBoardState[rowIndex] = new SoftServeBoardTile[width];
        }

        // Fill in input board state.
        for (int rowNum = 0; rowNum < Height; rowNum++)
        {
            char[] rowTraces = starterBoard[rowNum].ToCharArray();
            var rowTiles = _mainBoardState[rowNum];
            for (int colNum = 0; colNum < width; colNum++)
            {
                char trace = rowTraces[colNum];
                rowTiles[colNum] = new(trace, traceConnections);
            }
        }
    }

    public long BasicDeductionPrintTime()
    {
        BasicDeduceBoardState();
        return BoardStatePrintTime();
    }

    public long FullDeductionPrintTime()
    {
        FullDeduceBoardState();
        //PrintCircuit(_mainBoardState);
        return BoardStatePrintTime();
    }

    // For viewing the circuit shape in console.
    public void PrintCircuit(SoftServeBoardTile[][] board)
    {
        for (int rowNum = 0; rowNum < Height; rowNum++)
        {
            StringBuilder rowSb = new();
            for (int colNum = 0; colNum < Width; colNum++)
            {
                rowSb.Append(board[rowNum][colNum].TraceType);
            }
            Console.WriteLine(rowSb.ToString());
        }
        Console.WriteLine("\n");
    }

    private void BasicDeduceBoardState()
    {
        // Add blocked directions to all edge tiles, and then process blocks/forces from every trace already present (including obstructions).
        // These will all deduce traces, and then recursively search for further deductions as needed, and that should complete the grid.
        AddEdgeBlocks(_mainBoardState);
        AddInitialTraceBlocksAndForces(_mainBoardState);
    }

    private void FullDeduceBoardState()
    {
        /* My method will be:
         * Count total trace tiles that should be on the full cycle ((width * height) - obstructions)
         * Go through the board, and for every '.' (damaged trace) I come across:
         *      Determine the possible traces (based on what is blocked and forced)
         *      Try each trace:
         *          Grab the List of all tiles in your current loop/cycle after simulating that placed trace.
         *          If in doing so, or in your further simulated deductions you're led to a closed loop, check if it has size of the full loop
         *          If so, we're done.
         *          If not, that trace was wrong, remove from possibility list.
         *      If you hit an impossible situation (somewhere with less than 2 non-blocked directions), then thats also a fail, remove the trace from possibility list.    
         *      If possibility list only contains one trace, place that trace down on the real board.
         *      
         *  (In the theoretical cases, we make a simulated board and recurse through it, with each addition, if pointing at two forced
         *  (In any real trace addition, we recurse on the real board.)
         *  
         *  If we get through every tile doing this, and its still not a full cycle, then go through the whole thing again, over and over, til its done.
         */
        int neededTraceTiles = (Width * Height) - CountObstructions(_mainBoardState);

        while (CountTraces(_mainBoardState) < neededTraceTiles)
        {
            for (int rowNum = 0; rowNum < Height; rowNum++)
            {
                var boardRow = _mainBoardState[rowNum];
                for (int colNum = 0; colNum < Width; colNum++)
                {
                    var tile = boardRow[colNum];
                    if (tile.TraceType == '.')
                    {
                        List<char> possibleTraces = tile.GetPossibleTraces();
                        foreach (char trace in possibleTraces)
                        {
                            // For each trace, try iterating on it, if its invalid, remove from the possible trace list.
                            var simulatedBoard = DeepCopyBoard(_mainBoardState);
                            simulatedBoard[rowNum][colNum].TraceType = trace;
                            // If something invalid occurs during iteration.
                            if (!TryAddTraceBlocksAndForces(rowNum, colNum, trace, simulatedBoard))
                            {
                                possibleTraces.Remove(trace);
                                break;
                            }

                            // If the cycle is invalid.
                            bool cycleValid = TryGetCycleTiles(rowNum, colNum, simulatedBoard, out HashSet<SoftServeBoardTile> cycleTiles, out bool closedLoop);
                            if (!cycleValid || closedLoop & cycleTiles.Count < neededTraceTiles)
                            {
                                possibleTraces.Remove(trace);
                                break;
                            }
                            // If the loop is valid and closed, check its size, if its not a full circuit, its invalid.
                            else if (closedLoop)
                            {
                                if (cycleTiles.Count < neededTraceTiles)
                                {
                                    possibleTraces.Remove(trace);
                                    break;
                                }
                                else
                                {
                                    _mainBoardState = DeepCopyBoard(simulatedBoard);
                                    return;
                                }
                            }
                            if (!TryAddTraceBlocksAndForces(rowNum, colNum, trace, simulatedBoard) || closedLoop)
                            {
                                possibleTraces.Remove(trace);
                                break;
                            }
                        }

                        // If we have ruled out all but one trace, iterate that on the main board and see if we have a full cycle.
                        if (possibleTraces.Count() == 1)
                        {
                            char onlyPossibleTrace = possibleTraces[0];
                            _mainBoardState[rowNum][colNum].TraceType = onlyPossibleTrace;
                            TryAddTraceBlocksAndForces(rowNum, colNum, onlyPossibleTrace, _mainBoardState);
                            TryGetCycleTiles(rowNum, colNum, _mainBoardState, out HashSet<SoftServeBoardTile> cycleTiles, out bool closedLoop);
                            //PrintCircuit(_mainBoardState);
                            if (closedLoop && cycleTiles.Count == neededTraceTiles)
                            {
                                return;
                            }
                        }
                    }
                }
            }
        }
    }

    private static SoftServeBoardTile[][] DeepCopyBoard(SoftServeBoardTile[][] board)
    {
        SoftServeBoardTile[][] newBoard = new SoftServeBoardTile[board.Length][];
        for (int rowNum = 0; rowNum < board.Length; rowNum++)
        {
            SoftServeBoardTile[] boardRow = board[rowNum];
            newBoard[rowNum] = new SoftServeBoardTile[boardRow.Length];
            for (int colNum = 0; colNum < boardRow.Length; colNum++)
            {
                newBoard[rowNum][colNum] = boardRow[colNum].DeepCopy();
            }
        }
        return newBoard;
    }

    private static int CountTraces(SoftServeBoardTile[][] board)
    {
        int traceCount = 0;
        for (int rowNum = 0; rowNum < board.Length; rowNum++)
        {
            var boardRow = board[rowNum];
            for (int colNum = 0; colNum < boardRow.Length; colNum++)
            {
                if (boardRow[colNum].TraceType != '#' && boardRow[colNum].TraceType != '.')
                {
                    traceCount++;
                }
            }
        }
        return traceCount;
    }

    private static bool TryGetCycleTiles(int row, int col, SoftServeBoardTile[][] board, out HashSet<SoftServeBoardTile> cycleTiles, out bool closedLoop)
    {
        cycleTiles = [board[row][col]];
        closedLoop = false;
        // If at any point you are following a loop/cycle and you make an invalid move (i.e. a trace makes you go an invalid path that doesnt connect to the next trace, return false, its invalid solution).
        // Follow the loop round one way, adding everything to the cycle until you hit a '.' or a repeat. If you hit a repeat, its a closed loop.
        int currentRow = row;
        int currentCol = col;
        (currentRow, currentCol, Direction cameFrom) = GetTraceFollow(currentRow, currentCol, board[currentRow][currentCol].TraceType, false);
        SoftServeBoardTile destinationTile = board[currentRow][currentCol];
        if (!IsFollowValid(destinationTile.TraceType, cameFrom))
        {
            return false;
        }

        while (true)
        {
            if (board[currentRow][currentCol].TraceType == '.')
            {
                break;
            }

            if (!cycleTiles.Add(board[currentRow][currentCol]))
            {
                closedLoop = true;
                break;
            }

            (currentRow, currentCol, cameFrom) = GetCycleFollow(currentRow, currentCol, board[currentRow][currentCol].TraceType, cameFrom);
        }

        // Follow the loop round the other way, adding everything to the cycle until you hit a '.' or a repeat.
        currentRow = row;
        currentCol = col;
        (currentRow, currentCol, cameFrom) = GetTraceFollow(currentRow, currentCol, board[currentRow][currentCol].TraceType, true);
        while (true)
        {
            if (board[currentRow][currentCol].TraceType == '.')
            {
                break;
            }

            if (!cycleTiles.Add(board[currentRow][currentCol]))
            {
                closedLoop = true;
                break;
            }

            (currentRow, currentCol, cameFrom) = GetCycleFollow(currentRow, currentCol, board[currentRow][currentCol].TraceType, cameFrom);
        }

        return true;
    }

    private static bool IsFollowValid(char trace, Direction cameFrom)
    {
        // Never valid to connect traces to an obstruction!
        if (trace == '#')
        {
            return false;
        }

        // Always valid to potentially connect traces to a damaged trace!
        if (trace == '.')
        {
            return true;
        }

        // Is the direction we came from is a valid connection on the trace?
        if (_traceToDirections[trace].Contains(cameFrom))
        {
            return true;
        }
        return false;
    }

    // Follow the trace, there are two distinct directions you could do this, so code both and allow the unique sets to be used by setting 'offset' parameter.
    private static (int, int, Direction) GetTraceFollow(int row, int col, char trace, bool offset)
    {
        if (offset)
        {
            return trace switch
            {
                '|' => (row + 1, col, Direction.U),
                '-' => (row, col + 1, Direction.L),
                'F' => (row + 1, col, Direction.U),
                '7' => (row + 1, col, Direction.U),
                'L' => (row, col + 1, Direction.L),
                'J' => (row, col - 1, Direction.R),
                _ => throw new Exception("No other char should get into this method!"),
            };
        }
        else
        {
            return trace switch
            {
                '|' => (row - 1, col, Direction.D),
                '-' => (row, col - 1, Direction.R),
                'F' => (row, col + 1, Direction.L),
                '7' => (row, col - 1, Direction.R),
                'L' => (row - 1, col, Direction.D),
                'J' => (row - 1, col, Direction.D),
                _ => throw new Exception("No other char should get into this method!")
            };
        }
    }

    private static (int, int, Direction) GetCycleFollow(int row, int col, char trace, Direction cameFrom)
    {
        Direction directionToGo = _traceToDirections[trace].Except([cameFrom]).First();
        (int outRow, int outCol) = GetCoordTupleInDirection(row, col, directionToGo);
        return (outRow, outCol, OppositeDirection(directionToGo));
    }

    private static int CountObstructions(SoftServeBoardTile[][] board)
    {
        int obstructionCount = 0;
        foreach (SoftServeBoardTile[] row in board)
        {
            foreach (SoftServeBoardTile tile in row)
            {
                if (tile.TraceType == '#')
                {
                    obstructionCount++;
                }
            }
        }
        return obstructionCount;
    }

    private void AddEdgeBlocks(SoftServeBoardTile[][] board)
    {
        int maxRow = Height - 1;
        int maxCol = Width - 1;
        SoftServeBoardTile[] topRow = board[0];
        SoftServeBoardTile[] bottomRow = board[^1];
        for (int col = 0; col < Width; col++)
        {
            var topTile = topRow[col];
            var bottomTile = bottomRow[col];
            if (topTile.AddBlockedDirection(Direction.U))
            {
                TryAddTraceBlocksAndForces(0, col, topTile.TraceType, board);
            }

            if (bottomTile.AddBlockedDirection(Direction.D))
            {
                TryAddTraceBlocksAndForces(maxRow, col, bottomTile.TraceType, board);
            }
        }

        for (int row = 0; row < Height; row++)
        {
            var leftTile = board[row][0];
            var rightTile = board[row][^1];
            if (leftTile.AddBlockedDirection(Direction.L))
            {
                TryAddTraceBlocksAndForces(row, 0, leftTile.TraceType, board);
            }
            if (rightTile.AddBlockedDirection(Direction.R))
            {
                TryAddTraceBlocksAndForces(row, maxCol, rightTile.TraceType, board);
            }
        }
    }

    private void AddInitialTraceBlocksAndForces(SoftServeBoardTile[][] board)
    {
        for (int row = 0; row < Height; row++)
        {
            var rowTiles = board[row];
            for (int col = 0; col < Width; col++)
            {
                TryAddTraceBlocksAndForces(row, col, rowTiles[col].TraceType, board);
            }
        }
    }
    
    private bool TryAddTraceBlocksAndForces(int row, int col, char traceType, SoftServeBoardTile[][] board)
    {
        // Nothing to do if a damaged trace.
        if (traceType == '.')
        {
            return false;
        }

        // Figure out directions that take us out of the grid.
        HashSet<Direction> disallowedDirections = [];
        if (row == 0)
        {
            disallowedDirections.Add(Direction.U);
        }
        else if (row == Height - 1)
        {
            disallowedDirections.Add(Direction.D);
        }
        if (col == 0)
        {
            disallowedDirections.Add(Direction.L);
        }
        else if (col == Width - 1)
        {
            disallowedDirections.Add(Direction.R);
        }

        IEnumerable<Direction> forceDirections;
        IEnumerable<Direction> blockDirections;

        // If an obstruction, block in all 4 directions.
        if (traceType == '#')
        {
            blockDirections = new List<Direction>([Direction.U, Direction.D, Direction.R, Direction.L]).Except(disallowedDirections);
            forceDirections = [];
        }

        // If a trace, force and block depending on the trace.
        else
        {
            forceDirections = _traceToDirections[traceType].Except(disallowedDirections);
            blockDirections = new List<Direction>([Direction.U, Direction.D, Direction.R, Direction.L]).Except(forceDirections).Except(disallowedDirections);
        }

        // Process force tiles.
        foreach (var direction in forceDirections)
        {
            var forcedCoord = GetCoordTupleInDirection(row, col, direction);
            var forcedTile = board[forcedCoord.Item1][forcedCoord.Item2];
            var cameFrom = OppositeDirection(direction);
            if (forcedTile.AddForcedDirection(cameFrom))
            {
                if (!IsFollowValid(forcedTile.TraceType, cameFrom))
                {
                    return false;
                }
                TryAddTraceBlocksAndForces(forcedCoord, forcedTile.TraceType, board);
            }
        }
        
        // Process block tiles.
        if (blockDirections is not null)
        {
            foreach (var direction in blockDirections)
            {
                var blockedCoord = GetCoordTupleInDirection(row, col, direction);
                var blockedTile = board[blockedCoord.Item1][blockedCoord.Item2];
                var cameFrom = OppositeDirection(direction);
                if (blockedTile.AddBlockedDirection(cameFrom))
                {
                    TryAddTraceBlocksAndForces(blockedCoord, blockedTile.TraceType, board);
                }
            }
        }
        return true;
    }

    private bool TryAddTraceBlocksAndForces((int, int) coord, char traceType, SoftServeBoardTile[][] board)
    {
        return TryAddTraceBlocksAndForces(coord.Item1, coord.Item2, traceType, board);
    }

    private static (int, int) GetCoordTupleInDirection(int row, int col, Direction direction)
    {
        return direction switch
        {
            Direction.U => (row - 1, col),
            Direction.D => (row + 1, col),
            Direction.L => (row, col - 1),
            Direction.R => (row, col + 1),
            _ => throw new Exception("You should have hit a switch-case!."),
        };
    }

    private static Direction OppositeDirection(Direction direction)
    {
        return direction switch
        {
            Direction.U => Direction.D,
            Direction.D => Direction.U,
            Direction.L => Direction.R,
            Direction.R => Direction.L,
            _ => throw new Exception("You should have hit a switch-case!."),
        };
    }

    private long BoardStatePrintTime()
    {
        long printMs = 0;
        for(int rowIndex = 0; rowIndex < Height; rowIndex++)
        {
            var row = _mainBoardState[rowIndex];
            for (int colIndex = 0; colIndex < Width; colIndex++)
            {
                long colFactor = colIndex * 1000;
                long positionFactor = 1 + rowIndex + colFactor;
                printMs += _tracePrintMs[row[colIndex].TraceType] * positionFactor;
            }
        }
        return printMs;
    }
}
