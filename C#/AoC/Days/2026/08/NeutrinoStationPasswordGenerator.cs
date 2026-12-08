using System.Text;

namespace AoC.Days;

internal class NeutrinoStationPasswordGenerator : INeutrinoStationPasswordGenerator
{
    public string GeneratePassword(string[] parameters)
    {
        string seedLine = parameters[0];
        string passwordStartLine = parameters[1];
        string passwordLengthLine = parameters[2];

        string seedString = seedLine.Split(' ')[1];
        string passwordStartString = passwordStartLine.Split(' ')[^1];
        string passwordLengthString = passwordLengthLine.Split(' ')[^1];

        int passwordStartIndex = int.Parse(passwordStartString) - 1;
        int passwordLength = int.Parse(passwordLengthString);

        List<char> seedCharList = [.. seedString];

        int step = 0;
        int sectionEndPoint = 1;

        while (seedCharList.Count < passwordStartIndex + passwordLength)
        {
            List<char> section = seedCharList[step..sectionEndPoint];
            for (int i = section.Count - 1; i > -1; i--)
            {
                char currentLetter = section[i];
                seedCharList.Add(currentLetter);
            }
            sectionEndPoint++;
            seedCharList.RemoveAt(0);
            passwordStartIndex -= 1;
        }

        int passwordEndIndex = passwordStartIndex + passwordLength;
        List<char> passwordCharList = seedCharList[passwordStartIndex..passwordEndIndex];
        return string.Concat(passwordCharList);
    }

    public string GenerateHarderPassword(string[] parameters)
    {
        // Could optimise this by recursively using the same method to break down into even smaller parts? Maybe.
        string seedLine = parameters[0];
        string passwordStartLine = parameters[1];
        string passwordLengthLine = parameters[2];

        string seedString = seedLine.Split(' ')[1];
        string passwordStartString = passwordStartLine.Split(' ')[^1];
        string passwordLengthString = passwordLengthLine.Split(' ')[^1];

        long passwordStartIndex = long.Parse(passwordStartString) - 1;
        int passwordLength = int.Parse(passwordLengthString);
        passwordStartIndex += 100000000000000;

        // Figure out how many steps it will take to get the required length:
        // Sum of first n integers is n(n+1) / 2
        // n^2 + n = 200 trillion (minus 5)
        // quadratic formula gives the number of steps:
        // Required length is (passwordLength + passwordStart) - 1  [passwordStartIndex is passwordstart -1 already]

        long requiredLength = passwordLength + passwordStartIndex;
        long generatedCharactersRequired = requiredLength - seedString.Length;
        long discriminant = 1 + (8 * generatedCharactersRequired);

        // required step number is 1 too low because it rounds down (due to adding some password length etc. which are dwarfed by the integer addition), so adding 1 too.
        // This is the number of steps to make a string that in the last step, exceeded the requirements and password is now available.
        int requiredStepNumber = (int)((-1 + Math.Sqrt(discriminant)) / 2) + 1;
        int priorStepNumber = requiredStepNumber - 1;
        double priorAlgStringLength = seedString.Length + (Math.Pow(priorStepNumber, 2) + priorStepNumber) / 2;
        double fullAlgStringLength = seedString.Length + (Math.Pow(requiredStepNumber, 2) + requiredStepNumber) / 2;
        

        List<char> seedCharList = [.. seedString];
        // Generate the first "2*steps required" amount of characters in the alg string.
        int step = 0;
        List<char> section = [];
        while (seedCharList.Count < (requiredStepNumber*2))
        {
            int sectionEndPoint = (2 * step) + 1;
            section = seedCharList[step..sectionEndPoint];
            for (int i = section.Count - 1; i > -1; i--)
            {
                char currentLetter = section[i];
                seedCharList.Add(currentLetter);
            }
            step++;
        }

        int sectionEndIndex = (priorStepNumber * 2) + 1;
        section = seedCharList[priorStepNumber..sectionEndIndex];
        section.Reverse();

        // So the password starts at passwordStart, and has passwordLength, so just deduce where in the section that would be.
        double passwordDepthInSection = passwordStartIndex - priorAlgStringLength;
        double deducedPasswordEnd = passwordDepthInSection + passwordLength;
        List<char> password = section[(int)passwordDepthInSection..(int)deducedPasswordEnd];
        return string.Concat(password);
    }
}
