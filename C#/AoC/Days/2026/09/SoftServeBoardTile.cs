using System.Collections.Frozen;

namespace AoC.Days;

internal class SoftServeBoardTile(char traceType, FrozenDictionary<BasicSoftServeMainboard.Direction, char> directionLookup)
{
    private BasicSoftServeMainboard.Direction BlockedDirections = 0;
    private BasicSoftServeMainboard.Direction ForcedDirections = 0;
    public char TraceType = traceType;

    // Method for making a deep copy of this tile (for simulation).
    public SoftServeBoardTile DeepCopy()
    {
        SoftServeBoardTile newBoard =  new(TraceType, directionLookup);
        newBoard.BlockedDirections = BlockedDirections;
        newBoard.ForcedDirections = ForcedDirections;
        return newBoard;
    }

    // Methods for adding blocked or forced directions (and automatically deducing trace type if applicable afterwards)
    public bool AddBlockedDirection(BasicSoftServeMainboard.Direction direction)
    {
        // No need to process already deduced tiles.
        if (TraceType != '.')
        {
            return false;
        }

        BlockedDirections |= direction;
        var UnblockedDirections = BlockedDirections ^ BasicSoftServeMainboard.Direction.All;
        if (directionLookup.TryGetValue(UnblockedDirections, out char value))
        {
            TraceType = value;
            return true;
        }
        return false;
    }

    public bool AddForcedDirection(BasicSoftServeMainboard.Direction direction)
    {
        // No need to process already deduced tiles.
        if (TraceType != '.')
        {
            return false;
        }

        ForcedDirections |= direction;
        if (directionLookup.TryGetValue(ForcedDirections, out char value))
        {
            TraceType = value;
            return true;
        }
        return false;
    }

    public List<char> GetPossibleTraces()
    {
        if (TraceType != '.')
        {
            throw new Exception("You shouldn't be asking me what my trace is");
        }

        BasicSoftServeMainboard.Direction takenDirectionBits = BlockedDirections | ForcedDirections;
        BasicSoftServeMainboard.Direction freeDirectionBits = BasicSoftServeMainboard.Direction.All ^ takenDirectionBits;

        List<BasicSoftServeMainboard.Direction> freeDirections = [];
        foreach (BasicSoftServeMainboard.Direction dir in new[] 
        { 
            BasicSoftServeMainboard.Direction.U, BasicSoftServeMainboard.Direction.D, 
            BasicSoftServeMainboard.Direction.L, BasicSoftServeMainboard.Direction.R 
        })
            {
                if ((freeDirectionBits & dir) != 0)
                {
                    freeDirections.Add(dir);
                }
            }

        List<BasicSoftServeMainboard.Direction> possibleCombos = [];
        // There is either 0 forced directions, or 1, if there is two it would already be assigned as this tile's trace!
        if (ForcedDirections == 0)
        {
            // Get every combination of two free directions, and add the associated char to the list.
            for (int firstDirIndex = 0; firstDirIndex < freeDirections.Count - 1; firstDirIndex++)
            {
                var firstDir = freeDirections[firstDirIndex];
                for (int secondDirIndex = firstDirIndex + 1; secondDirIndex < freeDirections.Count; secondDirIndex++)
                {
                    var secondDir = freeDirections[secondDirIndex];
                    possibleCombos.Add(firstDir | secondDir);
                }
            }
        }
        else 
        {
            // Get every combination of a free direction with the forced direction, and add the associated char to the list.
            for (int freeDirIndex = 0; freeDirIndex < freeDirections.Count; freeDirIndex++)
            {
                possibleCombos.Add(freeDirections[freeDirIndex] | ForcedDirections);
            }
        }
        return [..possibleCombos.Select(dir => directionLookup[dir])];
    }
}
