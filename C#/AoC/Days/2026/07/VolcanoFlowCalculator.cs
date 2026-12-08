namespace AoC.Days;

/* Overall, what I'm missing is something that links it together like linear algebra.
 * I need to find a neat way to put this into computer structures (i dont want to just formulate linear equations and solve them with matrices [as all LA can be done this way]
 * What is it that links the different clues together on the leftovers from this code?
 */
internal class VolcanoFlowCalculator : IVolcanoFlowCalculator
{
    /* Strategy:
     * Just take all freebies / equivalences until you solve everything. Then report the target coord.
     */
    private List<VolcanoInstruction> parsedInstructionsList = [];
    private Dictionary<string, (int, int)> locationTracker = [];
    private List<HashSet<string>> equivalenceSets = [];

    public (int, int) SolveAll(string target)
    {
        List<VolcanoInstruction> parsedInstructionsListCopy = parsedInstructionsList.ToList();
        // Then just take turns trying for freebies on every between statement, every from statement, and every reversed from statement until you have figured target out.
        // Whenever you succeed, check if new thing is in equivalence sets, and if it is, fill the others in.
        int index = 0;
        bool madeProgress = false;
        while (!locationTracker.TryGetValue(target, out _))
        {
            if (index >= parsedInstructionsList.Count) 
            { 
                index %= parsedInstructionsList.Count; 
                if (!madeProgress)
                {
                    throw new Exception("Cant solve for the target.");
                }
                madeProgress = false;
            }

            VolcanoInstruction currentInstructionToAttempt = parsedInstructionsList[index];
            if (currentInstructionToAttempt.type == VolcanoLocationInstructionType.between)
            {
                if(AttemptBetweenInstruction(currentInstructionToAttempt, out var newFoundName))
                {
                    ResolveEquivalences(newFoundName);
                    madeProgress = true;
                    continue;
                }
            }

            if (currentInstructionToAttempt.type == VolcanoLocationInstructionType.from)
            {
                if(AttemptFromInstruction(currentInstructionToAttempt))
                {
                    ResolveEquivalences(currentInstructionToAttempt.targetName);
                    madeProgress = true;
                    continue;
                }
                else
                {
                    VolcanoInstruction reversedFromInstruction = ReverseFromInstruction(currentInstructionToAttempt);
                    if(AttemptFromInstruction(reversedFromInstruction))
                    {
                        ResolveEquivalences(reversedFromInstruction.targetName);
                        madeProgress = true;
                        continue;
                    }
                }
            }
            index++;
        }

        return locationTracker[target];
    }


    public void ParseInstructions(string[] instructionList)
    {
        Dictionary<string, List<VolcanoInstruction>> betweenInstructionsDict = [];
        // Parse instructions into instruction dictionary, run 'at' instructions immediately.
        foreach (string instruction in instructionList)
        {
            string[] instructionSplit = instruction.Split(' ');
            string locationName = instructionSplit[0];
            bool betweenIns = false;

            string[] referenceLocations = [];
            (int, int) coordParam = default;
            var type = VolcanoLocationInstructionType.None;
            // "is at x,y"
            if (instructionSplit[2] == "at")
            {
                string[] atSplit = instructionSplit[^1].Split(',');
                (int, int) locationCoord = (int.Parse(atSplit[0]), int.Parse(atSplit[1]));
                locationTracker.Add(locationName, locationCoord);
                continue;
            } 
            
            // is x,y from A
            else if (instructionSplit[^2] == "from")
            {
                type = VolcanoLocationInstructionType.from;
                string[] fromSplit = instructionSplit[2].Split(',');
                coordParam = (int.Parse(fromSplit[0]), int.Parse(fromSplit[1]));
                referenceLocations = [instructionSplit[^1]];
            }

            // is between A and B
            else
            {
                type = VolcanoLocationInstructionType.between;
                referenceLocations = [instructionSplit[^3], instructionSplit[^1]];
                betweenIns = true;
            }
            VolcanoInstruction parsedInstruction = new(type, locationName, coordParam, referenceLocations);
            parsedInstructionsList.Add(parsedInstruction);
            
            if (betweenIns)
            {
                betweenInstructionsDict.TryAdd(locationName, []);
                betweenInstructionsDict[locationName].Add(parsedInstruction);
            }
        }

        // Gather all equivalences from 'between' statements.
        foreach (string targetName in betweenInstructionsDict.Keys)
        {
            List<VolcanoInstruction> betweenInstructionsList = betweenInstructionsDict[targetName];
            if (betweenInstructionsList.Count < 2) { continue; }
            for (int betweenPairOneIndex = 0; betweenPairOneIndex < betweenInstructionsList.Count - 1; betweenPairOneIndex++)
            {
                string[] betweenPairOne = betweenInstructionsList[betweenPairOneIndex].ReferenceLocations ?? [];
                if (betweenPairOne is null) { throw new Exception("wtf!"); }
                for (int betweenPairTwoIndex = betweenPairOneIndex + 1; betweenPairTwoIndex < betweenInstructionsList.Count; betweenPairTwoIndex++)
                {
                    string[] betweenPairTwo = betweenInstructionsList[betweenPairTwoIndex].ReferenceLocations ?? [];
                    if (betweenPairTwo is null) { throw new Exception("wtf!"); }
                    RecordEquivalenceFromTwoBetweens(betweenPairOne, betweenPairTwo);
                }
            }
        }

        // Propagate equivalences from the "at" statement runs.
        foreach (string initialName in locationTracker.Keys.ToList())
        {
            ResolveEquivalences(initialName);
        }
    }

