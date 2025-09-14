namespace seqDownloader;

public record DownloadFileInfos(string DestFolder, string BaseUrl, string FirstFileName);

public class SequencialFileDownloader(IFileNameBuilder fileNameBuilder, int maxTryCounter = 10)
{
    public async Task Start(params IEnumerable<DownloadFileInfos> downloaderFileInfos)
    {
        foreach (var downloaderFileInfo in downloaderFileInfos)
        {
            var fileName = downloaderFileInfo.FirstFileName;
            var tryCounter = 0;

            do
            {
                try
                {
                    var fileUrl = $"{downloaderFileInfo.BaseUrl}/{fileName}";
                    await TryDownload(fileUrl, downloaderFileInfo.DestFolder);
                    fileName = fileNameBuilder.NextFile(fileName);
                    tryCounter = 0;
                }
                catch (Exception e)
                {
                    tryCounter++;
                }
            } while (tryCounter < maxTryCounter);
        }
    }

    private async Task TryDownload(string url, string destFolder)
    {
        if (!Directory.Exists(destFolder))
            Directory.CreateDirectory(destFolder);

        var fileName = url.Substring(url.LastIndexOf('/') + 1);
        var destFile = Path.Combine(destFolder, fileName);

        using (var httpClient = new HttpClient())
        {
            var httpResponse = await httpClient.GetAsync(url);
            using (var memoryStream = new MemoryStream())
            {
                await httpResponse.Content.CopyToAsync(memoryStream);
            
                if (memoryStream.Length == 0)
                    throw new FileNotFoundException("File not found", url);

                await File.WriteAllBytesAsync(destFile, memoryStream.ToArray());
            }
        }
    }
}
