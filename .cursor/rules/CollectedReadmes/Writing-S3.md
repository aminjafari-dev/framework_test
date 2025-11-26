# Using S3 Object Storage

The framework provides a flexible way to interact with S3-compatible object storage services for storing and retrieving files. This is handled through a core interface and a concrete implementation using Minio.

## Core Interface: `IDataStorage`

The `Entekhab.Core.S3` project defines the central interface, `IDataStorage`, which abstracts the underlying object storage mechanism. Any service that needs to work with files should depend on this interface.

### Methods

The `IDataStorage` interface exposes the following methods for file operations:

- **`Task<DataStorageResult> UploadStreamAsync(string bucketName, string objectName, Stream stream, string contentType)`**: Uploads a file stream to a specified bucket.
- **`Task<Stream> DownloadByObjectName(string bucketName, string objectName)`**: Downloads an object as a stream from the specified bucket.
- **`Task<bool> RemoveStreamAsync(string bucketName, string objectName)`**: Removes an object from the specified bucket.

## Minio Implementation

The framework includes a ready-to-use implementation of `IDataStorage` using Minio, a popular open-source, S3-compatible object storage server. This implementation is provided by the `Entekhab.Core.S3.Minio` project.

## Configuration

To use the Minio data storage provider, you need to register it in your service and provide the necessary configuration in your `appsettings.json`.

### 1. Service Registration (`Program.cs`)

In your `Program.cs` or `Startup.cs` file, call the `AddMinio` extension method on the builder. This will register the `DataStorage` (Minio implementation) as the service for the `IDataStorage` interface.

```csharp
var builder = WebApplication.CreateBuilder(args);

// Add Minio as the S3 provider
builder.AddMinio();

var app = builder.Build();
```

### 2. Application Settings (`appsettings.json`)

Add a `Minio` section to your `appsettings.json` file with the connection details for your Minio server.

```json
{
  "Minio": {
    "Endpoint": "localhost",
    "Port": 9000,
    "AccessKey": "minioadmin",
    "SecretKey": "minioadmin",
    "Ssl": false
  }
}
```

## Usage Example

Once configured, you can inject the `IDataStorage` interface into any service and use it to manage files.

```csharp
using Entekhab.Core.S3.Interfaces;
using System.IO;
using System.Text;
using System.Threading.Tasks;

public class FileManagerService
{
    private readonly IDataStorage _dataStorage;
    private const string MyBucket = "my-application-bucket";

    public FileManagerService(IDataStorage dataStorage)
    {
        _dataStorage = dataStorage;
    }

    public async Task<string> UploadAndRetrieveFileAsync(string fileName, string content)
    {
        // 1. Upload a file
        using (var memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(content)))
        {
            var result = await _dataStorage.UploadStreamAsync(
                bucketName: MyBucket,
                objectName: fileName,
                stream: memoryStream,
                contentType: "text/plain"
            );

            if (!result.IsSuccessful)
            {
                // Handle upload failure
                throw new Exception($"Failed to upload file: {fileName}");
            }
        }

        // 2. Download the file
        using (var downloadedStream = await _dataStorage.DownloadByObjectName(MyBucket, fileName))
        {
            using (var reader = new StreamReader(downloadedStream))
            {
                return await reader.ReadToEndAsync();
            }
        }
    }
}
```
