namespace AoC.Days;

internal interface IGizmoIdTracker
{
    void CountData(string[] data);
    int Top3Mult();
    int Bot3Mult();
}
