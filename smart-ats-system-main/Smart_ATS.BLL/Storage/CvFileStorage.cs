namespace Smart_ATS.BLL.Storage
{
    /// <summary>Where CV files live on disk. Must be OUTSIDE wwwroot so files are never served directly (FR-CV-04).</summary>
    public class CvStorageOptions
    {
        public string RootPath { get; set; } = string.Empty;
    }

    /// <summary>Saves, copies, opens and deletes CV files. Files are always stored under random GUID names.</summary>
    public interface ICvFileStorage
    {
        /// <returns>The stored (GUID) file name.</returns>
        Task<string> SaveAsync(byte[] content, string extension);

        /// <summary>Makes a frozen copy (used for the application snapshot) and returns the new stored name.</summary>
        Task<string> CopyAsync(string storedFileName);

        /// <returns>A readable stream, or null if the file is missing.</returns>
        Stream? Open(string storedFileName);

        void Delete(string storedFileName);
    }

    public class CvFileStorage : ICvFileStorage
    {
        private readonly string _root;

        public CvFileStorage(CvStorageOptions options)
        {
            if (string.IsNullOrWhiteSpace(options.RootPath))
                throw new InvalidOperationException("CvStorageOptions.RootPath is not configured.");

            _root = Path.GetFullPath(options.RootPath);
            Directory.CreateDirectory(_root);
        }

        public async Task<string> SaveAsync(byte[] content, string extension)
        {
            var storedName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
            await File.WriteAllBytesAsync(FullPath(storedName), content);
            return storedName;
        }

        public async Task<string> CopyAsync(string storedFileName)
        {
            var source = FullPath(storedFileName);
            if (!File.Exists(source))
                throw new FileNotFoundException("The CV file could not be found on disk.", storedFileName);

            var copyName = $"{Guid.NewGuid():N}{Path.GetExtension(storedFileName).ToLowerInvariant()}";
            await using var input = File.OpenRead(source);
            await using var output = File.Create(FullPath(copyName));
            await input.CopyToAsync(output);
            return copyName;
        }

        public Stream? Open(string storedFileName)
        {
            var path = FullPath(storedFileName);
            return File.Exists(path) ? File.OpenRead(path) : null;
        }

        public void Delete(string storedFileName)
        {
            var path = FullPath(storedFileName);
            if (File.Exists(path)) File.Delete(path);
        }

        // Path.GetFileName strips any directory part, so a stored name can never escape the root folder.
        private string FullPath(string storedFileName) => Path.Combine(_root, Path.GetFileName(storedFileName));
    }
}
