namespace IMS
{
    partial class Purchases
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
            PurchaseListView = new ListView();
            SearchPurchases = new TextBox();
            DeleteButton = new Button();
            AddProduct = new Button();
            label2 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F);
            label1.Location = new Point(354, 20);
            label1.Name = "label1";
            label1.Size = new Size(185, 50);
            label1.TabIndex = 10;
            label1.Text = "Purchases";
            // 
            // PurchaseListView
            // 
            PurchaseListView.Location = new Point(12, 218);
            PurchaseListView.Name = "PurchaseListView";
            PurchaseListView.Size = new Size(877, 433);
            PurchaseListView.TabIndex = 9;
            PurchaseListView.UseCompatibleStateImageBehavior = false;
            PurchaseListView.SelectedIndexChanged += PurchaseListView_SelectedIndexChanged;
            // 
            // SearchPurchases
            // 
            SearchPurchases.Font = new Font("Segoe UI", 12F);
            SearchPurchases.Location = new Point(12, 175);
            SearchPurchases.Name = "SearchPurchases";
            SearchPurchases.Size = new Size(877, 34);
            SearchPurchases.TabIndex = 8;
            SearchPurchases.TextChanged += SearchPurchases_TextChanged;
            // 
            // DeleteButton
            // 
            DeleteButton.Location = new Point(457, 98);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(124, 42);
            DeleteButton.TabIndex = 6;
            DeleteButton.Text = "Delete";
            DeleteButton.UseVisualStyleBackColor = true;
            DeleteButton.Click += DeleteButton_Click;
            // 
            // AddProduct
            // 
            AddProduct.Location = new Point(298, 98);
            AddProduct.Name = "AddProduct";
            AddProduct.Size = new Size(124, 42);
            AddProduct.TabIndex = 7;
            AddProduct.Text = "Add";
            AddProduct.UseVisualStyleBackColor = true;
            AddProduct.Click += AddProduct_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 152);
            label2.Name = "label2";
            label2.Size = new Size(53, 20);
            label2.TabIndex = 11;
            label2.Text = "Search";
            // 
            // Purchases
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 128);
            ClientSize = new Size(901, 669);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(PurchaseListView);
            Controls.Add(SearchPurchases);
            Controls.Add(DeleteButton);
            Controls.Add(AddProduct);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Purchases";
            Text = "Purchases";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListView PurchaseListView;
        private TextBox SearchPurchases;
        private Button DeleteButton;
        private Button AddProduct;
        private Label label2;
    }
}