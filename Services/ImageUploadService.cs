namespace _8_практическая_работа.Services;

public class ImageUploadService
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".svg" };
    private const long MaxFileSize = 5 * 1024 * 1024;

    private readonly IWebHostEnvironment _env;

    public ImageUploadService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<(bool Success, string Path, string Error)> UploadProductImageAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return (false, string.Empty, "Файл не выбран");

        if (file.Length > MaxFileSize)
            return (false, string.Empty, "Размер файла не должен превышать 5 МБ");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            return (false, string.Empty, "Допустимые форматы: JPG, PNG, GIF, WEBP, SVG");

        var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "products");
        Directory.CreateDirectory(uploadsDir);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(uploadsDir, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return (true, $"/uploads/products/{fileName}", string.Empty);
    }

    public void DeleteImageIfUploaded(string? imageUrl)
    {
        if (string.IsNullOrEmpty(imageUrl) || !imageUrl.StartsWith("/uploads/"))
            return;

        var fullPath = Path.Combine(_env.WebRootPath, imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }
}
