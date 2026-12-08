namespace AoC.Days;

internal record VolcanoFinderInstruction(VolcanoLocationInstructionType type, string[] info)
{
}

internal record VolcanoFinderShiftedFromInstruction(string location, (int, int) shiftVector)
{
}