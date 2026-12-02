namespace AoC.Days;

internal class Y2026Day02 : Day
{
    protected override void RunLogic(string[] inputLines)
    {
        string programOne;
        string programTwo;
        // The test input differs for part one and two, but the regular input doesnt.
        if (RunParameter == 1)
        {
            programOne = inputLines[0];
            programTwo = inputLines[0];
        }
        else
        {
            programOne = inputLines[0];
            programTwo = inputLines[1];
        }

        IRainbowProgramRunner RainbowRoad = new RainbowProgramRunner();
        AnswerOne = RainbowRoad.RunProgram(programOne, "roygbv").ToString();
        AnswerTwo = RainbowRoad.RunOptimisedProgram(programTwo, "roygbv", 'r').ToString();
    }
}
