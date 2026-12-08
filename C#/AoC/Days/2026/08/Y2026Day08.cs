namespace AoC.Days;

internal class Y2026Day08 : Day
{
    protected override void RunLogic(string[] inputLines)
    {
        INeutrinoStationPasswordGenerator passwordGenerator = new NeutrinoStationPasswordGenerator();
        AnswerOne = passwordGenerator.GeneratePassword(inputLines);
        AnswerTwo = passwordGenerator.GenerateHarderPassword(inputLines);
    }
}
