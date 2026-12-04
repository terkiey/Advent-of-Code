using System.Text;

namespace AoC.Days;

internal class BarcodeInstructionDecoder : IBarcodeInstructionDecoder
{
    public int GetMinimumPrinterInstructionSum(string[] barcodeList)
    {
        int instructionSum = 0;
        foreach (string barcode in barcodeList)
        {
            instructionSum += GetMinimumPrinterInstructionSize(barcode);
        }
        return instructionSum;
    }

    public int GetGigaInstructionMinSum(string[] barcodeList)
    {
        StringBuilder barcodeSb = new();
        foreach (string code in barcodeList)
        {
            barcodeSb.Append(code);
        }
        return GetMinimumPrinterInstructionSize(barcodeSb.ToString());
    }

    private int GetMinimumPrinterInstructionSize(string barcode)
    {
        // First get the count of unique letters, thats the lower bound for min instruction size.
        // Check if its possible with this amount, if not, raise the lower bound and try again.
        int bound = barcode.Distinct<char>().Count(c => c != '?');
        // If there is 1 unique letter (or all '?') then return 1.
        if (bound < 2) { return 1; }

        // Basic idea is that we know what positions will be filled if we fix the size of instruction list, so we just check if each letter lands on different 'tracks' than the others.
        bool success = false;
        while (success == false)
        {
            Dictionary<int, char> trackAssignment = new();
            for (int index = 0; index < barcode.Length; index++)
            {
                success = true;
                char positionColor = barcode[index];
                // Ignore ?
                if (positionColor == '?')
                {
                    continue;
                }

                // If that track is already assigned, check its the right letter, otherwise, got to increase bound.
                int positionTrack = index % bound;
                if (trackAssignment.TryGetValue(positionTrack, out char trackColor))
                {
                    if (trackColor == positionColor)
                    {
                        continue;
                    }

                    success = false;
                    bound++;
                    break;
                }

                // If here, that track wasnt assigned, so just assign it.
                trackAssignment.Add(positionTrack, positionColor);
            }
        }

        return bound;  
    }
}
