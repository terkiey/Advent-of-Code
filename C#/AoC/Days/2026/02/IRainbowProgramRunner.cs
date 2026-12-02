namespace AoC.Days;

internal interface IRainbowProgramRunner
{
    int RunProgram(string program, string pattern);
    int RunOptimisedProgram(string program, string pattern, char startLetter);
}