    private bool AttemptFromInstruction(VolcanoInstruction fromInstruction)
    {
        string targetName = fromInstruction.targetName;
        if (locationTracker.TryGetValue(targetName, out _)) { return false; }
            string fromName = fromInstruction.ReferenceLocations?[0] ?? string.Empty;
        if (string.IsNullOrEmpty(fromName)) { throw new Exception("This shouldn't occur!"); }
        var shiftVector = fromInstruction.coordParam;
        if (locationTracker.TryGetValue(fromName, out var fromCoord))
        {
            (int, int) targetCoord = (fromCoord.Item1 + shiftVector.Item1, fromCoord.Item2 + shiftVector.Item2);
            locationTracker.Add(targetName, targetCoord);
            return true;
        }
        return false;
    }

    private bool AttemptBetweenInstruction(VolcanoInstruction betweenInstruction, out string newFoundName)
    {
        string targetName = betweenInstruction.targetName;
        string betweenName1 = betweenInstruction.ReferenceLocations?[0] ?? string.Empty;
        string betweenName2 = betweenInstruction.ReferenceLocations?[1] ?? string.Empty;
        if (string.IsNullOrEmpty(betweenName1) || string.IsNullOrEmpty(betweenName2)) { throw new Exception("This shouldn't occur!"); }

        bool knowTarget = locationTracker.TryGetValue(targetName, out var targetCoord);
        bool knowBetween1 = locationTracker.TryGetValue(betweenName1, out var betweenCoord1);
        bool knowBetween2 = locationTracker.TryGetValue(betweenName2, out var betweenCoord2);

        newFoundName = "";
        // Normal between path "X is between A and B" where you know A and B, and not X.
        if (!knowTarget && knowBetween1 && knowBetween2)
        {
            newFoundName = targetName;
            targetCoord = ((betweenCoord1.Item1 + betweenCoord2.Item1) / 2, (betweenCoord1.Item2 + betweenCoord2.Item2) / 2);
            locationTracker.Add(targetName, targetCoord);
            return true;
        }
        // If you know X and B.
        else if (knowTarget && !knowBetween1 && knowBetween2)
        {
            newFoundName = betweenName1;
            betweenCoord1 = ((2 * targetCoord.Item1) - betweenCoord2.Item1, (2 * targetCoord.Item2) - betweenCoord2.Item2);
            locationTracker.Add(betweenName1, betweenCoord1);
            return true;
        }
        // If you know X and A.
        else if (knowTarget && knowBetween1 && !knowBetween2)
        {
            newFoundName = betweenName2;
            betweenCoord2 = ((2 * targetCoord.Item1) - betweenCoord1.Item1, (2 * targetCoord.Item2) - betweenCoord1.Item2);
            locationTracker.Add(betweenName2, betweenCoord2);
            return true;
        }
        return false;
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

        if (equivalent1 == equivalent2) return;
        HashSet<string> mergedSet = [equivalent1, equivalent2];

        equivalenceSets.RemoveAll(existingSet =>
        {
            if (!existingSet.Contains(equivalent1) && !existingSet.Contains(equivalent2))
            {
                return false;
            }

            mergedSet.UnionWith(existingSet);
            return true;
        });

        equivalenceSets.Add(mergedSet);
    }

    private void ResolveEquivalences(string foundName)
    {
        List<HashSet<string>> setsToRemove = [];
        foreach (HashSet<string> equivalenceSet in equivalenceSets)
        {
            if (equivalenceSet.Contains(foundName))
            {
                foreach (string equivalentName in equivalenceSet)
                {
                    locationTracker.TryAdd(equivalentName, locationTracker[foundName]);
                }
                setsToRemove.Add(equivalenceSet);
            }
        }

        foreach (HashSet<string> setToRemove in setsToRemove)
        {
            equivalenceSets.Remove(setToRemove);
        }
    }

    private VolcanoInstruction ReverseFromInstruction(VolcanoInstruction fromInstruction)
    {
        string[] referenceLocations = fromInstruction.ReferenceLocations ?? [];
        if (referenceLocations.Count() == 0) { throw new Exception("wtf"); }
        (int, int) newCoordParam = (fromInstruction.coordParam.Item1 * -1, fromInstruction.coordParam.Item2 * -1);
        return new(VolcanoLocationInstructionType.from, referenceLocations[0], newCoordParam, [fromInstruction.targetName]);
    }
}
