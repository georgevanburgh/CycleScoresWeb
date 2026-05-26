using Azure.Storage.Blobs;

namespace CycleScoresWeb.Data
{
    public static class BlobSeedData
    {
        public static async Task InitializeAsync(BlobServiceClient blobServiceClient, string contentRootPath)
        {
            var communiques = blobServiceClient.GetBlobContainerClient("communiques");
            await communiques.CreateIfNotExistsAsync();
            await blobServiceClient.GetBlobContainerClient("header-images").CreateIfNotExistsAsync();

            var seedDirectory = Path.Combine(contentRootPath, "Data", "communiques");
            if (!Directory.Exists(seedDirectory))
            {
                return;
            }

            foreach (var file in Directory.EnumerateFiles(seedDirectory, "*.json"))
            {
                var blob = communiques.GetBlobClient(Path.GetFileName(file));
                if (await blob.ExistsAsync())
                {
                    continue;
                }

                await using var stream = File.OpenRead(file);
                await blob.UploadAsync(stream);
            }
        }
    }
}
