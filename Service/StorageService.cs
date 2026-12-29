using Amazon.S3;
using Amazon.S3.Model;
using EazyTrade.ConfigurationModels;
using EazyTrade.Interface.Service;
using EazyTrade.Interface.Repository;
using EazyTrade.Models;
using Microsoft.Extensions.Options;
using Amazon.Runtime;

namespace EazyTrade.Service
{
    public class StorageService : IStorageService
    {
        private readonly SupabaseS3Configuration _supabaseS3Configuration;
        private readonly IImageFileRepository _imageFileRepository;

        public StorageService(
            IOptions<SupabaseS3Configuration> supabaseS3Configuration,
            IImageFileRepository imageFileRepository)
        {
            _supabaseS3Configuration = supabaseS3Configuration.Value;
            _imageFileRepository = imageFileRepository;
        }
        public async Task<string> UploadFile(IFormFile file, string folderPrefix)
        {
            var s3Config = new AmazonS3Config
            {
                ServiceURL = _supabaseS3Configuration.Endpoint,
                ForcePathStyle = true,
                AuthenticationRegion = _supabaseS3Configuration.Region
            };
            using var client = new AmazonS3Client(
                new BasicAWSCredentials(
                    _supabaseS3Configuration.AccessKey,
                    _supabaseS3Configuration.SecretKey),
                s3Config);

            using var stream = file.OpenReadStream();

            var key = $"{folderPrefix}/{DateTime.Now:yyyyMMddhhmmss}{file.FileName}";

            var putObjectRequest = new PutObjectRequest()
            {
                BucketName = _supabaseS3Configuration.BucketName,
                Key = key,
                InputStream = stream,
                ContentType = file.ContentType
            };

            await client.PutObjectAsync(putObjectRequest);
            return key;
        }

        public async Task<ImageFile> UploadAndSaveImageAsync(IFormFile file, int referenceId, string referenceType, int userId)
        {
            // 1. Upload file to S3
            string uniqueKey = await UploadFile(file, referenceType);
            string bucketName = _supabaseS3Configuration.BucketName;
            string encodedKey = string.Join("/", uniqueKey.Split('/').Select(Uri.EscapeDataString)); //encoded to escaped representation for URL
            string fileUrl = $"{_supabaseS3Configuration.BasePublicUrl.TrimEnd('/')}/{Uri.EscapeDataString(bucketName)}/{encodedKey}";

            // 2. Query for existing image file record
            var existingImage = await _imageFileRepository.GetImageByReferenceAsync(referenceId, referenceType);

            if (existingImage != null)
            {
                existingImage.FileName = uniqueKey;
                existingImage.FileUrl = fileUrl;
                existingImage.FileSize = file.Length;
                existingImage.MimeType = file.ContentType;
                existingImage.UpdateAt = DateTime.UtcNow;
                existingImage.UpdateBy = userId;

                await _imageFileRepository.UpdateAsync(existingImage.Id, existingImage);
                return existingImage;
            }
            else
            {
                var newImage = new ImageFile
                {
                    FileName = uniqueKey,
                    FileUrl = fileUrl,
                    FileSize = file.Length,
                    MimeType = file.ContentType,
                    ReferenceId = referenceId,
                    ReferenceType = referenceType,
                    CreateBy = userId,
                    CreateAt = DateTime.UtcNow,
                    UpdateBy = userId,
                    UpdateAt = DateTime.UtcNow
                };

                await _imageFileRepository.CreateAsync(newImage);
                return newImage;
            }
        }
    }
}