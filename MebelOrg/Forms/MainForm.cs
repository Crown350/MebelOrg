using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MebelOrg.Data;
using MebelOrg.Models;

namespace MebelOrg.Forms
{
    /// <summary>
    /// Главное окно — список товаров. Набор доступных действий (поиск,
    /// сортировка, фильтрация, управление товарами и заказами) зависит от роли
    /// вошедшего пользователя.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly User _currentUser;
        private List<Product> _allProducts = new List<Product>();
        private Font _strikeoutFont;

        // Цвета подсветки строк согласно требованиям задания.
        private static readonly Color DiscountColor = ColorTranslator.FromHtml("#008080");
        private static readonly Color DiscountStrikeColor = Color.FromArgb(255, 210, 210);
        private static readonly Color OutOfStockColor = Color.LightGray;

        public MainForm(User currentUser)
        {
            _currentUser = currentUser;
            InitializeComponent();
            Icon = AppResources.GetAppIcon();
            pictureBoxLogo.Image = AppResources.LoadImageSafe("picture.png");
            _strikeoutFont = new Font(dataGridViewProducts.Font, FontStyle.Strikeout);
            FormClosed += MainForm_FormClosed;

            SetupGridColumns();
            InitializeFilterControls();
            ApplyRolePermissions();
            UpdateUserLabel();
            LoadProducts();
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            ClearGridImages();
            pictureBoxLogo.Image?.Dispose();
            pictureBoxLogo.Image = null;
            _strikeoutFont?.Dispose();
            _strikeoutFont = null;
        }

        private void ClearGridImages()
        {
            foreach (DataGridViewRow row in dataGridViewProducts.Rows)
            {
                var image = row.Cells["colImage"].Value as Image;
                row.Cells["colImage"].Value = null;
                image?.Dispose();
            }
        }

        /// <summary>Определяет, может ли текущий пользователь искать/сортировать/фильтровать.</summary>
        private bool CanManage =>
            _currentUser != null && (_currentUser.IsManager || _currentUser.IsAdmin);

        /// <summary>Определяет, может ли текущий пользователь редактировать товары.</summary>
        private bool CanEdit => _currentUser != null && _currentUser.IsAdmin;

        private void UpdateUserLabel()
        {
            labelUserName.Text = _currentUser == null
                ? "Гость"
                : _currentUser.FullName;
        }

        private void ApplyRolePermissions()
        {
            // Поиск, сортировка и фильтрация доступны только менеджеру и админу.
            panelFilters.Visible = CanManage;
            // Кнопка "Заказы" — менеджеру и администратору.
            buttonOrders.Visible = CanManage;
            // Управление товарами — только администратору.
            panelAdmin.Visible = CanEdit;
        }

        private void InitializeFilterControls()
        {
            comboBoxSort.Items.AddRange(new object[]
            {
                "Без сортировки",
                "Цена (по возрастанию)",
                "Цена (по убыванию)",
                "Количество (по возрастанию)",
                "Количество (по убыванию)"
            });
            comboBoxSort.SelectedIndex = 0;

            comboBoxDiscount.Items.AddRange(new object[]
            {
                "Все диапазоны",
                "0 – 10,99%",
                "11 – 14,99%",
                "15% и более"
            });
            comboBoxDiscount.SelectedIndex = 0;
        }

        private void SetupGridColumns()
        {
            var imageColumn = new DataGridViewImageColumn
            {
                Name = "colImage",
                HeaderText = "Фото",
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                Width = 110
            };
            dataGridViewProducts.Columns.Add(imageColumn);

            AddTextColumn("colArticle", "Артикул", 80);
            AddTextColumn("colName", "Наименование", 220);
            AddTextColumn("colCategory", "Категория", 90);
            AddTextColumn("colDescription", "Описание", 200);
            AddTextColumn("colManufacturer", "Производитель", 110);
            AddTextColumn("colSupplier", "Поставщик", 110);
            AddTextColumn("colPrice", "Цена", 90);
            AddTextColumn("colFinalPrice", "Итоговая цена", 110);
            AddTextColumn("colUnit", "Ед. изм.", 70);
            AddTextColumn("colStock", "На складе", 80);
            AddTextColumn("colDiscount", "Скидка", 80);
        }

