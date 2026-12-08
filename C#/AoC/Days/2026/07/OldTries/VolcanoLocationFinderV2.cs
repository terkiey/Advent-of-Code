namespace AoC.Days;

internal class VolcanoLocationFinderV2  : IVolcanoLocationFinder
{
    private bool _instructionsParsed = false;
    private readonly Dictionary<string, (int, int)> locationTracker = [];
    private readonly Dictionary<string, List<VolcanoFinderShiftedFromInstruction>> shiftedFromListDict = [];
    private readonly Dictionary<string, List<VolcanoFinderShiftedFromInstruction>> shiftedToListDict = [];
    private readonly Dictionary<string, List<string[]>> targetBetweenListDict = [];
    private readonly List<HashSet<string>> equivalenceSetList = [];
    private Stack<string> recursionTracker = [];

    public string[] FindTarget(string[] instructionList, string target)
    {
        if (_instructionsParsed == false)
        {
            ParseInstructions(instructionList);
        }
        PreparatorySolver();
        RecordEquivalences();
        FillEquivalences();

        if (FreeWinChecks(target, out (int, int) targetCoord, out HashSet<string> blockerLocations))
        {
            return [targetCoord.Item1.ToString(), targetCoord.Item2.ToString()];
        }

        else
        {
            foreach(string blockerLocation in blockerLocations)
            {
                recursionTracker.Push(blockerLocation);
            }
        }

        while (recursionTracker.Count > 0)
        {
            string recursionTarget = recursionTracker.Pop();
            if (FreeWinChecks(recursionTarget, out (int, int) recursionCoord, out HashSet<string> recursionBlockerLocations))
            {
                locationTracker[recursionTarget] = recursionCoord;
            }

            else
            {
                foreach(string blockerLocation in recursionBlockerLocations)
                {
                    recursionTracker.Push(blockerLocation);
                }
            }
        }

        return FindTarget(instructionList, target);
    }

    private bool FreeWinChecks(string target, out (int, int) targetCoord, out HashSet<string> blockerLocations)
    {
        blockerLocations = [];
        if (FreeWinWithFrom(target, out targetCoord, out HashSet<string> blockerLocations1))
        {
            return true;
        }

        if (FreeWinWithBetween(target, out targetCoord, out HashSet<string> blockerLocations2))
        {
            return true;
        }

        blockerLocations = blockerLocations1.Union(blockerLocations2).ToHashSet();
        return false;
    }

    private bool FreeWinWithFrom(string target, out (int, int) targetCoord, out HashSet<string> blockerLocations)
    {
        targetCoord = (0, 0);
        blockerLocations = [];
        if (!shiftedToListDict.TryGetValue(target, out var shiftInstructionList))
        {
            return false;
        }
        foreach (VolcanoFinderShiftedFromInstruction instruction in shiftInstructionList)
        {
            if (!locationTracker.TryGetValue(instruction.location, out (int, int) locationCoord))
            {
                blockerLocations.Add(instruction.location);
                continue;
            }
            targetCoord = (locationCoord.Item1 + instruction.shiftVector.Item1, locationCoord.Item2 + instruction.shiftVector.Item2);
            return true;
        }
        return false;
    }

    private bool FreeWinWithBetween(string target, out (int, int) targetCoord, out HashSet<string> blockerLocations)
    {
        targetCoord = (0, 0);
        blockerLocations = [];
        if (!targetBetweenListDict.TryGetValue(target, out var betweenPairList))
        {
            return false;
        }
        foreach (string[] betweenPair in betweenPairList)
        {
            int misses = 0;
            if (!locationTracker.TryGetValue(betweenPair[0], out (int, int) betweenCoordOne))
            {
                blockerLocations.Add(betweenPair[0]);
                misses++;
            }
            if (!locationTracker.TryGetValue(betweenPair[1], out (int, int) betweenCoordTwo))
            {
                blockerLocations.Add(betweenPair[1]);
                misses++;
            }
            if (misses == 0)
            {
                targetCoord = ((betweenCoordOne.Item1 + betweenCoordTwo.Item1) / 2, (betweenCoordOne.Item2 + betweenCoordTwo.Item2) / 2);
                return true;
            }

        }
        return false;
    }

    private void ParseInstructions(string[] instructionList)
    {
        foreach (string instruction in instructionList)
        {
            string[] instructionSplit = instruction.Split(' ');
            if (instructionSplit[2] == "at")
            {
                ResolveInstructionAt(instructionSplit[0], instructionSplit[^1]);
            }

            else if (instructionSplit[^2] == "from")
            {
                RecordFromInstruction(instructionSplit[0], instructionSplit[2], instructionSplit[^1]);
            }

            else
            {
                RecordBetweenInstruction(instructionSplit[0], instructionSplit[^3], instructionSplit[^1]);
            }
        }
        _instructionsParsed = true;
    }

    private void ResolveInstructionAt(string target, string coordString)
    {
        string[] coordStringArray = coordString.Split(',');
        locationTracker.Add(target, (int.Parse(coordStringArray[0]), int.Parse(coordStringArray[1])));
    }

