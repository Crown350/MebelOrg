namespace MebelOrg.Forms
{
    partial class ProductEditForm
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
            this.textBoxArticle = new System.Windows.Forms.TextBox();
            this.labelName = new System.Windows.Forms.Label();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.labelCategory = new System.Windows.Forms.Label();
            this.comboBoxCategory = new System.Windows.Forms.ComboBox();
            this.labelDescription = new System.Windows.Forms.Label();
            this.textBoxDescription = new System.Windows.Forms.TextBox();
            this.labelManufacturer = new System.Windows.Forms.Label();
            this.comboBoxManufacturer = new System.Windows.Forms.ComboBox();
            this.labelSupplier = new System.Windows.Forms.Label();
            this.comboBoxSupplier = new System.Windows.Forms.ComboBox();
            this.labelPrice = new System.Windows.Forms.Label();
            this.numericPrice = new System.Windows.Forms.NumericUpDown();
            this.labelUnit = new System.Windows.Forms.Label();
            this.comboBoxUnit = new System.Windows.Forms.ComboBox();
            this.labelStock = new System.Windows.Forms.Label();
            this.numericStock = new System.Windows.Forms.NumericUpDown();
            this.labelDiscount = new System.Windows.Forms.Label();
            this.numericDiscount = new System.Windows.Forms.NumericUpDown();
            this.pictureBoxProduct = new System.Windows.Forms.PictureBox();
            this.buttonChooseImage = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericDiscount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProduct)).BeginInit();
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
            // textBoxArticle
            //
            this.textBoxArticle.Location = new System.Drawing.Point(160, 20);
            this.textBoxArticle.MaxLength = 20;
            this.textBoxArticle.Name = "textBoxArticle";
            this.textBoxArticle.Size = new System.Drawing.Size(220, 22);
            this.textBoxArticle.TabIndex = 0;
            //
            // labelName
            //
            this.labelName.AutoSize = true;
            this.labelName.Location = new System.Drawing.Point(20, 58);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(96, 17);
            this.labelName.Text = "Наименование";
            //
            // textBoxName
            //
            this.textBoxName.Location = new System.Drawing.Point(160, 55);
            this.textBoxName.MaxLength = 500;
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(380, 22);
            this.textBoxName.TabIndex = 1;
            //
            // labelCategory
            //
            this.labelCategory.AutoSize = true;
            this.labelCategory.Location = new System.Drawing.Point(20, 93);
            this.labelCategory.Name = "labelCategory";
            this.labelCategory.Size = new System.Drawing.Size(76, 17);
            this.labelCategory.Text = "Категория";
            //
            // comboBoxCategory
            //
            this.comboBoxCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxCategory.Location = new System.Drawing.Point(160, 90);
            this.comboBoxCategory.Name = "comboBoxCategory";
            this.comboBoxCategory.Size = new System.Drawing.Size(220, 24);
            this.comboBoxCategory.TabIndex = 2;
            //
            // labelDescription
            //
            this.labelDescription.AutoSize = true;
            this.labelDescription.Location = new System.Drawing.Point(20, 128);
            this.labelDescription.Name = "labelDescription";
            this.labelDescription.Size = new System.Drawing.Size(70, 17);
            this.labelDescription.Text = "Описание";
            //
            // textBoxDescription
            //
            this.textBoxDescription.Location = new System.Drawing.Point(160, 125);
            this.textBoxDescription.Multiline = true;
            this.textBoxDescription.Name = "textBoxDescription";
            this.textBoxDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxDescription.Size = new System.Drawing.Size(380, 80);
            this.textBoxDescription.TabIndex = 3;
            //
            // labelManufacturer
            //
            this.labelManufacturer.AutoSize = true;
            this.labelManufacturer.Location = new System.Drawing.Point(20, 223);
            this.labelManufacturer.Name = "labelManufacturer";
            this.labelManufacturer.Size = new System.Drawing.Size(104, 17);
            this.labelManufacturer.Text = "Производитель";
            //
            // comboBoxManufacturer
            //
            this.comboBoxManufacturer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxManufacturer.Location = new System.Drawing.Point(160, 220);
            this.comboBoxManufacturer.Name = "comboBoxManufacturer";
            this.comboBoxManufacturer.Size = new System.Drawing.Size(220, 24);
            this.comboBoxManufacturer.TabIndex = 4;
            //
            // labelSupplier
            //
            this.labelSupplier.AutoSize = true;
            this.labelSupplier.Location = new System.Drawing.Point(20, 258);
            this.labelSupplier.Name = "labelSupplier";
            this.labelSupplier.Size = new System.Drawing.Size(78, 17);
            this.labelSupplier.Text = "Поставщик";
            //
            // comboBoxSupplier
            //
            this.comboBoxSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSupplier.Location = new System.Drawing.Point(160, 255);
            this.comboBoxSupplier.Name = "comboBoxSupplier";
            this.comboBoxSupplier.Size = new System.Drawing.Size(220, 24);
            this.comboBoxSupplier.TabIndex = 5;
            //
            // labelPrice
            //
            this.labelPrice.AutoSize = true;
            this.labelPrice.Location = new System.Drawing.Point(20, 293);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Size = new System.Drawing.Size(38, 17);
            this.labelPrice.Text = "Цена";
            //
            // numericPrice
            //
            this.numericPrice.DecimalPlaces = 2;
            this.numericPrice.Location = new System.Drawing.Point(160, 290);
            this.numericPrice.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            this.numericPrice.Name = "numericPrice";
            this.numericPrice.Size = new System.Drawing.Size(150, 22);
            this.numericPrice.TabIndex = 6;
            //
            // labelUnit
            //
            this.labelUnit.AutoSize = true;
            this.labelUnit.Location = new System.Drawing.Point(20, 328);
            this.labelUnit.Name = "labelUnit";
            this.labelUnit.Size = new System.Drawing.Size(116, 17);
            this.labelUnit.Text = "Единица изм.";
            //
            // comboBoxUnit
            //
            this.comboBoxUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxUnit.Location = new System.Drawing.Point(160, 325);
            this.comboBoxUnit.Name = "comboBoxUnit";
            this.comboBoxUnit.Size = new System.Drawing.Size(150, 24);
            this.comboBoxUnit.TabIndex = 7;
            //
            // labelStock
            //
            this.labelStock.AutoSize = true;
            this.labelStock.Location = new System.Drawing.Point(20, 363);
            this.labelStock.Name = "labelStock";
            this.labelStock.Size = new System.Drawing.Size(112, 17);
            this.labelStock.Text = "Кол-во на складе";
            //
            // numericStock
            //
            this.numericStock.Location = new System.Drawing.Point(160, 360);
            this.numericStock.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numericStock.Name = "numericStock";
            this.numericStock.Size = new System.Drawing.Size(150, 22);
            this.numericStock.TabIndex = 8;
            //
            // labelDiscount
            //
            this.labelDiscount.AutoSize = true;
            this.labelDiscount.Location = new System.Drawing.Point(20, 398);
            this.labelDiscount.Name = "labelDiscount";
            this.labelDiscount.Size = new System.Drawing.Size(60, 17);
            this.labelDiscount.Text = "Скидка %";
            //
            // numericDiscount
            //
            this.numericDiscount.DecimalPlaces = 2;
            this.numericDiscount.Location = new System.Drawing.Point(160, 395);
            this.numericDiscount.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numericDiscount.Name = "numericDiscount";
            this.numericDiscount.Size = new System.Drawing.Size(150, 22);
            this.numericDiscount.TabIndex = 9;
            //
            // pictureBoxProduct
            //
            this.pictureBoxProduct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxProduct.Location = new System.Drawing.Point(560, 90);
            this.pictureBoxProduct.Name = "pictureBoxProduct";
            this.pictureBoxProduct.Size = new System.Drawing.Size(300, 200);
            this.pictureBoxProduct.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxProduct.TabStop = false;
            //
            // buttonChooseImage
            //
            this.buttonChooseImage.Location = new System.Drawing.Point(560, 300);
            this.buttonChooseImage.Name = "buttonChooseImage";
            this.buttonChooseImage.Size = new System.Drawing.Size(300, 30);
            this.buttonChooseImage.TabIndex = 10;
            this.buttonChooseImage.Text = "Выбрать изображение...";
            this.buttonChooseImage.UseVisualStyleBackColor = true;
            this.buttonChooseImage.Click += new System.EventHandler(this.buttonChooseImage_Click);
            //
            // buttonSave
            //
            this.buttonSave.Location = new System.Drawing.Point(160, 440);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(150, 35);
            this.buttonSave.TabIndex = 11;
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            //
            // buttonBack
            //
            this.buttonBack.Location = new System.Drawing.Point(330, 440);
            this.buttonBack.Name = "buttonBack";
            this.buttonBack.Size = new System.Drawing.Size(150, 35);
            this.buttonBack.TabIndex = 12;
            this.buttonBack.Text = "Назад";
            this.buttonBack.UseVisualStyleBackColor = true;
            this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click);
            //
            // ProductEditForm
            //
            this.AcceptButton = this.buttonSave;
            this.CancelButton = this.buttonBack;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(890, 500);
            this.Controls.Add(this.buttonBack);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonChooseImage);
            this.Controls.Add(this.pictureBoxProduct);
            this.Controls.Add(this.numericDiscount);
            this.Controls.Add(this.labelDiscount);
            this.Controls.Add(this.numericStock);
            this.Controls.Add(this.labelStock);
            this.Controls.Add(this.comboBoxUnit);
            this.Controls.Add(this.labelUnit);
            this.Controls.Add(this.numericPrice);
            this.Controls.Add(this.labelPrice);
            this.Controls.Add(this.comboBoxSupplier);
            this.Controls.Add(this.labelSupplier);
            this.Controls.Add(this.comboBoxManufacturer);
            this.Controls.Add(this.labelManufacturer);
            this.Controls.Add(this.textBoxDescription);
            this.Controls.Add(this.labelDescription);
            this.Controls.Add(this.comboBoxCategory);
            this.Controls.Add(this.labelCategory);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.labelName);
            this.Controls.Add(this.textBoxArticle);
            this.Controls.Add(this.labelArticle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ProductEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Товар";
            ((System.ComponentModel.ISupportInitialize)(this.numericPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericDiscount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProduct)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label labelArticle;
        private System.Windows.Forms.TextBox textBoxArticle;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label labelCategory;
        private System.Windows.Forms.ComboBox comboBoxCategory;
        private System.Windows.Forms.Label labelDescription;
        private System.Windows.Forms.TextBox textBoxDescription;
        private System.Windows.Forms.Label labelManufacturer;
        private System.Windows.Forms.ComboBox comboBoxManufacturer;
        private System.Windows.Forms.Label labelSupplier;
        private System.Windows.Forms.ComboBox comboBoxSupplier;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.NumericUpDown numericPrice;
        private System.Windows.Forms.Label labelUnit;
        private System.Windows.Forms.ComboBox comboBoxUnit;
        private System.Windows.Forms.Label labelStock;
        private System.Windows.Forms.NumericUpDown numericStock;
        private System.Windows.Forms.Label labelDiscount;
        private System.Windows.Forms.NumericUpDown numericDiscount;
        private System.Windows.Forms.PictureBox pictureBoxProduct;
        private System.Windows.Forms.Button buttonChooseImage;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonBack;
    }
}