        private void AddTextColumn(string name, string header, int width)
        {
            dataGridViewProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                Width = width
            });
        }

        private void LoadProducts()
        {
            try
            {
                _allProducts = DatabaseHelper.GetProducts();
                ApplyView();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить список товаров из базы данных.\n\nПодробности: " + ex.Message,
                    "Ошибка базы данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Применяет поиск, фильтрацию и сортировку (для гостя и клиента —
        /// показывает полный список без обработки).
        /// </summary>
        private void ApplyView()
        {
            IEnumerable<Product> view = _allProducts;

            if (CanManage)
            {
                view = ApplySearch(view);
                view = ApplyDiscountFilter(view);
                view = ApplySort(view);
            }

            RenderProducts(view.ToList());
        }

        private IEnumerable<Product> ApplySearch(IEnumerable<Product> source)
        {
            string query = textBoxSearch.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                return source;
            }

            // Поиск по всем текстовым полям одновременно (регистронезависимо).
            return source.Where(p =>
                ContainsCi(p.Article, query) ||
                ContainsCi(p.ProductName, query) ||
                ContainsCi(p.CategoryName, query) ||
                ContainsCi(p.Description, query) ||
                ContainsCi(p.ManufacturerName, query) ||
                ContainsCi(p.SupplierName, query) ||
                ContainsCi(p.UnitName, query));
        }

        private static bool ContainsCi(string value, string query)
        {
            return value != null &&
                   value.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        private IEnumerable<Product> ApplyDiscountFilter(IEnumerable<Product> source)
        {
            switch (comboBoxDiscount.SelectedIndex)
            {
                case 1: // 0 – 10,99%
                    return source.Where(p => p.Discount < 11m);
                case 2: // 11 – 14,99%
                    return source.Where(p => p.Discount >= 11m && p.Discount < 15m);
                case 3: // 15% и более
                    return source.Where(p => p.Discount >= 15m);
                default: // Все диапазоны
                    return source;
            }
        }

        private IEnumerable<Product> ApplySort(IEnumerable<Product> source)
        {
            switch (comboBoxSort.SelectedIndex)
            {
                case 1:
                    return source.OrderBy(p => p.Price);
                case 2:
                    return source.OrderByDescending(p => p.Price);
                case 3:
                    return source.OrderBy(p => p.StockQuantity);
                case 4:
                    return source.OrderByDescending(p => p.StockQuantity);
                default:
                    return source;
            }
        }

        private void RenderProducts(List<Product> products)
        {
            ClearGridImages();
            dataGridViewProducts.Rows.Clear();

            foreach (Product product in products)
            {
                int rowIndex = dataGridViewProducts.Rows.Add();
                DataGridViewRow row = dataGridViewProducts.Rows[rowIndex];
                row.Tag = product;

                row.Cells["colImage"].Value = AppResources.LoadProductImage(product.ImagePath);
                row.Cells["colArticle"].Value = product.Article;
                row.Cells["colName"].Value = product.ProductName;
                row.Cells["colCategory"].Value = product.CategoryName;
                row.Cells["colDescription"].Value = product.Description;
                row.Cells["colManufacturer"].Value = product.ManufacturerName;
                row.Cells["colSupplier"].Value = product.SupplierName;
                row.Cells["colPrice"].Value = product.Price.ToString("N2");
                row.Cells["colFinalPrice"].Value = product.HasDiscount
                    ? product.FinalPrice.ToString("N2")
                    : product.Price.ToString("N2");
                row.Cells["colUnit"].Value = product.UnitName;
                row.Cells["colStock"].Value = product.StockQuantity;
                row.Cells["colDiscount"].Value = product.Discount.ToString("N2") + "%";

                ApplyRowStyle(row, product);
            }
        }

        /// <summary>
        /// Подсветка строки и оформление цены по правилам задания:
        /// скидка &gt; 15% — фон #008080; нет на складе — серый фон;
        /// при наличии скидки старая цена перечёркнута и красная.
        /// </summary>
        private void ApplyRowStyle(DataGridViewRow row, Product product)
        {
            bool isDiscountHighlighted = false;

            if (product.StockQuantity == 0)
            {
                row.DefaultCellStyle.BackColor = OutOfStockColor;
            }
            else if (product.Discount > 15m)
            {
                row.DefaultCellStyle.BackColor = DiscountColor;
                row.DefaultCellStyle.ForeColor = Color.White;
                isDiscountHighlighted = true;
            }

            if (product.HasDiscount)
            {
                DataGridViewCell priceCell = row.Cells["colPrice"];
                priceCell.Style.Font = _strikeoutFont;
                priceCell.Style.ForeColor = isDiscountHighlighted ? DiscountStrikeColor : Color.Red;

                DataGridViewCell finalCell = row.Cells["colFinalPrice"];
                finalCell.Style.ForeColor = isDiscountHighlighted ? Color.White : Color.Black;
            }
        }

        // ----------------------------------------------------------------
        // Обработчики событий
        // ----------------------------------------------------------------

        private void Filter_Changed(object sender, EventArgs e)
        {
            // Поиск, сортировка и фильтрация выполняются в реальном времени.
            ApplyView();
        }

        private void buttonLogout_Click(object sender, EventArgs e)
        {
            // Возврат на окно входа.
            Close();
        }

        private void buttonOrders_Click(object sender, EventArgs e)
        {
            using (var orderList = new OrderListForm(_currentUser))
            {
                orderList.ShowDialog();
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            using (var editForm = new ProductEditForm(null))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                }
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            Product selected = GetSelectedProduct();
            if (selected == null)
            {
                MessageBox.Show(
                    "Выберите товар, который нужно отредактировать.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            EditProduct(selected);
        }

        private void dataGridViewProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!CanEdit || e.RowIndex < 0)
            {
                return;
            }

            Product selected = dataGridViewProducts.Rows[e.RowIndex].Tag as Product;
            if (selected != null)
            {
                EditProduct(selected);
            }
        }

        private void EditProduct(Product product)
        {
            using (var editForm = new ProductEditForm(product))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                }
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            Product selected = GetSelectedProduct();
            if (selected == null)
            {
                MessageBox.Show(
                    "Выберите товар, который нужно удалить.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Товар, присутствующий в заказе, удалять нельзя.
                if (DatabaseHelper.CountProductUsageInOrders(selected.Article) > 0)
                {
                    MessageBox.Show(
                        "Невозможно удалить товар: он используется в одном или нескольких заказах.",
                        "Удаление запрещено",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "Удалить товар \"" + selected.ProductName + "\"?\nЭто действие необратимо.",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }

                DatabaseHelper.DeleteProduct(selected.Article);

                // Удаляем сохранённое изображение товара, если оно есть.
                DeleteImageFileIfExists(selected.ImagePath);

                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось удалить товар.\n\nПодробности: " + ex.Message,
                    "Ошибка базы данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static void DeleteImageFileIfExists(string imageFileName)
        {
            if (string.IsNullOrWhiteSpace(imageFileName) ||
                string.Equals(imageFileName, "picture.png", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            try
            {
                string path = AppResources.GetSafeResourcePath(imageFileName);
                if (path != null && System.IO.File.Exists(path))
                {
                    System.IO.File.Delete(path);
                }
            }
            catch
            {
                // Удаление файла не критично — игнорируем ошибки файловой системы.
            }
        }

        private Product GetSelectedProduct()
        {
            if (dataGridViewProducts.CurrentRow == null)
            {
                return null;
            }

            return dataGridViewProducts.CurrentRow.Tag as Product;
        }
    }
}
