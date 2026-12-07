namespace AoC.Days;
internal class LightGridUntangler : ILightGridUntangler
{
    private Dictionary<int, List<int>> lightConnections = [];
    private List<int> _edgePath1 = [];
    private List<int> _edgePath2 = [];
    private List<int> _midPath = [];
    private int[] cornerIds = new int[4];
    private int oppositeCorner = -1;

    public void FeedManual(string[] instructionManual)
    {
        UpdateLightConnections(instructionManual);
    }

    public int GetCentralLightID()
    {
        /* The strategy:
         * Gather all connections (build the grid) and then deduce corners (only 2 connections), then find fastest path between corners using breadth-first search.
         * If we take half the path between two corners (that are not diagonally oppsiote), then we know the centre of that edge.
         * Then take fastest path between the two edge midpoints and half it to get the centre.
         */
        // Find the corner lights.
        int cornersFound = 0;
        foreach (int lightId in lightConnections.Keys)
        {
            if (lightConnections[lightId].Count == 2)
            {
                cornerIds[cornersFound] = lightId;
                cornersFound++;
            }
        }

        // Find two pairs of corners that have the shorter path to eachother (not diagonal opposite), and dont share a corner. Then just do the strat.
        int startPoint = cornerIds[0];
        List<int> temp1 = GetFastestPath(startPoint, cornerIds[1], lightConnections);
        List<int> temp2 = GetFastestPath(startPoint, cornerIds[2], lightConnections);
        int cornerRemain;
        if (temp1.Count > temp2.Count)
        {
            _edgePath1 = temp2;
            cornerRemain = 1;
            oppositeCorner = 1;
        }
        else if (temp1.Count < temp2.Count)
        {
            _edgePath1 = temp1;
            cornerRemain = 2;
            oppositeCorner = 2;
        }
        else
        {
            _edgePath1 = temp1;
            cornerRemain = 2;
            oppositeCorner = 3;
        }

            _edgePath2 = GetFastestPath(cornerIds[3], cornerIds[cornerRemain], lightConnections);
        int midPoint1 = _edgePath1[_edgePath1.Count / 2];
        int midPoint2 = _edgePath2[_edgePath2.Count / 2];
        _midPath = GetFastestPath(midPoint1, midPoint2, lightConnections);
        return _midPath[_midPath.Count / 2];
    }

