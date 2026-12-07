using System.Text;

namespace AoC.Days;

internal class Y2026Day06 : Day
{
    protected override void RunLogic(string[] inputLines)
    {
        ILightGridUntangler untangler = new LightGridUntangler();
        untangler.FeedManual(inputLines);
        AnswerOne = untangler.GetCentralLightID().ToString();

        (int, int) coords1 = (-999, -999);
        (int, int) coords2 = (-999, -999);
        int targetId = -9999;
        if (RunParameter == 1)
        {
            coords1 = (47, 30);
            coords2 = (29, 59);
            targetId = 2026;
        }
        else
        {
            coords1 = (11, 20);
            coords2 = (10, 22);
            targetId = 7;
        }

        (int, int) coords = untangler.GetIdCoordinates(coords1, coords2, targetId);
        StringBuilder coordsSb = new();
        coordsSb.Append(coords.Item1.ToString());
        coordsSb.Append(',');
        coordsSb.Append(coords.Item2.ToString());
        AnswerTwo = coordsSb.ToString();
    }
}
