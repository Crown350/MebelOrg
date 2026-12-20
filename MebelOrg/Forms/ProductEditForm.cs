using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MebelOrg.Data;
using MebelOrg.Models;

namespace MebelOrg.Forms
{
    /// <summary>
    /// Форма добавления и редактирования товара. При редактировании поля
    /// заполняются текущими значениями, артикул доступен только для чтения.
    /// </summary>
    public partial class ProductEditForm : Form
    {
        private readonly bool _isEdit;

        // Путь к выбранному администратором новому файлу изображения (ещё не сохранён).
        private string _selectedImageSourcePath;
        // Имя файла изображения, которое будет записано в БД.
        private string _imageFileName;

        private const int MaxImageWidth = 300;
        private const int MaxImageHeight = 200;

        public ProductEditForm(Product product)
        {
            InitializeComponent();
            Icon = AppResources.GetAppIcon();

            _isEdit = product != null;
            FormClosed += ProductEditForm_FormClosed;

            LoadLookups();

            if (_isEdit)
            {
                Text = "Редактирование товара";
                FillFromProduct(product);
                // Артикул (идентификатор) при редактировании доступен только для чтения.
                textBoxArticle.ReadOnly = true;
            }
            else
            {
                Text = "Добавление товара";
                pictureBoxProduct.Image = AppResources.LoadProductImage(null);
            }
        }

        private void ProductEditForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            pictureBoxProduct.Image?.Dispose();
            pictureBoxProduct.Image = null;
        }

