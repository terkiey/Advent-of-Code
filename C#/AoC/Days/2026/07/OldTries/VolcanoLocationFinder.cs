namespace AoC.Days;

internal class VolcanoLocationFinder : IVolcanoLocationFinder
{
    private Dictionary<string, List<(string, string)>> _betweenKeeper = [];
    private Dictionary<string, int> _instructionsExecutedOnLocation = [];
    private Dictionary<string, List<VolcanoFinderInstruction>> _parsedInstructions = [];
    private Dictionary<string, string[]> _locationCoords = [];

    public string[] FindTarget(string[] instructions, string target)
    {
        // Clean external target input and parse instructions if not done already.
        if (_parsedInstructions.Count == 0)
        {
            ParseInstructions(instructions);
        }
        target = target.ToUpper();

        // Try to find shovel's coordinate, if failed, recurse and try to find the missing coordinates.
        return CalculateLocation(target);
    }

    public void CleanCache()
    {
        _instructionsExecutedOnLocation = [];
    }

    private string[] CalculateLocation(string target)
    {
        // If it has already been calculated (useful for part 2 potentially).
        if (_locationCoords.TryGetValue(target, out string[]? coords))
        {
            return coords;
        }

        // If it matches another solved 'between' instruction, use the other location's value.
        if (CheckMatchingBetweens(target))
        {
            return _locationCoords[target];
        }

        // Otherwise, calculate location.
        if (_parsedInstructions.TryGetValue(target, out var instructionList))
        {
            int instructionIndex = GetInstructionIndex(target, false);
            VolcanoFinderInstruction instruction = instructionList[instructionIndex];
            coords = ExecuteInstruction(instruction);
            _locationCoords.Add(target, coords);
            return coords;
        }
        else
        {
            coords = ReverseInstruction(target);
            _locationCoords.Add(target, coords);
            return coords;
        }
    }

    private string[] ReverseInstruction(string target)
    {
        // We know that there is no instruction giving us our target, so we need to search other instructions 'from' and 'between' for a reversible one.
        foreach (string location in _parsedInstructions.Keys)
        {
            List<VolcanoFinderInstruction> instructionList = _parsedInstructions[location];
            int instructionIndex = GetInstructionIndex(location, true);
            VolcanoFinderInstruction instruction = instructionList[instructionIndex];
            // 'at' instructions never reversible.
            if (instruction.type == VolcanoLocationInstructionType.at)
            {
                continue;
            }
            
            string[]? coordsLoc = [];
            // 'between' instruction that mentions our target
            if (instruction.type == VolcanoLocationInstructionType.between && (instruction.info[0] == target || instruction.info[1] == target) )
            {
                AddInstructionIndex(location);
                coordsLoc = CalculateLocation(location);
                
                string[]? coords0 = [];
                // Deduce which locations to use in reversed 'between' instruction.
                if (instruction.info[0] == target)
                {
                    string loc0 = instruction.info[1];
                    coords0 = CalculateLocation(loc0);
                }
                if (instruction.info[1] == target)
                {
                    
                    string loc0 = instruction.info[2];
                    coords0 = CalculateLocation(loc0);
                }

                // Get reverse engineered location.
                int x = (2 * int.Parse(coordsLoc[0])) - int.Parse(coords0[0]);
                int y = (2 * int.Parse(coordsLoc[1])) - int.Parse(coords0[1]);
                return [x.ToString(), y.ToString()];
            }
            // otherwise 'from' instruction
            if (instruction.type == VolcanoLocationInstructionType.from && instruction.info[2] == target)
            {
                AddInstructionIndex(location);
                coordsLoc = CalculateLocation(location);
                int x = int.Parse(coordsLoc[0]) - int.Parse(instruction.info[0]);
                int y = int.Parse(coordsLoc[1]) - int.Parse(instruction.info[1]);
                return [x.ToString(), y.ToString()];
            }
        }
        return ["-999999"];
    }

    private string[] ExecuteInstruction(VolcanoFinderInstruction instruction)
    {
        if (instruction.type == VolcanoLocationInstructionType.at)
        {
            return instruction.info;
        }
        else if (instruction.type == VolcanoLocationInstructionType.between)
        {
            return ExecuteBetweenInstruction(instruction.info);
        }
        else 
        {
            return ExecuteFromInstruction(instruction.info);
        }
    }

    private string[] ExecuteBetweenInstruction(string[] locations)
    {
        string[] coords0 = CalculateLocation(locations[0]);
        string[] coords1 = CalculateLocation(locations[1]);
        int x = (int.Parse(coords0[0]) + int.Parse(coords1[0])) / 2;
        int y = (int.Parse(coords0[1]) + int.Parse(coords1[1])) / 2;
        return [x.ToString(), y.ToString()];
    }

    private string[] ExecuteFromInstruction(string[] info)
    {
        string[] coords = CalculateLocation(info[2]);
        int x = int.Parse(info[0]) + int.Parse(coords[0]);
        int y = int.Parse(info[1]) + int.Parse(coords[1]);
        return [x.ToString(), y.ToString()];
    }

