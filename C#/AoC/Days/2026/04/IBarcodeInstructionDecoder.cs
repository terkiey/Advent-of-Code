namespace AoC.Days;
internal interface IBarcodeInstructionDecoder
{
    int GetMinimumPrinterInstructionSum(string[] barcodeList);
    int GetGigaInstructionMinSum(string[] barcodeList);
}