        private void LoadLookups()
        {
            try
            {
                BindCombo(comboBoxCategory, DatabaseHelper.GetCategories());
                BindCombo(comboBoxManufacturer, DatabaseHelper.GetManufacturers());
                BindCombo(comboBoxSupplier, DatabaseHelper.GetSuppliers());
                BindCombo(comboBoxUnit, DatabaseHelper.GetUnits());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить справочники из базы данных.\n\nПодробности: " + ex.Message,
                    "Ошибка базы данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static void BindCombo(ComboBox combo, Dictionary<int, string> source)
        {
            combo.DataSource = source.ToList();
            combo.DisplayMember = "Value";
            combo.ValueMember = "Key";
        }

        private void FillFromProduct(Product product)
        {
            textBoxArticle.Text = product.Article;
            textBoxName.Text = product.ProductName;
            comboBoxCategory.SelectedValue = product.CategoryId;
            textBoxDescription.Text = product.Description;
            comboBoxManufacturer.SelectedValue = product.ManufacturerId;
            comboBoxSupplier.SelectedValue = product.SupplierId;
            numericPrice.Value = ClampToRange(numericPrice, product.Price);
            comboBoxUnit.SelectedValue = product.UnitId;
            numericStock.Value = ClampToRange(numericStock, product.StockQuantity);
            numericDiscount.Value = ClampToRange(numericDiscount, product.Discount);

            _imageFileName = product.ImagePath;
            pictureBoxProduct.Image = AppResources.LoadProductImage(product.ImagePath);
        }

        private static decimal ClampToRange(NumericUpDown control, decimal value)
        {
            if (value < control.Minimum)
            {
                return control.Minimum;
            }

            if (value > control.Maximum)
            {
                return control.Maximum;
            }

            return value;
        }

        private void buttonChooseImage_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Выбор изображения товара";
                dialog.Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    // Показываем предпросмотр без удержания файла открытым.
                    Image preview = AppResources.LoadImageWithoutLock(dialog.FileName);
                    pictureBoxProduct.Image?.Dispose();
                    pictureBoxProduct.Image = preview;
                    _selectedImageSourcePath = dialog.FileName;
                }
                catch (Exception ex)
                {
                    _selectedImageSourcePath = null;
                    MessageBox.Show(
                        "Не удалось открыть изображение.\n\nПодробности: " + ex.Message,
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }

            string newlySavedImageFileName = null;
            string previousImageFileName = _imageFileName;

            try
            {
                string article = textBoxArticle.Text.Trim();

                if (!_isEdit && DatabaseHelper.ArticleExists(article))
                {
                    MessageBox.Show(
                        "Товар с таким артикулом уже существует. Укажите другой артикул.",
                        "Внимание",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                string newImageFileName = SaveSelectedImageIfAny(article, out newlySavedImageFileName);

                var product = new Product
                {
                    Article = article,
                    ProductName = textBoxName.Text.Trim(),
                    CategoryId = (int)comboBoxCategory.SelectedValue,
                    Description = textBoxDescription.Text.Trim(),
                    ManufacturerId = (int)comboBoxManufacturer.SelectedValue,
                    SupplierId = (int)comboBoxSupplier.SelectedValue,
                    Price = numericPrice.Value,
                    UnitId = (int)comboBoxUnit.SelectedValue,
                    StockQuantity = (int)numericStock.Value,
                    Discount = numericDiscount.Value,
                    ImagePath = newImageFileName
                };

                if (_isEdit)
                {
                    DatabaseHelper.UpdateProduct(product);
                }
                else
                {
                    DatabaseHelper.AddProduct(product);
                }

                // Старый файл удаляем только после успешного сохранения в БД.
                if (newlySavedImageFileName != null &&
                    !string.IsNullOrWhiteSpace(previousImageFileName) &&
                    !string.Equals(previousImageFileName, newlySavedImageFileName, StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(previousImageFileName, "picture.png", StringComparison.OrdinalIgnoreCase))
                {
                    TryDeleteResource(previousImageFileName);
                }

                _imageFileName = newImageFileName;
                _selectedImageSourcePath = null;

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                // Не оставляем файл-сироту, если запись в БД завершилась ошибкой.
                if (newlySavedImageFileName != null)
                {
                    TryDeleteResource(newlySavedImageFileName);
                }

                MessageBox.Show(
                    "Не удалось сохранить товар.\n\nПодробности: " + ex.Message,
                    "Ошибка базы данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(textBoxArticle.Text))
            {
                ShowValidation("Введите артикул товара.", textBoxArticle);
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                ShowValidation("Введите наименование товара.", textBoxName);
                return false;
            }

            if (comboBoxCategory.SelectedValue == null ||
                comboBoxManufacturer.SelectedValue == null ||
                comboBoxSupplier.SelectedValue == null ||
                comboBoxUnit.SelectedValue == null)
            {
                ShowValidation("Заполните все выпадающие списки (категория, производитель, поставщик, единица измерения).", null);
                return false;
            }

            // Цена и количество не могут быть отрицательными — гарантируется
            // диапазоном NumericUpDown, но проверяем явно для надёжности.
            if (numericPrice.Value < 0)
            {
                ShowValidation("Цена не может быть отрицательной.", numericPrice);
                return false;
            }

            if (numericStock.Value < 0)
            {
                ShowValidation("Количество на складе не может быть отрицательным.", numericStock);
                return false;
            }

            return true;
        }

        private void ShowValidation(string message, Control focus)
        {
            MessageBox.Show(
                message,
                "Проверка данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            focus?.Focus();
        }

        /// <summary>
        /// Если выбрано новое изображение — уменьшает его до 300x200 и сохраняет
        /// в папку Resources приложения. Возвращает имя сохранённого файла либо
        /// текущее (если изображение не менялось).
        /// </summary>
        private string SaveSelectedImageIfAny(string article, out string savedFileName)
        {
            savedFileName = null;
            if (string.IsNullOrEmpty(_selectedImageSourcePath))
            {
                return _imageFileName;
            }

            Directory.CreateDirectory(AppResources.ResourcesDirectory);

            string safeArticle = MakeFileSafe(article);
            string fileName = "product_" + safeArticle + "_" +
                DateTime.Now.ToString("yyyyMMddHHmmss") + ".png";
            string destinationPath = AppResources.GetResourcePath(fileName);

            using (Image source = AppResources.LoadImageWithoutLock(_selectedImageSourcePath))
            using (Image resized = ResizeImage(source, MaxImageWidth, MaxImageHeight))
            {
                resized.Save(destinationPath, ImageFormat.Png);
            }

            savedFileName = fileName;
            return fileName;
        }

        private static string MakeFileSafe(string value)
        {
            char[] invalid = Path.GetInvalidFileNameChars();
            return new string(value.Select(c => invalid.Contains(c) ? '_' : c).ToArray());
        }

        private static void TryDeleteResource(string fileName)
        {
            try
            {
                string path = AppResources.GetSafeResourcePath(fileName);
                if (path != null && File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch
            {
                // Удаление старого файла не критично.
            }
        }

        /// <summary>
        /// Масштабирует изображение так, чтобы оно поместилось в заданные
        /// размеры с сохранением пропорций.
        /// </summary>
        private static Image ResizeImage(Image source, int maxWidth, int maxHeight)
        {
            double ratio = Math.Min(
                (double)maxWidth / source.Width,
                (double)maxHeight / source.Height);

            // Не увеличиваем маленькие изображения.
            if (ratio > 1.0)
            {
                ratio = 1.0;
            }

            int width = Math.Max(1, (int)(source.Width * ratio));
            int height = Math.Max(1, (int)(source.Height * ratio));

            var result = new Bitmap(width, height);
            using (var graphics = Graphics.FromImage(result))
            {
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.DrawImage(source, 0, 0, width, height);
            }

            return result;
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
