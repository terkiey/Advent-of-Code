namespace AoC.Days;

internal interface IVolcanoLocationFinder
{
    string[] FindTarget(string[] instructions, string target);
    void CleanCache();
}
