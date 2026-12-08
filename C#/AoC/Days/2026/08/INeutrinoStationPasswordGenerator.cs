namespace AoC.Days;

internal interface INeutrinoStationPasswordGenerator
{
    string GeneratePassword(string[] parameters);
    string GenerateHarderPassword(string[] parameters);
}
