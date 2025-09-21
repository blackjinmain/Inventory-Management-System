namespace IMS
{
    partial class AddSales
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label4 = new Label();
            label3 = new Label();
            label7 = new Label();
            label2 = new Label();
            SaleButton = new Button();
            PriceTextBox = new TextBox();
            QTYtb = new TextBox();
            label1 = new Label();
            ProductsComboBox = new ComboBox();
            TotalPrice = new TextBox();
            label5 = new Label();
            CategoryTextBox = new TextBox();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(428, 241);
            label4.Name = "label4";
            label4.Size = new Size(43, 20);
            label4.TabIndex = 21;
            label4.Text = "Price";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(122, 241);
            label3.Name = "label3";
            label3.Size = new Size(96, 20);
            label3.TabIndex = 22;
            label3.Text = "Product QTY";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label7.Location = new Point(428, 160);
            label7.Name = "label7";
            label7.Size = new Size(73, 20);
            label7.TabIndex = 17;
            label7.Text = "Category";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(122, 160);
            label2.Name = "label2";
            label2.Size = new Size(110, 20);
            label2.TabIndex = 18;
            label2.Text = "Product Name";
            // 
            // SaleButton
            // 
            SaleButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SaleButton.Location = new Point(265, 431);
            SaleButton.Name = "SaleButton";
            SaleButton.Size = new Size(198, 52);
            SaleButton.TabIndex = 16;
            SaleButton.Text = "Sale";
            SaleButton.UseVisualStyleBackColor = true;
            SaleButton.Click += SaleButton_Click;
            // 
            // PriceTextBox
            // 
            PriceTextBox.Location = new Point(428, 264);
            PriceTextBox.Name = "PriceTextBox";
            PriceTextBox.Size = new Size(194, 27);
            PriceTextBox.TabIndex = 11;
            PriceTextBox.TextChanged += PriceTextBox_TextChanged;
            // 
            // QTYtb
            // 
            QTYtb.Location = new Point(119, 264);
            QTYtb.Name = "QTYtb";
            QTYtb.Size = new Size(194, 27);
            QTYtb.TabIndex = 12;
            QTYtb.TextChanged += QTYtb_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F);
            label1.Location = new Point(265, 63);
            label1.Name = "label1";
            label1.Size = new Size(183, 50);
            label1.TabIndex = 10;
            label1.Text = "Add Sales";
            // 
            // ProductsComboBox
            // 
            ProductsComboBox.FormattingEnabled = true;
            ProductsComboBox.Location = new Point(122, 188);
            ProductsComboBox.Name = "ProductsComboBox";
            ProductsComboBox.Size = new Size(194, 28);
            ProductsComboBox.TabIndex = 23;
            ProductsComboBox.SelectedIndexChanged += ProductsComboBox_SelectedIndexChanged;
            // 
            // TotalPrice
            // 
            TotalPrice.Location = new Point(122, 345);
            TotalPrice.Name = "TotalPrice";
            TotalPrice.Size = new Size(194, 27);
            TotalPrice.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(122, 322);
            label5.Name = "label5";
            label5.Size = new Size(82, 20);
            label5.TabIndex = 21;
            label5.Text = "Total Price";
            // 
            // CategoryTextBox
            // 
            CategoryTextBox.Location = new Point(428, 189);
            CategoryTextBox.Name = "CategoryTextBox";
            CategoryTextBox.Size = new Size(194, 27);
            CategoryTextBox.TabIndex = 11;
            // 
            // AddSales
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OrangeRed;
            ClientSize = new Size(743, 546);
            Controls.Add(ProductsComboBox);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label7);
            Controls.Add(label2);
            Controls.Add(TotalPrice);
            Controls.Add(SaleButton);
            Controls.Add(CategoryTextBox);
            Controls.Add(PriceTextBox);
            Controls.Add(QTYtb);
            Controls.Add(label1);
            Name = "AddSales";
            Text = "AddSales";
            Load += AddSales_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label4;
        private Label label3;
        private Label label7;
        private Label label2;
        private Button SaleButton;
        private TextBox PriceTextBox;
        private TextBox QTYtb;
        private Label label1;
        private ComboBox ProductsComboBox;
        private TextBox TotalPrice;
        private Label label5;
        private TextBox CategoryTextBox;
    }
}