namespace AoC.Days;

internal interface IVolcanoFlowCalculator
{
    public (int, int) SolveAll(string target);
    public void ParseInstructions(string[] instructions);
}
