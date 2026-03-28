using Azure.Storage.Blobs;
using TimeCapsule.API.Helpers;

namespace TimeCapsule.API.Services
{
    public class AzureFileStorageService : IFileStorageService
    {
        private readonly AzureStorageHelper _storageHelper;
        private readonly BlobContainerClient _containerClient;

        public AzureFileStorageService(AzureStorageHelper storageHelper)
        {
            _storageHelper = storageHelper;
            _containerClient = _storageHelper.GetFilesContainer();

            // Stwórz kontener jeśli nie istnieje
            _containerClient.CreateIfNotExistsAsync().Wait();
        }

        public async Task<string> UploadFileAsync(Stream fileStream, string fileName)
        {
            // Dodaj timestamp do nazwy pliku żeby była unikalna
            var uniqueFileName = $"{DateTime.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid()}_{fileName}";

            var blobClient = _containerClient.GetBlobClient(uniqueFileName);
            await blobClient.UploadAsync(fileStream, overwrite: true);

            return blobClient.Uri.ToString();
        }

        public async Task<List<string>> UploadFilesAsync(List<IFormFile> files)
        {
            var urls = new List<string>();

            foreach (var file in files)
            {
                using (var stream = file.OpenReadStream())
                {
                    var url = await UploadFileAsync(stream, file.FileName);
                    urls.Add(url);
                }
            }

            return urls;
        }

        public async Task<Stream> DownloadFileAsync(string blobUrl)
        {
            var blobName = Path.GetFileName(new Uri(blobUrl).LocalPath);
            var blobClient = _containerClient.GetBlobClient(blobName);

            var response = await blobClient.DownloadAsync();
            return response.Value.Content;
        }

        public async Task DeleteFileAsync(string blobUrl)
        {
            var blobName = Path.GetFileName(new Uri(blobUrl).LocalPath);
            var blobClient = _containerClient.GetBlobClient(blobName);
            await blobClient.DeleteIfExistsAsync();
        }

        public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string containerName)
        {
            var blobClient = _containerClient.GetBlobClient(fileName);

            // Sprawdź czy już istnieje
            if (await blobClient.ExistsAsync())
            {
                // Dodaj timestamp do nazwy
                var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
                var newFileName = $"{Path.GetFileNameWithoutExtension(fileName)}_{timestamp}{Path.GetExtension(fileName)}";
                blobClient = _containerClient.GetBlobClient(newFileName);
            }

            await blobClient.UploadAsync(fileStream, true);
            return blobClient.Uri.ToString();
        }

        public async Task DeleteFileAsync(string fileName, string containerName)
        {
            var blobClient = _containerClient.GetBlobClient(fileName);
            await blobClient.DeleteIfExistsAsync();
        }
    }
}