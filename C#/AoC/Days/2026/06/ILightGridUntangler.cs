namespace AoC.Days;
internal interface ILightGridUntangler
{
    void FeedManual(string[] instructionManual);
    int GetCentralLightID();
    (int, int) GetIdCoordinates((int, int) finalCoords1, (int, int) finalCoords2, int targetId);
}
