# SequencialFileDownloader

A simple C# console application for downloading files sequentially, with customizable file naming options.

## Features
- Download multiple files from provided URLs
- Sequential file naming using customizable patterns (e.g., numbered, timestamped)
- Extensible file name builder interface for custom strategies

## Getting Started

### Prerequisites
- .NET 9.0 SDK or later

### Building
1. Clone the repository
2. Navigate to the project directory
3. Build the project:
   ```pwsh
   dotnet build
   ```

### Running
You can run the application interactively or provide a list of URLs via a text file.

#### Interactive Mode
```pwsh
dotnet run --project seqDownloader
```
Follow the prompts to enter URLs and configure file naming.

#### Batch Mode (from file)
```pwsh
dotnet run --project seqDownloader -- --input urls.txt --output downloads/
```
Where `urls.txt` contains one URL per line.

## Project Structure
- `Program.cs`: Main entry point, argument parsing, and user interaction
- `SequencialFileDownloader.cs`: Core download logic, error handling, and progress reporting
- `IFileNameBuilder.cs`: Interface for file name builders (custom file naming strategies)
- `FileNameBuilderNumberSequence.cs`: Example implementation for sequential numbering

## Extending
To add new file naming strategies, implement the `IFileNameBuilder` interface and register your builder in `Program.cs`. For example:

```csharp
public class CustomFileNameBuilder : IFileNameBuilder {
   public string NextFile(string currentFileName) {
      // Custom logic
   }
}
```

Then use your builder in the main program.
## Error Handling
The downloader will retry failed downloads up to N (default = 10) times and skip URLs that consistently fail.

## Contributing
Contributions are welcome! Please open issues or submit pull requests for improvements, bug fixes, or new features.


## License
This project is licensed under the MIT License. See the `LICENSE` file for details.
