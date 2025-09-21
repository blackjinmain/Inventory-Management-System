namespace IMS
{
    partial class Addpurchases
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
            SupplierNameCB = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            label7 = new Label();
            label2 = new Label();
            AddProductButton = new Button();
            BillTB = new TextBox();
            QTYtb = new TextBox();
            label1 = new Label();
            ProductNameCB = new ComboBox();
            SupplierPricetb = new TextBox();
            label5 = new Label();
            SuspendLayout();
            // 
            // SupplierNameCB
            // 
            SupplierNameCB.FormattingEnabled = true;
            SupplierNameCB.Location = new Point(426, 190);
            SupplierNameCB.Name = "SupplierNameCB";
            SupplierNameCB.Size = new Size(194, 28);
            SupplierNameCB.TabIndex = 23;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(121, 314);
            label4.Name = "label4";
            label4.Size = new Size(93, 20);
            label4.TabIndex = 21;
            label4.Text = "Bill Amount";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(123, 239);
            label3.Name = "label3";
            label3.Size = new Size(96, 20);
            label3.TabIndex = 22;
            label3.Text = "Product QTY";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label7.Location = new Point(425, 162);
            label7.Name = "label7";
            label7.Size = new Size(112, 20);
            label7.TabIndex = 17;
            label7.Text = "Supplier Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(119, 162);
            label2.Name = "label2";
            label2.Size = new Size(110, 20);
            label2.TabIndex = 18;
            label2.Text = "Product Name";
            // 
            // AddProductButton
            // 
            AddProductButton.Font = new Font("Segoe UI", 15F);
            AddProductButton.Location = new Point(262, 433);
            AddProductButton.Name = "AddProductButton";
            AddProductButton.Size = new Size(198, 52);
            AddProductButton.TabIndex = 16;
            AddProductButton.Text = "ADD";
            AddProductButton.UseVisualStyleBackColor = true;
            AddProductButton.Click += AddProductButton_Click;
            // 
            // BillTB
            // 
            BillTB.Location = new Point(121, 337);
            BillTB.Name = "BillTB";
            BillTB.ReadOnly = true;
            BillTB.Size = new Size(194, 27);
            BillTB.TabIndex = 11;
            BillTB.TextChanged += RetailPricetb_TextChanged;
            // 
            // QTYtb
            // 
            QTYtb.Location = new Point(121, 265);
            QTYtb.Name = "QTYtb";
            QTYtb.Size = new Size(194, 27);
            QTYtb.TabIndex = 12;
            QTYtb.TextChanged += QTYtb_TextChanged;
            QTYtb.KeyPress += QTYtb_KeyPress;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F);
            label1.Location = new Point(249, 65);
            label1.Name = "label1";
            label1.Size = new Size(247, 50);
            label1.TabIndex = 10;
            label1.Text = "Add Purchase";
            // 
            // ProductNameCB
            // 
            ProductNameCB.FormattingEnabled = true;
            ProductNameCB.Location = new Point(119, 190);
            ProductNameCB.Name = "ProductNameCB";
            ProductNameCB.Size = new Size(194, 28);
            ProductNameCB.TabIndex = 23;
            ProductNameCB.SelectedIndexChanged += ProductNameCB_SelectedIndexChanged;
            // 
            // SupplierPricetb
            // 
            SupplierPricetb.Location = new Point(431, 265);
            SupplierPricetb.Name = "SupplierPricetb";
            SupplierPricetb.ReadOnly = true;
            SupplierPricetb.Size = new Size(194, 27);
            SupplierPricetb.TabIndex = 14;
            SupplierPricetb.TextChanged += SupplierPricetb_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(431, 240);
            label5.Name = "label5";
            label5.Size = new Size(104, 20);
            label5.TabIndex = 20;
            label5.Text = "Supplier Price";
            // 
            // Addpurchases
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(743, 546);
            Controls.Add(ProductNameCB);
            Controls.Add(SupplierNameCB);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label7);
            Controls.Add(label2);
            Controls.Add(AddProductButton);
            Controls.Add(BillTB);
            Controls.Add(QTYtb);
            Controls.Add(SupplierPricetb);
            Controls.Add(label1);
            Name = "Addpurchases";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Addpurchases";
            Load += Addpurchases_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox SupplierNameCB;
        private Label label4;
        private Label label3;
        private Label label7;
        private Label label2;
        private Button AddProductButton;
        private TextBox BillTB;
        private TextBox QTYtb;
        private Label label1;
        private ComboBox ProductNameCB;
        private TextBox SupplierPricetb;
        private Label label5;
    }
}