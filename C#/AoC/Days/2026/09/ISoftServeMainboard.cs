namespace AoC.Days;

internal interface ISoftServeMainboard
{
    long BasicDeductionPrintTime();
    void PrintCircuit(SoftServeBoardTile[][] board);
    long FullDeductionPrintTime();
}