    private void ParseInstructions(string[] instructions)
    {
        // First parse the lines into a data structure.
        foreach (string instruction in instructions)
        {
            string[] instructionSplit = instruction.Split(' ');
            string locationName = instructionSplit[0];
            _parsedInstructions.TryAdd(locationName, []);

            string[] info = [];
            var type = VolcanoLocationInstructionType.None;
            // "is at x,y"
            if (instructionSplit[2] == "at")
            {
                type = VolcanoLocationInstructionType.at;
                info = instructionSplit[3].Split(',');
            } // is between A and B
            else if (instructionSplit[2] == "between")
            {
                type = VolcanoLocationInstructionType.between;
                info = [instructionSplit[3], instructionSplit[5]];
                _betweenKeeper.TryAdd(locationName, []);
                _betweenKeeper[locationName].Add((info[0], info[1]));
            }
            else // is x,y from A
            {
                type = VolcanoLocationInstructionType.from;
                info = [.. instructionSplit[2].Split(','), instructionSplit[4]];
            }
            VolcanoFinderInstruction parsedInstruction = new(type, info);
            // TryAdd rather than Add because the instruction set contains multiple instructions per location.
            _parsedInstructions[locationName].Add(parsedInstruction);
        }
    }

    private bool CheckMatchingBetweens(string locationName)
    {
        bool matchFound = false;
        if (!_betweenKeeper.ContainsKey(locationName))
        {
            return matchFound;
        }
        if (_betweenKeeper[locationName].Count > 1)
        {
            List<(string, string)> betweenPairs = _betweenKeeper[locationName];
            for (int betweenIndex = 0; betweenIndex < betweenPairs.Count - 1; betweenIndex++)
            {
                string checkLoc1 = betweenPairs[betweenIndex].Item1;
                string checkLoc2 = betweenPairs[betweenIndex].Item2;
                // Check the other pairs and see if location shows up again.
                for (int betweenIndex2 = betweenIndex + 1; betweenIndex2 < betweenPairs.Count; betweenIndex2++)
                {
                    string otherLoc1 = betweenPairs[betweenIndex2].Item1;
                    string otherLoc2 = betweenPairs[betweenIndex2].Item2;
                    if (checkLoc1 == otherLoc1)
                    {
                        if (_locationCoords.ContainsKey(checkLoc2))
                        {
                            _locationCoords.TryAdd(otherLoc2, _locationCoords[checkLoc2]);
                        }
                        else if (_locationCoords.ContainsKey(otherLoc2))
                        {
                            _locationCoords.TryAdd(checkLoc2, _locationCoords[otherLoc2]);
                        }
                        matchFound = true;
                    }

                    if (checkLoc1 == otherLoc2)
                    {
                        if (_locationCoords.ContainsKey(checkLoc2))
                        {
                            _locationCoords.TryAdd(otherLoc1, _locationCoords[checkLoc2]);
                        }
                        else if (_locationCoords.ContainsKey(otherLoc1))
                        {
                            _locationCoords.TryAdd(checkLoc2, _locationCoords[otherLoc1]);
                        }
                        matchFound = true;
                    }

                    if (checkLoc2 == otherLoc1)
                    {
                        if (_locationCoords.ContainsKey(checkLoc1))
                        {
                            _locationCoords.TryAdd(otherLoc2, _locationCoords[checkLoc1]);
                        }
                        else if (_locationCoords.ContainsKey(otherLoc2))
                        {
                            _locationCoords.TryAdd(checkLoc1, _locationCoords[otherLoc2]);
                        }
                        matchFound = true;
                    }

                    if (checkLoc2 == otherLoc2)
                    {
                        if (_locationCoords.ContainsKey(checkLoc1))
                        {
                            _locationCoords.TryAdd(otherLoc1, _locationCoords[checkLoc1]);
                        }
                        else if (_locationCoords.ContainsKey(otherLoc1))
                        {
                            _locationCoords.TryAdd(checkLoc1, _locationCoords[otherLoc1]);
                        }
                        matchFound = true;
                    }
                }
            }
        }
        return matchFound;
    }

    private int GetInstructionIndex(string target, bool reverseSearch)
    {
        if (_instructionsExecutedOnLocation.ContainsKey(target))
        {
            if (!reverseSearch)
            {
                return _instructionsExecutedOnLocation[target]++;
            }
            return _instructionsExecutedOnLocation[target];
        }

        if (!reverseSearch)
        {
            _instructionsExecutedOnLocation.Add(target, 1);
            return 0;
        }
        else { return 0; }
    }

    private void AddInstructionIndex(string target)
    {
        if (_instructionsExecutedOnLocation.ContainsKey(target))
        {
            _instructionsExecutedOnLocation[target]++;
            return;
        }
        _instructionsExecutedOnLocation.Add(target, 1);

    }
}
