using AoC.Days3;

namespace AoC.Days;

internal class Y2026Day03 : Day
{
    protected override void RunLogic(string[] inputLines)
    {
        IArtificialForestSquareComputer squareFinder = new ArtificialForestSquareComputer();
        int alignedSquares = squareFinder.CountAlignedSquares(inputLines);
        AnswerOne = alignedSquares.ToString();
        AnswerTwo = (squareFinder.CountMisalignedSquares(inputLines) + alignedSquares).ToString();
    }
}
