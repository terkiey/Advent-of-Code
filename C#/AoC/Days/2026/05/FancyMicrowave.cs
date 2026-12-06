using Google.Protobuf;
using System.Text;

namespace AoC.Days;

internal class FancyMicrowave : IFancyMicrowave
{
   public int SumPossibleNumbersWith3ButtonLimit(string buttons)
   {

        string[] commandStrings = GetCommands(buttons);
        var commandPermutations = new List<List<string>>();
        // Get all permutations of 3 or less commands (with replacement).
        for (int i = 0; i < commandStrings.Length; i++)
        {
            // Size 1 permutations
            commandPermutations.Add([commandStrings[i]]);
            for (int j = 0; j < commandStrings.Length; j++)
            {
                // Size 2 permutations
                commandPermutations.Add([commandStrings[i], commandStrings[j]]);
                for (int k = 0; k < commandStrings.Length; k++)
                {
                    // Size3 permutations
                    commandPermutations.Add([commandStrings[i], commandStrings[j], commandStrings[k]]);
                }
            }
        }

        // Run the 3 commands and add the number to a HashSet
        var uniqueNumbers = new HashSet<int>([0]);
        foreach (var commandPermutation in commandPermutations)
        {
            uniqueNumbers.Add(RunPermutation(commandPermutation, 0));
        }

        // Return the count of unique numbers.
        return uniqueNumbers.Sum();
   }

   public int SumPossibleNumbersWith4DigitLimit(string buttons)
   {
        // The obvious answer to me would be a depth-first (to eliminate branches when you hit 5 digits) search of pressing all buttons in each situation.
        string[] commandStrings = GetCommands(buttons);
        HashSet<int> reachedNumbers = new([0]);
        Queue<MicrowaveQueueNode> nodeQueue = [];
        foreach (string command in commandStrings)
        {
            nodeQueue.Enqueue(new(0, command));
        }

        while (nodeQueue.Count > 0)
        {
            MicrowaveQueueNode node = nodeQueue.Dequeue();
            int numberReached = RunSingleCommand(node.Command, node.Number);
            if (numberReached > 9999) { continue; }
            if (reachedNumbers.Add(numberReached))
            {
                foreach(string command in commandStrings)
                {
                    nodeQueue.Enqueue(new(numberReached, command));
                }
            }
        }
        return reachedNumbers.Sum();
   }

   private string[] GetCommands(string buttons)
   {
        string[] commandStrings = buttons.Split(' ');
        for (int commandIndex = 0; commandIndex < commandStrings.Length; commandIndex++)
        {
            commandStrings[commandIndex] = commandStrings[commandIndex].Trim(['[', ']']);
        }
        return commandStrings;
    }

   private int RunPermutation(List<string> commandPermutation, int startNum)
   {
        // Given a start number, run the list of commands and output the result number.
        int displayNum = startNum;
        int commandCount = commandPermutation.Count;
        for (int commandIndex = 0; commandIndex < commandCount; commandIndex++)
        {
            displayNum = RunSingleCommand(commandPermutation[commandIndex], displayNum);
        }

        return displayNum;
    }

    private int RunSingleCommand(string command, int startNum)
    {
        if (command[0] == '*')
        {
            int multiplier = int.Parse(command[1..]);
            return startNum * multiplier;
        }
        
        if (command[0] == '/')
        {
            int divisor = int.Parse(command[1..]);
            return startNum / divisor;
        }

        if (command[0] == 'o')
        {
            return int.Parse(Convert.ToString(startNum, 8));
        }

        if (command[0] == 'b')
        {
            return startNum / 10;
        }

        if (command.Length == 1)
        {
            StringBuilder newNumSb = new(startNum.ToString());
            newNumSb.Append(command);
            return int.Parse(newNumSb.ToString());
        }

        // otherwise it must be the A->B format...
        var numArray = startNum.ToString().ToCharArray();
        for (int numIndex = 0; numIndex < numArray.Length; numIndex++)
        {
            if (numArray[numIndex] == command[0]) { numArray[numIndex] = command[^1]; }
        }
        StringBuilder outputSb = new();
        foreach (char c in numArray) { outputSb.Append(c); }
        return int.Parse(outputSb.ToString());
    }
}
