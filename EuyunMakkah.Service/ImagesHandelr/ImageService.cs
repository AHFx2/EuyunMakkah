using Microsoft.AspNetCore.Http;

namespace EuyunMakkah.Service.ImagesHandelr
{
    public class ImageService
    {
        private string _FolderPath => "F:\\coding\\Projects\\EuyunMakkah\\EuyunMakkah.API\\wwwroot\\uploads\\images";
        public async Task<string?> SaveImageAsync(IFormFile image )
        {
            // Validate the image file
            if (!IsValidImage(image))
                return null;

            // Get file extension and generate a unique filename
            var extension = Path.GetExtension(image.FileName).ToLower();
            var fileName = $"{Guid.NewGuid()}{extension}";

            // Construct the folder path
            var folderPath = this._FolderPath;
            try
            {
                // Create the folder if it doesn't exist
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                // Generate full file path
                var filePath = Path.Combine(folderPath, fileName);

                // Save the image to the file system
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                // Return relative path for public access
                return fileName;
            }
            catch (Exception ex)
            {
                return null;
            }

        }


        public void DeleteImage(string relativePath)
        {
            try
            {
                var filePath = Path.Combine(this._FolderPath, relativePath.TrimStart('/'));
                if (File.Exists(filePath))
                    File.Delete(filePath);
            }
            catch
            {
                throw;
            }
        }


        public async Task<string?> ReplaceImageAsync(IFormFile newImage, string? existingImageUrl )
        {
            // Delete the existing image if it exists
            if (!string.IsNullOrWhiteSpace(existingImageUrl))
            {
                DeleteImage(existingImageUrl);
            }

            // Save and return the new image URL
            return await SaveImageAsync(newImage);
        }



        #region Helper methods
        private bool HasAllowedExtension(string extension)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp", ".bmp", ".heic", ".heif" };
            return allowedExtensions.Contains(extension);
        }

        private bool IsWithinAllowedSize(IFormFile image)
        {
            const long maxAllowedSizeInBytes = 5 * 1024 * 1024; // 5MB
            return image.Length <= maxAllowedSizeInBytes;
        }

        private bool IsValidImage(IFormFile image)
        {
            var extension = Path.GetExtension(image.FileName).ToLower();
            return HasAllowedExtension(extension) && IsWithinAllowedSize(image);
        }

        public async Task DeleteImageAsync(string? relativePath)
        {
            if (!string.IsNullOrEmpty(relativePath))
            {
                try
                {
                    // Perform file deletion asynchronously
                    if (File.Exists(relativePath))
                    {
                        await Task.Run(() => File.Delete(relativePath));
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting image: {ex.Message}");
                }
            }
        }

        public async Task DeleteImagesAsync(List<string>? relativePaths)
        {
            if (relativePaths != null && relativePaths.Any())
            {
                try
                {
                    foreach (var path in relativePaths)
                    {
                        if (File.Exists(path))
                        {
                            await Task.Run(() => File.Delete(path));
                        }
                    }
                }
                catch (Exception ex)
                {

                }
            }
        }

        #endregion
    }
}
