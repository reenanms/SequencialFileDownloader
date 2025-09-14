namespace seqDownloader;

public class FileNameBuilderNumberSequence : IFileNameBuilder
{
    public string NextFile(string currentFileName)
    {
        var fileNameWithoutExt = Path.GetFileNameWithoutExtension(currentFileName);
        var fileExtension = Path.GetExtension(currentFileName);
    
        var numberLength = 0;
        string number;
        do
        {
            numberLength++;
            var startIndex = fileNameWithoutExt.Length - numberLength;
            number = fileNameWithoutExt.Substring(startIndex, 1);
        } while (number == "9");
    
        var index = fileNameWithoutExt.Length - numberLength;
        var nextNumber = $"{int.Parse(number) + 1}";
        var nextFileName = $"{fileNameWithoutExt.Substring(0, index)}{nextNumber.PadRight(numberLength, '0')}";
    
        return $"{nextFileName}{fileExtension}";
    }
}