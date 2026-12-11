namespace AoC.Days;

internal class Y2026Day09 : Day
{
    protected override void RunLogic(string[] inputLines)
    {
        ISoftServeMainboard mainboard = new BasicSoftServeMainboard(inputLines);
        AnswerOne = mainboard.BasicDeductionPrintTime().ToString();
        // For troubleshooting:
        // mainboard.PrintCircuit();
        AnswerTwo = mainboard.FullDeductionPrintTime().ToString();
    }
}
