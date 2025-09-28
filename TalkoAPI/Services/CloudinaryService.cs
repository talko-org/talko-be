using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Options;

public class CloudinaryService {
    private readonly Cloudinary _cloudinary;

    public CloudinaryService(IOptions<CloudinarySettings> config) {
        if (string.IsNullOrEmpty(config.Value.CloudName) ||
            string.IsNullOrEmpty(config.Value.ApiKey) ||
            string.IsNullOrEmpty(config.Value.ApiSecret)) {
            throw new ArgumentException("Cloudinary configuration is missing!");
        }

        var account = new Account(
            config.Value.CloudName,
            config.Value.ApiKey,
            config.Value.ApiSecret
        );

        _cloudinary = new Cloudinary(account);
    }

    public async Task<ImageUploadResult> UploadImageAsync(IFormFile file) {
        await using var stream = file.OpenReadStream();

        var uploadParams = new ImageUploadParams {
            File = new FileDescription(file.FileName, stream),
            Transformation = new Transformation()
                .Height(500).Width(500).Crop("fill").Gravity("face"),
            Folder = "avatars"
        };

        return await _cloudinary.UploadAsync(uploadParams);
    }

    public async Task<DeletionResult> DeleteImageAsync(string publicId) {
        return await _cloudinary.DestroyAsync(new DeletionParams(publicId));
    }
}

public class CloudinarySettings {
    public string CloudName { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string ApiSecret { get; set; } = string.Empty;
}
