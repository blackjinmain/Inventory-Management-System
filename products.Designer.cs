namespace IMS
{
    partial class products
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
            AddProduct = new Button();
            DeleteButton = new Button();
            UpdateProduct = new Button();
            SearchProductsTB = new TextBox();
            ProductsListView = new ListView();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // AddProduct
            // 
            AddProduct.Location = new Point(222, 96);
            AddProduct.Name = "AddProduct";
            AddProduct.Size = new Size(124, 42);
            AddProduct.TabIndex = 0;
            AddProduct.Text = "Add";
            AddProduct.UseVisualStyleBackColor = true;
            AddProduct.Click += AddProduct_Click;
            // 
            // DeleteButton
            // 
            DeleteButton.Location = new Point(381, 96);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(124, 42);
            DeleteButton.TabIndex = 0;
            DeleteButton.Text = "Delete";
            DeleteButton.UseVisualStyleBackColor = true;
            DeleteButton.Click += DeleteButton_Click;
            // 
            // UpdateProduct
            // 
            UpdateProduct.Location = new Point(537, 96);
            UpdateProduct.Name = "UpdateProduct";
            UpdateProduct.Size = new Size(124, 42);
            UpdateProduct.TabIndex = 0;
            UpdateProduct.Text = "Update";
            UpdateProduct.UseVisualStyleBackColor = true;
            UpdateProduct.Click += button3_Click;
            // 
            // SearchProductsTB
            // 
            SearchProductsTB.Font = new Font("Segoe UI", 14F);
            SearchProductsTB.Location = new Point(12, 175);
            SearchProductsTB.Name = "SearchProductsTB";
            SearchProductsTB.Size = new Size(877, 39);
            SearchProductsTB.TabIndex = 1;
            SearchProductsTB.TextChanged += SearchProductsTB_TextChanged;
            // 
            // ProductsListView
            // 
            ProductsListView.Location = new Point(12, 224);
            ProductsListView.Name = "ProductsListView";
            ProductsListView.Size = new Size(877, 433);
            ProductsListView.TabIndex = 2;
            ProductsListView.UseCompatibleStateImageBehavior = false;
            ProductsListView.SelectedIndexChanged += ProductsListView_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F);
            label1.Location = new Point(363, 23);
            label1.Name = "label1";
            label1.Size = new Size(167, 50);
            label1.TabIndex = 3;
            label1.Text = "Products";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(12, 143);
            label2.Name = "label2";
            label2.Size = new Size(70, 28);
            label2.TabIndex = 4;
            label2.Text = "Search";
            // 
            // products
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Aqua;
            ClientSize = new Size(901, 669);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(ProductsListView);
            Controls.Add(SearchProductsTB);
            Controls.Add(UpdateProduct);
            Controls.Add(DeleteButton);
            Controls.Add(AddProduct);
            FormBorderStyle = FormBorderStyle.None;
            Name = "products";
            Text = "products";
            Load += products_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button AddProduct;
        private Button DeleteButton;
        private Button UpdateProduct;
        private TextBox SearchProductsTB;
        private ListView ProductsListView;
        private Label label1;
        private Label label2;
    }
}