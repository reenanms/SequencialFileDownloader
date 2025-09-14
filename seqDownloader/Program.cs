using seqDownloader;

var fileHandles = new List<DownloadFileInfos>()
{
    new(@"C:\Users\reena\Desktop\fotos\TST", "https://www.stproducoes.com.br/index.php/foto", $"103{"20468".PadLeft(11, '0')}ST205643958.jpg"),
    // new(@"C:\Users\reena\Desktop\fotos\Formatura - Momentos", "https://www.stproducoes.com.br/index.php/foto", $"103{"20468".PadLeft(11, '0')}ST205643958.jpg"),
    // new(@"C:\Users\reena\Desktop\fotos\Formatura - Abraço", "https://www.stproducoes.com.br/index.php/foto", $"103{"20467".PadLeft(11, '0')}ST105643958.jpg"),
    // new(@"C:\Users\reena\Desktop\fotos\Formatura - Colação Lateral", "https://www.stproducoes.com.br/index.php/foto", $"103{"20466".PadLeft(11, '0')}ST205642888.jpg"),
    // new(@"C:\Users\reena\Desktop\fotos\Formatura - Colação Frontal", "https://www.stproducoes.com.br/index.php/foto", $"103{"20465".PadLeft(11, '0')}ST205642357.jpg"),
    // new(@"C:\Users\reena\Desktop\fotos\Formatura - Levantada", "https://www.stproducoes.com.br/index.php/foto", $"103{"20464".PadLeft(11, '0')}ST205642188.jpg"),
    // new(@"C:\Users\reena\Desktop\fotos\Formatura - Toten", "https://www.stproducoes.com.br/index.php/foto", $"103{"20463".PadLeft(11, '0')}ST205642001.jpg"),
    // new(@"C:\Users\reena\Desktop\fotos\Formatura - Externas", "https://www.stproducoes.com.br/index.php/foto", $"103{"20462".PadLeft(11, '0')}ST205641029.jpg"),
    // new(@"C:\Users\reena\Desktop\fotos\Formatura - Estúdio 2", "https://www.stproducoes.com.br/index.php/foto", $"103{"20461".PadLeft(11, '0')}ST205640776.jpg"),
    // new(@"C:\Users\reena\Desktop\fotos\Formatura - Estúdio 1", "https://www.stproducoes.com.br/index.php/foto", $"103{"20460".PadLeft(11, '0')}ST205640293.jpg"),
};

var fileNameBuilder = new FileNameBuilderNumberSequence();
await new SequencialFileDownloader(fileNameBuilder)
    .Start(fileHandles);

