namespace seqDownloader;

public interface IFileNameBuilder
{
    string NextFile(string currentFileName);
}