    private void RecordFromInstruction(string target, string vectorString, string fromLoc)
    {
        string[] vectorStringArray = vectorString.Split(',');
        (int, int) vector = (int.Parse(vectorStringArray[0]), int.Parse(vectorStringArray[1]));

        shiftedFromListDict.TryAdd(fromLoc, []);
        shiftedFromListDict[fromLoc].Add(new(target, vector));

        shiftedToListDict.TryAdd(target, []);
        shiftedToListDict[target].Add(new(fromLoc, vector));
    }

    private void RecordBetweenInstruction(string target, string betweenLoc1, string betweenLoc2)
    {
        targetBetweenListDict.TryAdd(target, []);
        targetBetweenListDict[target].Add([betweenLoc1, betweenLoc2]);
    }

    private void PreparatorySolver()
    {
        bool foundSomething = true;
        // For every location that has a shift from itself, complete that shift.
        while (foundSomething == true)
        {
            foundSomething = false;
            foreach (string shiftedFrom in shiftedFromListDict.Keys)
            {
                (int, int) fromTuple;
                if (!locationTracker.TryGetValue(shiftedFrom, out fromTuple))
                {
                    continue;
                }

                List<VolcanoFinderShiftedFromInstruction> shiftInstructions = shiftedFromListDict[shiftedFrom];
                foreach (VolcanoFinderShiftedFromInstruction shiftInstruction in shiftInstructions)
                {
                    string shiftedTo = shiftInstruction.location;
                    if (locationTracker.TryGetValue(shiftedTo, out _))
                    {
                        continue;
                    }
                    (int, int) shiftVector = shiftInstruction.shiftVector;
                    (int, int) shiftLandingTuple = (fromTuple.Item1 + shiftVector.Item1, fromTuple.Item2 + shiftVector.Item2);
                    locationTracker.Add(shiftedTo, shiftLandingTuple);
                    foundSomething = true;
                }
            }
        }
    }

    private void RecordEquivalences()
    {
        foreach(string target in targetBetweenListDict.Keys)
        {
            List<string[]> betweenPairs = targetBetweenListDict[target];
            if (betweenPairs.Count < 2)
            {
                continue;
            }

            for (int pairOneIndex = 0; pairOneIndex < betweenPairs.Count - 1; pairOneIndex++)
            {
                string[] pairOne = betweenPairs[pairOneIndex];
                for (int pairTwoIndex = pairOneIndex + 1; pairTwoIndex < betweenPairs.Count; pairTwoIndex++)
                {
                    string[] pairTwo = betweenPairs[pairTwoIndex];
                    RecordEquivalenceFromTwoBetweens(pairOne, pairTwo);
                }
            }
        }
    }

    private void RecordEquivalenceFromTwoBetweens(string[] firstBetweenLocations, string[] secondBetweenLocations)
    {
        string equivalent1;
        string equivalent2;
        if (firstBetweenLocations[0] == secondBetweenLocations[0])
        {
            equivalent1 = firstBetweenLocations[1];
            equivalent2 = secondBetweenLocations[1];
        }
        else if (firstBetweenLocations[1] == secondBetweenLocations[0])
        {
            equivalent1 = firstBetweenLocations[0];
            equivalent2 = secondBetweenLocations[1];
        }
        else if (firstBetweenLocations[0] == secondBetweenLocations[1])
        {
            equivalent1 = firstBetweenLocations[1];
            equivalent2 = secondBetweenLocations[0];
        }
        else if (firstBetweenLocations[1] == secondBetweenLocations[1])
        {
            equivalent1 = firstBetweenLocations[0];
            equivalent2 = secondBetweenLocations[0];
        }
        else
        {
            return;
        }

        foreach (HashSet<string> equivalenceList in equivalenceSetList)
        {
            if (equivalenceList.Contains(equivalent1) || equivalenceList.Contains(equivalent2))
            {
                equivalenceList.Add(equivalent1);
                equivalenceList.Add(equivalent2);
            }
        }
    }

    private void FillEquivalences()
    {
        foreach (HashSet<string> equivalenceSet in equivalenceSetList)
        {
            List<string> equivalenceList = equivalenceSet.ToList();
            for (int eqLocOneIndex = 0; eqLocOneIndex < equivalenceList.Count - 1; eqLocOneIndex++)
            {
                string eqLocOne = equivalenceList[eqLocOneIndex];
                for (int eqLocTwoIndex = eqLocOneIndex + 1; eqLocTwoIndex < equivalenceList.Count; eqLocTwoIndex++)
                {
                    string eqLocTwo = equivalenceList[eqLocTwoIndex];
                    if(locationTracker.TryGetValue(eqLocOne, out (int, int) coordOne) && !locationTracker.TryGetValue(eqLocTwo, out (int, int) coordTwo))
                    {
                        locationTracker.Add(eqLocTwo, coordOne);
                    }
                    else if (!locationTracker.TryGetValue(eqLocOne, out coordOne) && locationTracker.TryGetValue(eqLocTwo, out coordTwo))
                    {
                        locationTracker.Add(eqLocOne, coordTwo);
                    }
                }
            }
        }
    }

    public void CleanCache()
    {
        throw new Exception("Shouldn't use this!");
    }
}
