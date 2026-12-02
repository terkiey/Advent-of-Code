using Google.OrTools.ConstraintSolver;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AoC.Days;

internal class RainbowProgramRunner : IRainbowProgramRunner
{
    private Dictionary<int, Dictionary<char, int>> gapDict = new();

    public int RunProgram(string program, string pattern)
    {
        Dictionary<int, Dictionary<char, int>> gapDict = InitialiseGapDictionary(pattern);
        int startPos = 0;
        return (CalculateSteps(startPos, program, gapDict, pattern.Length));
    }

    public int RunOptimisedProgram(string program, string pattern, char startLetter)
    {
        char currentLetter = startLetter;
        int distance = 0;

        // Count letter counts in program.
        Dictionary<char, int> programLetterCounts = new();
        foreach (char letter in pattern) { programLetterCounts.Add(letter, 0); }
        for (int programIndex = 0; programIndex < program.Length; programIndex++)
        {
            programLetterCounts[program[programIndex]]++;
        }

        // Do all the moves to same letter you started on first.
        distance += (programLetterCounts[currentLetter] * pattern.Length);
        programLetterCounts[currentLetter] = 0;

        // Remove letters with 0 count from dictionary.
        foreach (char letter in pattern)
        {
            if (programLetterCounts[letter] == 0)
            {
                programLetterCounts.Remove(letter);
            }
        }

        // Process other letters in order.
        while (programLetterCounts.Count > 0)
        {
            // Determine optimal target letter.
            int maxStep = int.MinValue;
            int pos = distance % pattern.Length;
            foreach (char letter in programLetterCounts.Keys)
            {
                int stepSize = gapDict[pos][letter];
                if (stepSize > maxStep)
                {
                    maxStep = stepSize;
                    currentLetter = letter;
                }
            }

            // Calculate distance add (step size + pattern length * remaining count of letter).
            int fullCycles = programLetterCounts[currentLetter] - 1;
            distance += maxStep + (fullCycles * pattern.Length);
            programLetterCounts.Remove(currentLetter);
        }

        return distance;
    }

    private Dictionary<int, Dictionary<char, int>> InitialiseGapDictionary(string pathPattern)
    {
        for (int pos = 0; pos < pathPattern.Length; pos++)
        {
            Dictionary<char, int> targetSteps = new();
            foreach (char target in pathPattern)
            {
                if (targetSteps.ContainsKey(target)) { continue; }
                int stepsBetween = CalculateStepGap(pos, target, pathPattern);
                targetSteps.Add(target, stepsBetween);
            }
            gapDict.Add(pos, targetSteps);
        }
        return gapDict;
    }

    private int CalculateStepGap(int pos, char target, string pathPattern)
    {
        int pathLength = pathPattern.Length;
        for (int step = 1; step <= pathLength; step++)
        {
            int landingPos = (pos + step) % pathLength;
            if (target == pathPattern[landingPos])
            {
                return step;
            }
        }

        throw new Exception("Target not found in pathPattern.");
    }

    private int CalculateSteps(int pos, string program, Dictionary<int, Dictionary<char, int>> gapDict, int pathLength)
    {
        int steps = 0;
        foreach (char target in program)
        {
            int gapDistance = gapDict[pos][target];
            pos = (pos + gapDistance) % pathLength;
            steps += gapDistance;
        }
        return steps;
    }
}
