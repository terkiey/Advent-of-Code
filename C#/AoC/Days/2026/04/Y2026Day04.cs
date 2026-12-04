namespace AoC.Days;

internal class Y2026Day04 : Day
{
    protected override void RunLogic(string[] inputLines)
    {
        IBarcodeInstructionDecoder decoder = new BarcodeInstructionDecoder();
        AnswerOne = decoder.GetMinimumPrinterInstructionSum(inputLines).ToString();
        AnswerTwo = decoder.GetGigaInstructionMinSum(inputLines).ToString();
    }
}
