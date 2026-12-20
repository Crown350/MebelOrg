using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MebelOrg.Data;
using MebelOrg.Models;

namespace MebelOrg.Forms
{
    /// <summary>
    /// Форма добавления и редактирования заказа. При редактировании поля
    /// заполняются текущими значениями выбранного заказа.
    /// </summary>
    public partial class OrderEditForm : Form
    {
        private readonly Order _editingOrder;
        private readonly bool _isEdit;
        private int _existingOrderItemId;

        public OrderEditForm(Order order)
        {
            InitializeComponent();
            Icon = AppResources.GetAppIcon();

            _editingOrder = order;
            _isEdit = order != null;

            LoadLookups();

            // По умолчанию даты выключены (NULL допустимо в БД).
            dateTimeOrder.Checked = false;
            dateTimeDelivery.Checked = false;

            if (_isEdit)
            {
                Text = "Редактирование заказа";
                FillFromOrder(order);
            }
            else
            {
                Text = "Добавление заказа";
                dateTimeOrder.Checked = true;
            }
        }

        private void LoadLookups()
        {
            try
            {
                comboBoxArticle.DataSource = DatabaseHelper.GetProductArticles();
                comboBoxArticle.DisplayMember = "Value";
                comboBoxArticle.ValueMember = "Key";

                BindIntCombo(comboBoxStatus, DatabaseHelper.GetOrderStatuses());
                BindIntCombo(comboBoxPickup, DatabaseHelper.GetPickupPoints());
                BindIntCombo(comboBoxClient, DatabaseHelper.GetClients());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить справочники для заказа.\n\nПодробности: " + ex.Message,
                    "Ошибка базы данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static void BindIntCombo(ComboBox combo, Dictionary<int, string> source)
        {
            combo.DataSource = source.ToList();
            combo.DisplayMember = "Value";
            combo.ValueMember = "Key";
        }

        private void FillFromOrder(Order order)
        {
            comboBoxStatus.SelectedValue = order.StatusId;
            comboBoxPickup.SelectedValue = order.PickupPointId;
            comboBoxClient.SelectedValue = order.ClientId;
            textBoxReceipt.Text = order.ReceiptCode;

            if (order.OrderDate.HasValue)
            {
                dateTimeOrder.Value = order.OrderDate.Value;
                dateTimeOrder.Checked = true;
            }

            if (order.DeliveryDate.HasValue)
            {
                dateTimeDelivery.Value = order.DeliveryDate.Value;
                dateTimeDelivery.Checked = true;
            }

            // Загружаем первую позицию заказа в поля "артикул" и "количество".
            try
            {
                List<OrderItem> items = DatabaseHelper.GetOrderItems(order.OrderId);
                if (items.Count > 0)
                {
                    OrderItem first = items[0];
                    _existingOrderItemId = first.OrderItemId;
                    comboBoxArticle.SelectedValue = first.ProductArticle;
                    numericQuantity.Value = Math.Min(
                        numericQuantity.Maximum,
                        Math.Max(numericQuantity.Minimum, first.Quantity));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить позиции заказа.\n\nПодробности: " + ex.Message,
                    "Ошибка базы данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }

            try
            {
                var order = new Order
                {
                    StatusId = (int)comboBoxStatus.SelectedValue,
                    PickupPointId = (int)comboBoxPickup.SelectedValue,
                    ClientId = (int)comboBoxClient.SelectedValue,
                    ReceiptCode = string.IsNullOrWhiteSpace(textBoxReceipt.Text)
                        ? null
                        : textBoxReceipt.Text.Trim(),
                    OrderDate = dateTimeOrder.Checked ? dateTimeOrder.Value.Date : (DateTime?)null,
                    DeliveryDate = dateTimeDelivery.Checked ? dateTimeDelivery.Value.Date : (DateTime?)null
                };

                string article = (string)comboBoxArticle.SelectedValue;
                int quantity = (int)numericQuantity.Value;

                if (_isEdit)
                {
                    order.OrderId = _editingOrder.OrderId;
                }

                DatabaseHelper.SaveOrderWithItem(
                    order,
                    _isEdit,
                    _existingOrderItemId,
                    article,
                    quantity);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось сохранить заказ.\n\nПодробности: " + ex.Message,
                    "Ошибка базы данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (comboBoxArticle.SelectedValue == null)
            {
                ShowValidation("Выберите товар (артикул) для заказа.");
                return false;
            }

            if (comboBoxStatus.SelectedValue == null ||
                comboBoxPickup.SelectedValue == null ||
                comboBoxClient.SelectedValue == null)
            {
                ShowValidation("Заполните статус, пункт выдачи и клиента.");
                return false;
            }

            return true;
        }

        private void ShowValidation(string message)
        {
            MessageBox.Show(
                message,
                "Проверка данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
