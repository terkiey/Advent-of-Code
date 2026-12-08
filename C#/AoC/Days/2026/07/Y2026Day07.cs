namespace AoC.Days;

internal class Y2026Day07 : Day
{
    protected override void RunLogic(string[] inputLines)
    {
        string partOneTarget = "SHOVEL";
        string partTwoTarget;
        if (RunParameter == 1)
        {
            partTwoTarget = "X";
        }
        else
        {
            partTwoTarget = "H";
        }

        IVolcanoFlowCalculator volcanoFlowCalculator = new VolcanoFlowCalculator();
        volcanoFlowCalculator.ParseInstructions(inputLines);

        (int, int) shovelCoords = volcanoFlowCalculator.SolveAll(partOneTarget);
        AnswerOne = shovelCoords.Item1.ToString() + ',' + shovelCoords.Item2.ToString();

        // I've set the target for part 2 to H which should result in an infinite loop / stack overflow.
        (int, int) quantumCoords = volcanoFlowCalculator.SolveAll(partTwoTarget);
        AnswerTwo = quantumCoords.Item1.ToString() + ',' + quantumCoords.Item2.ToString();


    }
}
