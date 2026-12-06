namespace AoC.Days;

internal class Y2026Day05 : Day
{
    protected override void RunLogic(string[] inputLines)
    {
        IFancyMicrowave microwave = new FancyMicrowave();
        string buttons = inputLines[0];
        AnswerOne = microwave.SumPossibleNumbersWith3ButtonLimit(buttons).ToString();
        AnswerTwo = microwave.SumPossibleNumbersWith4DigitLimit(buttons).ToString();

    }
}
