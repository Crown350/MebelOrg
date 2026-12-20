namespace MebelOrg.Forms
{
    partial class OrderEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelArticle = new System.Windows.Forms.Label();
            this.comboBoxArticle = new System.Windows.Forms.ComboBox();
            this.labelQuantity = new System.Windows.Forms.Label();
            this.numericQuantity = new System.Windows.Forms.NumericUpDown();
            this.labelStatus = new System.Windows.Forms.Label();
            this.comboBoxStatus = new System.Windows.Forms.ComboBox();
            this.labelPickup = new System.Windows.Forms.Label();
            this.comboBoxPickup = new System.Windows.Forms.ComboBox();
            this.labelClient = new System.Windows.Forms.Label();
            this.comboBoxClient = new System.Windows.Forms.ComboBox();
            this.labelOrderDate = new System.Windows.Forms.Label();
            this.dateTimeOrder = new System.Windows.Forms.DateTimePicker();
            this.labelDeliveryDate = new System.Windows.Forms.Label();
            this.dateTimeDelivery = new System.Windows.Forms.DateTimePicker();
            this.labelReceipt = new System.Windows.Forms.Label();
            this.textBoxReceipt = new System.Windows.Forms.TextBox();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericQuantity)).BeginInit();
            this.SuspendLayout();
            //
            // labelArticle
            //
            this.labelArticle.AutoSize = true;
            this.labelArticle.Location = new System.Drawing.Point(20, 23);
            this.labelArticle.Name = "labelArticle";
            this.labelArticle.Size = new System.Drawing.Size(62, 17);
            this.labelArticle.Text = "Артикул";
            //
            // comboBoxArticle
            //
            this.comboBoxArticle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxArticle.Location = new System.Drawing.Point(160, 20);
            this.comboBoxArticle.Name = "comboBoxArticle";
            this.comboBoxArticle.Size = new System.Drawing.Size(320, 24);
            this.comboBoxArticle.TabIndex = 0;
            //
            // labelQuantity
            //
            this.labelQuantity.AutoSize = true;
            this.labelQuantity.Location = new System.Drawing.Point(20, 58);
            this.labelQuantity.Name = "labelQuantity";
            this.labelQuantity.Size = new System.Drawing.Size(74, 17);
            this.labelQuantity.Text = "Количество";
            //
            // numericQuantity
            //
            this.numericQuantity.Location = new System.Drawing.Point(160, 55);
            this.numericQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numericQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numericQuantity.Name = "numericQuantity";
            this.numericQuantity.Size = new System.Drawing.Size(150, 22);
            this.numericQuantity.TabIndex = 1;
            this.numericQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // labelStatus
            //
            this.labelStatus.AutoSize = true;
            this.labelStatus.Location = new System.Drawing.Point(20, 93);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(53, 17);
            this.labelStatus.Text = "Статус";
            //
            // comboBoxStatus
            //
            this.comboBoxStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxStatus.Location = new System.Drawing.Point(160, 90);
            this.comboBoxStatus.Name = "comboBoxStatus";
            this.comboBoxStatus.Size = new System.Drawing.Size(220, 24);
            this.comboBoxStatus.TabIndex = 2;
            //
            // labelPickup
            //
            this.labelPickup.AutoSize = true;
            this.labelPickup.Location = new System.Drawing.Point(20, 128);
            this.labelPickup.Name = "labelPickup";
            this.labelPickup.Size = new System.Drawing.Size(94, 17);
            this.labelPickup.Text = "Пункт выдачи";
            //
            // comboBoxPickup
            //
            this.comboBoxPickup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxPickup.Location = new System.Drawing.Point(160, 125);
            this.comboBoxPickup.Name = "comboBoxPickup";
            this.comboBoxPickup.Size = new System.Drawing.Size(420, 24);
            this.comboBoxPickup.TabIndex = 3;
            //
            // labelClient
            //
            this.labelClient.AutoSize = true;
            this.labelClient.Location = new System.Drawing.Point(20, 163);
            this.labelClient.Name = "labelClient";
            this.labelClient.Size = new System.Drawing.Size(52, 17);
            this.labelClient.Text = "Клиент";
            //
            // comboBoxClient
            //
            this.comboBoxClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxClient.Location = new System.Drawing.Point(160, 160);
            this.comboBoxClient.Name = "comboBoxClient";
            this.comboBoxClient.Size = new System.Drawing.Size(320, 24);
            this.comboBoxClient.TabIndex = 4;
            //
            // labelOrderDate
            //
            this.labelOrderDate.AutoSize = true;
            this.labelOrderDate.Location = new System.Drawing.Point(20, 198);
            this.labelOrderDate.Name = "labelOrderDate";
            this.labelOrderDate.Size = new System.Drawing.Size(86, 17);
            this.labelOrderDate.Text = "Дата заказа";
            //
            // dateTimeOrder
            //
            this.dateTimeOrder.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimeOrder.Location = new System.Drawing.Point(160, 195);
            this.dateTimeOrder.Name = "dateTimeOrder";
            this.dateTimeOrder.ShowCheckBox = true;
            this.dateTimeOrder.Size = new System.Drawing.Size(200, 22);
            this.dateTimeOrder.TabIndex = 5;
            //
            // labelDeliveryDate
            //
            this.labelDeliveryDate.AutoSize = true;
            this.labelDeliveryDate.Location = new System.Drawing.Point(20, 233);
            this.labelDeliveryDate.Name = "labelDeliveryDate";
            this.labelDeliveryDate.Size = new System.Drawing.Size(86, 17);
            this.labelDeliveryDate.Text = "Дата выдачи";
            //
            // dateTimeDelivery
            //
            this.dateTimeDelivery.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimeDelivery.Location = new System.Drawing.Point(160, 230);
            this.dateTimeDelivery.Name = "dateTimeDelivery";
            this.dateTimeDelivery.ShowCheckBox = true;
            this.dateTimeDelivery.Size = new System.Drawing.Size(200, 22);
            this.dateTimeDelivery.TabIndex = 6;
            //
            // labelReceipt
            //
            this.labelReceipt.AutoSize = true;
            this.labelReceipt.Location = new System.Drawing.Point(20, 268);
            this.labelReceipt.Name = "labelReceipt";
            this.labelReceipt.Size = new System.Drawing.Size(110, 17);
            this.labelReceipt.Text = "Код получения";
            //
            // textBoxReceipt
            //
            this.textBoxReceipt.Location = new System.Drawing.Point(160, 265);
            this.textBoxReceipt.MaxLength = 20;
            this.textBoxReceipt.Name = "textBoxReceipt";
            this.textBoxReceipt.Size = new System.Drawing.Size(200, 22);
            this.textBoxReceipt.TabIndex = 7;
            //
            // buttonSave
            //
            this.buttonSave.Location = new System.Drawing.Point(160, 320);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(150, 35);
            this.buttonSave.TabIndex = 8;
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            //
            // buttonBack
            //
            this.buttonBack.Location = new System.Drawing.Point(330, 320);
            this.buttonBack.Name = "buttonBack";
            this.buttonBack.Size = new System.Drawing.Size(150, 35);
            this.buttonBack.TabIndex = 9;
            this.buttonBack.Text = "Назад";
            this.buttonBack.UseVisualStyleBackColor = true;
            this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click);
            //
            // OrderEditForm
            //
            this.AcceptButton = this.buttonSave;
            this.CancelButton = this.buttonBack;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(610, 380);
            this.Controls.Add(this.buttonBack);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.textBoxReceipt);
            this.Controls.Add(this.labelReceipt);
            this.Controls.Add(this.dateTimeDelivery);
            this.Controls.Add(this.labelDeliveryDate);
            this.Controls.Add(this.dateTimeOrder);
            this.Controls.Add(this.labelOrderDate);
            this.Controls.Add(this.comboBoxClient);
            this.Controls.Add(this.labelClient);
            this.Controls.Add(this.comboBoxPickup);
            this.Controls.Add(this.labelPickup);
            this.Controls.Add(this.comboBoxStatus);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.numericQuantity);
            this.Controls.Add(this.labelQuantity);
            this.Controls.Add(this.comboBoxArticle);
            this.Controls.Add(this.labelArticle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OrderEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Заказ";
            ((System.ComponentModel.ISupportInitialize)(this.numericQuantity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label labelArticle;
        private System.Windows.Forms.ComboBox comboBoxArticle;
        private System.Windows.Forms.Label labelQuantity;
        private System.Windows.Forms.NumericUpDown numericQuantity;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.ComboBox comboBoxStatus;
        private System.Windows.Forms.Label labelPickup;
        private System.Windows.Forms.ComboBox comboBoxPickup;
        private System.Windows.Forms.Label labelClient;
        private System.Windows.Forms.ComboBox comboBoxClient;
        private System.Windows.Forms.Label labelOrderDate;
        private System.Windows.Forms.DateTimePicker dateTimeOrder;
        private System.Windows.Forms.Label labelDeliveryDate;
        private System.Windows.Forms.DateTimePicker dateTimeDelivery;
        private System.Windows.Forms.Label labelReceipt;
        private System.Windows.Forms.TextBox textBoxReceipt;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonBack;
    }
}