    public (int, int) GetIdCoordinates((int, int) finalCoords1, (int, int) finalCoords2, int targetId)
    {
        /* Traverse down an edge, checking the length of the fastest path to 1, 2 and 3 at each point.
         * When you are at the closest part of an edge to these coordinates each (separate 3 edge points) those are the points that have one coordinate in line.
         * So you can deduce which coordinate is in line, and then get the grid oriented.
         * Then find the edgepoint closest to 2026 and use that to deduce 2026's coordinates.
         */
        //(int, int) finalCoords3 = (56, 35);

        int[] idsToCheck = [1, 2, targetId];

        // Hold a list for id 1, 2 and 3.
        List<int>[] fastestPathsAxis1 = [[], [], []];
        for (int lightToCheck = 0; lightToCheck < 3; lightToCheck++)
        {
            int lightIdToCheck = idsToCheck[lightToCheck];
            for (int edgeLightIndex = 0; edgeLightIndex < _edgePath1.Count;  edgeLightIndex++)
            {
                List<int> currentFastest = GetFastestPath(_edgePath1[edgeLightIndex], lightIdToCheck, lightConnections);
                if (fastestPathsAxis1[lightToCheck].Count == 0 || currentFastest.Count < fastestPathsAxis1[lightToCheck].Count)
                {
                    fastestPathsAxis1[lightToCheck] = currentFastest;
                }
                else if (fastestPathsAxis1[lightToCheck].Count < currentFastest.Count)
                {
                    break;
                }
            }
        }

        // Repeat for other axis edge
        int cornerPerpId = 1;
        if (oppositeCorner == 1) cornerPerpId = 2;
        List<int> _edgePath3 = GetFastestPath(cornerIds[oppositeCorner], cornerIds[cornerPerpId], lightConnections);
        // Now make the fastestPaths list for the other axis.
        List<int>[] fastestPathsAxis2 = [[], [], []];
        for (int lightToCheck = 0; lightToCheck < 3; lightToCheck++)
        {
            int lightIdToCheck = idsToCheck[lightToCheck];
            for (int edgeLightIndex = 0; edgeLightIndex < _edgePath3.Count; edgeLightIndex++)
            {
                List<int> currentFastest = GetFastestPath(_edgePath3[edgeLightIndex], lightIdToCheck, lightConnections);
                if (fastestPathsAxis2[lightToCheck].Count == 0 || currentFastest.Count < fastestPathsAxis2[lightToCheck].Count)
                {
                    fastestPathsAxis2[lightToCheck] = currentFastest;
                }
                else if (fastestPathsAxis2[lightToCheck].Count < currentFastest.Count)
                {
                    break;
                }
            }
        }

        // Now we have fastest paths for id 1, 2, 3 use these to deduce which axes our edges are perpendicular with.
        int xGap = finalCoords1.Item1 - finalCoords2.Item1;
        int yGap = finalCoords1.Item2 - finalCoords2.Item2;

        int pathGap1 = fastestPathsAxis1[0].Count - fastestPathsAxis1[1].Count;
        bool xPerpAxis1 = false;
        if (Math.Abs(xGap) == Math.Abs(pathGap1))
        {
            xPerpAxis1 = true;
        }
        bool xPerpAxis2 = !xPerpAxis1;

        // Now figure out if each coordinate is flipped.
        bool axisFlipped1 = true;
        int gapToCheck = xPerpAxis1 ? xGap : yGap;
        if (gapToCheck == pathGap1) { axisFlipped1 = false; }

        int pathGap2 = fastestPathsAxis2[0].Count - fastestPathsAxis2[1].Count;
        gapToCheck = xPerpAxis2 ? xGap : yGap;
        bool axisFlipped2 = true;
        if (gapToCheck == pathGap2) { axisFlipped2 = false; }

        // Now, use the distance from each axes for id 1 and id 2026 and thats enough info to calculate id 2026 position relative to 1 and therefore overall.
        int axis1Gap = fastestPathsAxis1[2].Count - fastestPathsAxis1[0].Count;
        int axis2Gap = fastestPathsAxis2[2].Count - fastestPathsAxis2[0].Count;

        if (axisFlipped1)
        {
            axis1Gap *= -1;
        }
        if (axisFlipped2)
        {
            axis2Gap *= -1;
        }

        int xCoordTarget = xPerpAxis1 ? finalCoords1.Item1 + axis1Gap : finalCoords1.Item2 + axis1Gap;
        int yCoordTarget = xPerpAxis2 ? finalCoords1.Item1 + axis2Gap : finalCoords1.Item2 + axis2Gap;

        return (xCoordTarget, yCoordTarget);
    }

    private void UpdateLightConnections(string[] instructionManual)
    {
        foreach (string manualLine in instructionManual)
        {
            string[] dashSplit = manualLine.Split('-');
            int lightOne = int.Parse(dashSplit[0]);
            if (!lightConnections.TryGetValue(lightOne, out List<int>? connectedLightsList))
            {
                connectedLightsList = [];
                lightConnections.Add(lightOne, connectedLightsList);
            }

            foreach (string lightTwoString in dashSplit[1].Split(','))
            {
                int lightTwo = int.Parse(lightTwoString);
                if (!lightConnections.TryGetValue(lightTwo, out List<int>? connectedLightsListTwo))
                {
                    connectedLightsListTwo = [];
                    lightConnections.Add(lightTwo, connectedLightsListTwo);
                }

                connectedLightsList.Add(lightTwo);
                connectedLightsListTwo.Add(lightOne);
            }
        }
    }

    private List<int> GetFastestPath(int idOne, int idTwo, Dictionary<int, List<int>> lightConnections)
    {
        if (idOne == idTwo)
        {
            return [idOne];
        }

        HashSet<int> lightsReached = [idOne];
        Queue<LightGridUntanglingMazerNode> nodeQueue = [];
        nodeQueue.Enqueue(new(idOne, [idOne]));
        List<int> fastestPath = [];

        while (nodeQueue.Count > 0)
        {
            LightGridUntanglingMazerNode node = nodeQueue.Dequeue();
            foreach (int nextLight in lightConnections[node.LightId])
            {
                if(!lightsReached.Add(nextLight))
                {
                    continue;
                }

                if (nextLight == idTwo)
                {
                    fastestPath = [.. node.Path, idTwo];
                    break;
                }
                LightGridUntanglingMazerNode newNode = new(nextLight, [..node.Path, nextLight]);
                nodeQueue.Enqueue(newNode);
            }
            if (fastestPath.Count > 0)
            {
                break;
            }
        }
        return fastestPath;
    }
}
