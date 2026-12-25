namespace WindowsFormsApp1
{
    partial class Products
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.pick_Product = new System.Windows.Forms.PictureBox();
            this.lbl_NameProduct = new System.Windows.Forms.Label();
            this.lbl_manufacturer = new System.Windows.Forms.Label();
            this.lbl_supplier = new System.Windows.Forms.Label();
            this.lbl_count = new System.Windows.Forms.Label();
            this.lbl_price = new System.Windows.Forms.Label();
            this.lbl_discount = new System.Windows.Forms.Label();
            this.lbl_oldprice = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pick_Product)).BeginInit();
            this.SuspendLayout();
            // 
            // pick_Product
            // 
            this.pick_Product.Location = new System.Drawing.Point(13, 12);
            this.pick_Product.Name = "pick_Product";
            this.pick_Product.Size = new System.Drawing.Size(103, 96);
            this.pick_Product.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pick_Product.TabIndex = 0;
            this.pick_Product.TabStop = false;
            this.pick_Product.Click += new System.EventHandler(this.pick_Product_Click);
            // 
            // lbl_NameProduct
            // 
            this.lbl_NameProduct.AutoSize = true;
            this.lbl_NameProduct.Location = new System.Drawing.Point(141, 12);
            this.lbl_NameProduct.Name = "lbl_NameProduct";
            this.lbl_NameProduct.Size = new System.Drawing.Size(104, 28);
            this.lbl_NameProduct.TabIndex = 1;
            this.lbl_NameProduct.Text = "Название";
            this.lbl_NameProduct.Click += new System.EventHandler(this.pick_Product_Click);
            // 
            // lbl_manufacturer
            // 
            this.lbl_manufacturer.AutoSize = true;
            this.lbl_manufacturer.Font = new System.Drawing.Font("Calibri", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lbl_manufacturer.Location = new System.Drawing.Point(143, 40);
            this.lbl_manufacturer.Name = "lbl_manufacturer";
            this.lbl_manufacturer.Size = new System.Drawing.Size(61, 15);
            this.lbl_manufacturer.TabIndex = 2;
            this.lbl_manufacturer.Text = "Название";
            this.lbl_manufacturer.Click += new System.EventHandler(this.pick_Product_Click);
            // 
            // lbl_supplier
            // 
            this.lbl_supplier.AutoSize = true;
            this.lbl_supplier.Font = new System.Drawing.Font("Calibri", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lbl_supplier.Location = new System.Drawing.Point(143, 65);
            this.lbl_supplier.Name = "lbl_supplier";
            this.lbl_supplier.Size = new System.Drawing.Size(61, 15);
            this.lbl_supplier.TabIndex = 3;
            this.lbl_supplier.Text = "Название";
            this.lbl_supplier.Click += new System.EventHandler(this.pick_Product_Click);
            // 
            // lbl_count
            // 
            this.lbl_count.AutoSize = true;
            this.lbl_count.Font = new System.Drawing.Font("Calibri", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lbl_count.Location = new System.Drawing.Point(143, 93);
            this.lbl_count.Name = "lbl_count";
            this.lbl_count.Size = new System.Drawing.Size(61, 15);
            this.lbl_count.TabIndex = 4;
            this.lbl_count.Text = "Название";
            this.lbl_count.Click += new System.EventHandler(this.pick_Product_Click);
            // 
            // lbl_price
            // 
            this.lbl_price.AutoSize = true;
            this.lbl_price.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lbl_price.Location = new System.Drawing.Point(728, 40);
            this.lbl_price.Name = "lbl_price";
            this.lbl_price.Size = new System.Drawing.Size(86, 24);
            this.lbl_price.TabIndex = 5;
            this.lbl_price.Text = "1000 руб";
            this.lbl_price.Click += new System.EventHandler(this.pick_Product_Click);
            // 
            // lbl_discount
            // 
            this.lbl_discount.AutoSize = true;
            this.lbl_discount.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lbl_discount.Location = new System.Drawing.Point(820, 40);
            this.lbl_discount.Name = "lbl_discount";
            this.lbl_discount.Size = new System.Drawing.Size(86, 24);
            this.lbl_discount.TabIndex = 6;
            this.lbl_discount.Text = "1000 руб";
            this.lbl_discount.Click += new System.EventHandler(this.pick_Product_Click);
            // 
            // lbl_oldprice
            // 
            this.lbl_oldprice.AutoSize = true;
            this.lbl_oldprice.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lbl_oldprice.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lbl_oldprice.Location = new System.Drawing.Point(636, 40);
            this.lbl_oldprice.Name = "lbl_oldprice";
            this.lbl_oldprice.Size = new System.Drawing.Size(86, 24);
            this.lbl_oldprice.TabIndex = 7;
            this.lbl_oldprice.Text = "1000 руб";
            this.lbl_oldprice.Click += new System.EventHandler(this.pick_Product_Click);
            // 
            // Products
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.Controls.Add(this.lbl_oldprice);
            this.Controls.Add(this.lbl_discount);
            this.Controls.Add(this.lbl_price);
            this.Controls.Add(this.lbl_count);
            this.Controls.Add(this.lbl_supplier);
            this.Controls.Add(this.lbl_manufacturer);
            this.Controls.Add(this.lbl_NameProduct);
            this.Controls.Add(this.pick_Product);
            this.Font = new System.Drawing.Font("Calibri", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Products";
            this.Size = new System.Drawing.Size(928, 117);
            this.Click += new System.EventHandler(this.pick_Product_Click);
            ((System.ComponentModel.ISupportInitialize)(this.pick_Product)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pick_Product;
        private System.Windows.Forms.Label lbl_NameProduct;
        private System.Windows.Forms.Label lbl_manufacturer;
        private System.Windows.Forms.Label lbl_supplier;
        private System.Windows.Forms.Label lbl_count;
        private System.Windows.Forms.Label lbl_price;
        private System.Windows.Forms.Label lbl_discount;
        private System.Windows.Forms.Label lbl_oldprice;
    }
}
