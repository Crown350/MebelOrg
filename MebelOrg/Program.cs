using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MebelOrg
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Forms.LoginForm());
        }
    }

    /// <summary>
    /// Вспомогательные методы для доступа к ресурсам приложения (иконка,
    /// логотип, изображения товаров), которые копируются в папку приложения.
    /// </summary>
    static class AppResources
    {
        /// <summary>Папка Resources рядом с исполняемым файлом.</summary>
        public static string ResourcesDirectory =>
            Path.Combine(Application.StartupPath, "Resources");

        /// <summary>Возвращает полный путь к файлу в папке Resources.</summary>
        public static string GetResourcePath(string fileName)
        {
            return Path.Combine(ResourcesDirectory, fileName);
        }

        /// <summary>
        /// Возвращает безопасный путь внутри папки Resources либо null,
        /// если имя файла пустое или выходит за пределы каталога ресурсов.
        /// </summary>
        public static string GetSafeResourcePath(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return null;
            }

            string baseDir = Path.GetFullPath(ResourcesDirectory)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                + Path.DirectorySeparatorChar;
            string fullPath = Path.GetFullPath(Path.Combine(baseDir, fileName));

            return fullPath.StartsWith(baseDir, StringComparison.OrdinalIgnoreCase)
                ? fullPath
                : null;
        }

        /// <summary>Иконка приложения либо null, если файл отсутствует.</summary>
        public static Icon GetAppIcon()
        {
            string path = GetSafeResourcePath("icon.ico");
            return path != null && File.Exists(path) ? new Icon(path) : null;
        }

        /// <summary>
        /// Загружает изображение товара по имени файла. Если файл не найден,
        /// повреждён или имя пустое — возвращает картинку-заглушку picture.png.
        /// </summary>
        public static Image LoadProductImage(string imageFileName)
        {
            string path = GetSafeResourcePath(imageFileName);
            if (path != null && File.Exists(path))
            {
                try
                {
                    return LoadImageWithoutLock(path);
                }
                catch
                {
                    // Если файл изображения повреждён — используем заглушку.
                }
            }

            string placeholder = GetSafeResourcePath("picture.png");
            if (placeholder != null && File.Exists(placeholder))
            {
                try
                {
                    return LoadImageWithoutLock(placeholder);
                }
                catch
                {
                    return null;
                }
            }

            return null;
        }

        /// <summary>
        /// Безопасно загружает изображение из папки Resources. Возвращает null,
        /// если файл отсутствует или не может быть прочитан.
        /// </summary>
        public static Image LoadImageSafe(string fileName)
        {
            try
            {
                string path = GetSafeResourcePath(fileName);
                return path != null && File.Exists(path) ? LoadImageWithoutLock(path) : null;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Загружает изображение в память, не удерживая файл открытым
        /// (чтобы его можно было при необходимости заменить/удалить).
        /// </summary>
        public static Image LoadImageWithoutLock(string path)
        {
            byte[] bytes = File.ReadAllBytes(path);
            using (var stream = new MemoryStream(bytes))
            {
                return Image.FromStream(stream);
            }
        }
    }
}
