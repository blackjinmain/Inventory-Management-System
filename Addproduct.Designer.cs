namespace IMS
{
    partial class Addproduct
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
            label1 = new Label();
            ProductNametb = new TextBox();
            QTYtb = new TextBox();
            SupplierPricetb = new TextBox();
            MinimumQtytb = new TextBox();
            RetailPricetb = new TextBox();
            AddProductButton = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            CategoryCB = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F);
            label1.Location = new Point(247, 63);
            label1.Name = "label1";
            label1.Size = new Size(245, 50);
            label1.TabIndex = 4;
            label1.Text = "Add Products";
            // 
            // ProductNametb
            // 
            ProductNametb.Location = new Point(114, 188);
            ProductNametb.Name = "ProductNametb";
            ProductNametb.Size = new Size(194, 27);
            ProductNametb.TabIndex = 5;
            ProductNametb.TextChanged += ProductNametb_TextChanged;
            // 
            // QTYtb
            // 
            QTYtb.Location = new Point(114, 264);
            QTYtb.Name = "QTYtb";
            QTYtb.Size = new Size(194, 27);
            QTYtb.TabIndex = 5;
            QTYtb.TextChanged += textBox3_TextChanged;
            QTYtb.KeyDown += QTYtb_KeyDown;
            // 
            // SupplierPricetb
            // 
            SupplierPricetb.Location = new Point(424, 264);
            SupplierPricetb.Name = "SupplierPricetb";
            SupplierPricetb.Size = new Size(194, 27);
            SupplierPricetb.TabIndex = 5;
            // 
            // MinimumQtytb
            // 
            MinimumQtytb.Location = new Point(424, 336);
            MinimumQtytb.Name = "MinimumQtytb";
            MinimumQtytb.Size = new Size(194, 27);
            MinimumQtytb.TabIndex = 5;
            // 
            // RetailPricetb
            // 
            RetailPricetb.Location = new Point(114, 336);
            RetailPricetb.Name = "RetailPricetb";
            RetailPricetb.Size = new Size(194, 27);
            RetailPricetb.TabIndex = 5;
            RetailPricetb.TextChanged += textBox3_TextChanged;
            // 
            // AddProductButton
            // 
            AddProductButton.Font = new Font("Segoe UI", 15F);
            AddProductButton.Location = new Point(260, 431);
            AddProductButton.Name = "AddProductButton";
            AddProductButton.Size = new Size(198, 52);
            AddProductButton.TabIndex = 6;
            AddProductButton.Text = "ADD";
            AddProductButton.UseVisualStyleBackColor = true;
            AddProductButton.Click += AddProductButton_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(117, 160);
            label2.Name = "label2";
            label2.Size = new Size(110, 20);
            label2.TabIndex = 7;
            label2.Text = "Product Name";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(117, 241);
            label3.Name = "label3";
            label3.Size = new Size(96, 20);
            label3.TabIndex = 8;
            label3.Text = "Product QTY";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(114, 313);
            label4.Name = "label4";
            label4.Size = new Size(87, 20);
            label4.TabIndex = 8;
            label4.Text = "Retail Price";
            label4.Click += label3_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(424, 241);
            label5.Name = "label5";
            label5.Size = new Size(104, 20);
            label5.TabIndex = 8;
            label5.Text = "Supplier Price";
            label5.Click += label3_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.Location = new Point(424, 313);
            label6.Name = "label6";
            label6.Size = new Size(65, 20);
            label6.TabIndex = 8;
            label6.Text = "Min Qty";
            label6.Click += label3_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label7.Location = new Point(423, 160);
            label7.Name = "label7";
            label7.Size = new Size(73, 20);
            label7.TabIndex = 7;
            label7.Text = "Category";
            label7.Click += label2_Click;
            // 
            // CategoryCB
            // 
            CategoryCB.FormattingEnabled = true;
            CategoryCB.Location = new Point(424, 188);
            CategoryCB.Name = "CategoryCB";
            CategoryCB.Size = new Size(194, 28);
            CategoryCB.TabIndex = 9;
            // 
            // Addproduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.GreenYellow;
            ClientSize = new Size(743, 546);
            Controls.Add(CategoryCB);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label7);
            Controls.Add(label2);
            Controls.Add(AddProductButton);
            Controls.Add(RetailPricetb);
            Controls.Add(QTYtb);
            Controls.Add(MinimumQtytb);
            Controls.Add(SupplierPricetb);
            Controls.Add(ProductNametb);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Addproduct";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Addproduct";
            Load += Addproduct_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox ProductNametb;
        private TextBox QTYtb;
        private TextBox SupplierPricetb;
        private TextBox MinimumQtytb;
        private TextBox RetailPricetb;
        private Button AddProductButton;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private ComboBox CategoryCB;
    }
}