using Amazon.S3;
using Amazon.S3.Model;

namespace SecureDocumentAPI.Services
{
    public class S3Service
    {
        private readonly IConfiguration _configuration;

        public S3Service(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<string> UploadFileAsync(IFormFile file)
        {
            var accessKey = _configuration["AWS:AccessKey"];
            var secretKey = _configuration["AWS:SecretKey"];
            var bucketName = _configuration["AWS:BucketName"];

            var client = new AmazonS3Client(accessKey, secretKey, Amazon.RegionEndpoint.USEast1);
            var key = Guid.NewGuid() + "_" + file.FileName;

            using var stream = file.OpenReadStream();

            var request = new PutObjectRequest
            {
                BucketName = bucketName,
                Key = key,
                InputStream = stream
            };

            await client.PutObjectAsync(request);

            return key;
        }

        public async Task<Stream> DownloadFileAsync(string key)
        {
            var accessKey = _configuration["AWS:AccessKey"];
            var secretKey = _configuration["AWS:SecretKey"];
            var bucketName = _configuration["AWS:BucketName"];
            var region = _configuration["AWS:Region"];

            var client = new AmazonS3Client(accessKey, secretKey,
                Amazon.RegionEndpoint.GetBySystemName(region));

            var request = new GetObjectRequest
            {
                BucketName = bucketName,
                Key = key
            };

            var response = await client.GetObjectAsync(request);

            return response.ResponseStream;
        }


        public async Task DeleteFileAsync(string key)
        {
            var accessKey = _configuration["AWS:AccessKey"];
            var secretKey = _configuration["AWS:SecretKey"];
            var bucketName = _configuration["AWS:BucketName"];
            var region = _configuration["AWS:Region"];

            var client = new AmazonS3Client(accessKey, secretKey,
                Amazon.RegionEndpoint.GetBySystemName(region));

            var request = new DeleteObjectRequest
            {
                BucketName = bucketName,
                Key = key
            };

            await client.DeleteObjectAsync(request);
        }
    }
}