namespace DE
{
    internal static class ImageHelper
    {
        private static readonly string ImagesDir = Path.Combine(AppContext.BaseDirectory, "Images");
        private static readonly string PropertiesDir = Path.Combine(AppContext.BaseDirectory, "Properties");

        /// <summary>
        /// Загружает изображение товара по имени файла с резервным поиском в Properties и заглушкой picture.png.
        /// </summary>
        public static Image? LoadProductImage(string? photoName)
        {
            string? resolvedPath = ResolveImagePath(photoName) ?? ResolveImagePath("picture.png");
            return resolvedPath != null ? Image.FromFile(resolvedPath) : null;
        }

        private static string? ResolveImagePath(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return null;

            string cleanName = Path.GetFileName(fileName.Trim());
            string inImages = Path.Combine(ImagesDir, cleanName);
            if (File.Exists(inImages))
                return inImages;

            string inProperties = Path.Combine(PropertiesDir, cleanName);
            if (File.Exists(inProperties))
                return inProperties;

            return null;
        }
    }
}
