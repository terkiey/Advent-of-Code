namespace AoC.Days;

internal record VolcanoInstruction(VolcanoLocationInstructionType type, string targetName, (int, int) coordParam = default, string[]? ReferenceLocations = default)
{

}

