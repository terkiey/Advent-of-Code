namespace AoC.Days;

internal class GizmoIdTracker : IGizmoIdTracker
{
    private Dictionary<int, int> idTracker = new();

    private int[][] maxFreqs = [[int.MinValue, -9999], [int.MinValue, -9999], [int.MinValue, -9999]];
    private int[][] minFreqs = [[int.MaxValue, -9999], [int.MaxValue, -9999], [int.MaxValue, -9999]];

    public void CountData(string[] inputLines)
    {
        PopulateTracker(inputLines);
        maxFreqs = TopThree(idTracker);
        CalculateBottomThree(idTracker);
    }

    public int Top3Mult()
    {
        return maxFreqs[0][1] * maxFreqs[1][1] * maxFreqs[2][1];
    }

    public int Bot3Mult()
    {
        return minFreqs[0][1] * minFreqs[1][1] * minFreqs[2][1];
    }

    private void PopulateTracker(string[] inputLines)
    {
        foreach (string line in inputLines)
        {
            int num = int.Parse(line);

            if (idTracker.ContainsKey(num))
            {
                idTracker[num]++;
            }
            else
            {
                idTracker[num] = 1;
            }
        }
    }

    private int[][] TopThree(Dictionary<int, int> tracker)
    {
        int[][] maxArray = [[int.MinValue, -9999], [int.MinValue, -9999], [int.MinValue, -9999]];
        foreach (int num in tracker.Keys)
        {
            int count = tracker[num];
            if (count < maxArray[0][0])
            {
                continue;
            }

            if (count < maxArray[1][0])
            {
                maxArray[0] = [count, num];
            }
            else if (count < maxArray[2][0])
            {
                maxArray[0] = maxArray[1];
                maxArray[1] = [count, num];
            }
            else
            {
                maxArray[0] = maxArray[1];
                maxArray[1] = maxArray[2];
                maxArray[2] = [count, num];
            }
        }
        return maxArray;
    }

    private void CalculateBottomThree(Dictionary<int, int> tracker)
    {
        Dictionary<int, int> reverseTracker = new();
        foreach (int key in tracker.Keys)
        {
            reverseTracker[key] = tracker[key] * -1;
        }
        minFreqs = TopThree(reverseTracker);
    }
}
