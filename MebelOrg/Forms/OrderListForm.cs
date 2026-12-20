using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MebelOrg.Data;
using MebelOrg.Models;

namespace MebelOrg.Forms
{
    /// <summary>
    /// Список заказов. Просмотр доступен менеджеру и администратору, управление
    /// заказами (добавление/редактирование/удаление) — только администратору.
    /// </summary>
    public partial class OrderListForm : Form
    {
        private readonly User _currentUser;

        public OrderListForm(User currentUser)
        {
            _currentUser = currentUser;
            InitializeComponent();
            Icon = AppResources.GetAppIcon();

            SetupGridColumns();

            // Управление заказами доступно только администратору.
            panelButtons.Visible = _currentUser != null && _currentUser.IsAdmin;

            LoadOrders();
        }

        private bool CanEdit => _currentUser != null && _currentUser.IsAdmin;

        private void SetupGridColumns()
        {
            AddColumn("colOrderId", "№ заказа", 70);
            AddColumn("colOrderDate", "Дата заказа", 110);
            AddColumn("colDeliveryDate", "Дата выдачи", 110);
            AddColumn("colPickup", "Пункт выдачи", 240);
            AddColumn("colClient", "Клиент", 180);
            AddColumn("colStatus", "Статус", 110);
            AddColumn("colReceipt", "Код получения", 110);
        }

        private void AddColumn(string name, string header, int width)
        {
            dataGridViewOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                Width = width
            });
        }

        private void LoadOrders()
        {
            try
            {
                List<Order> orders = DatabaseHelper.GetOrders();
                dataGridViewOrders.Rows.Clear();

                foreach (Order order in orders)
                {
                    int rowIndex = dataGridViewOrders.Rows.Add();
                    DataGridViewRow row = dataGridViewOrders.Rows[rowIndex];
                    row.Tag = order;

                    row.Cells["colOrderId"].Value = order.OrderId;
                    row.Cells["colOrderDate"].Value = order.OrderDate?.ToString("dd.MM.yyyy");
                    row.Cells["colDeliveryDate"].Value = order.DeliveryDate?.ToString("dd.MM.yyyy");
                    row.Cells["colPickup"].Value = order.PickupPointAddress;
                    row.Cells["colClient"].Value = order.ClientName;
                    row.Cells["colStatus"].Value = order.StatusName;
                    row.Cells["colReceipt"].Value = order.ReceiptCode;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить список заказов.\n\nПодробности: " + ex.Message,
                    "Ошибка базы данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private Order GetSelectedOrder()
        {
            return dataGridViewOrders.CurrentRow?.Tag as Order;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            using (var editForm = new OrderEditForm(null))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadOrders();
                }
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            Order selected = GetSelectedOrder();
            if (selected == null)
            {
                MessageBox.Show(
                    "Выберите заказ для редактирования.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            EditOrder(selected);
        }

        private void dataGridViewOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!CanEdit || e.RowIndex < 0)
            {
                return;
            }

            Order selected = dataGridViewOrders.Rows[e.RowIndex].Tag as Order;
            if (selected != null)
            {
                EditOrder(selected);
            }
        }

        private void EditOrder(Order order)
        {
            using (var editForm = new OrderEditForm(order))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadOrders();
                }
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            Order selected = GetSelectedOrder();
            if (selected == null)
            {
                MessageBox.Show(
                    "Выберите заказ для удаления.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Удалить заказ № " + selected.OrderId + "?\nЭто действие необратимо.",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                DatabaseHelper.DeleteOrder(selected.OrderId);
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось удалить заказ.\n\nПодробности: " + ex.Message,
                    "Ошибка базы данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
