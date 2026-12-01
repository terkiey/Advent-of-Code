namespace AoC.Days;

internal class Y2026Day01 : Day
{
    protected override void RunLogic(string[] inputLines)
    {
        IGizmoIdTracker idCounter = new GizmoIdTracker();
        idCounter.CountData(inputLines);
        AnswerOne = idCounter.Top3Mult().ToString();
        AnswerTwo = idCounter.Bot3Mult().ToString();
    }
}
