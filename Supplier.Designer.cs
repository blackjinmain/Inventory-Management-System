namespace IMS
{
    partial class Supplier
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
            SuppliersListView = new ListView();
            SearchSupplier = new TextBox();
            button3 = new Button();
            AddProduct = new Button();
            DeleteButton = new Button();
            Search = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F);
            label1.Location = new Point(363, 23);
            label1.Name = "label1";
            label1.Size = new Size(173, 50);
            label1.TabIndex = 10;
            label1.Text = "Suppliers";
            // 
            // SuppliersListView
            // 
            SuppliersListView.Location = new Point(12, 224);
            SuppliersListView.Name = "SuppliersListView";
            SuppliersListView.Size = new Size(877, 433);
            SuppliersListView.TabIndex = 9;
            SuppliersListView.UseCompatibleStateImageBehavior = false;
            SuppliersListView.SelectedIndexChanged += SuppliersListView_SelectedIndexChanged;
            // 
            // SearchSupplier
            // 
            SearchSupplier.Font = new Font("Segoe UI", 12F);
            SearchSupplier.Location = new Point(12, 176);
            SearchSupplier.Name = "SearchSupplier";
            SearchSupplier.Size = new Size(877, 34);
            SearchSupplier.TabIndex = 8;
            SearchSupplier.TextChanged += SearchSupplier_TextChanged;
            // 
            // button3
            // 
            button3.Location = new Point(539, 107);
            button3.Name = "button3";
            button3.Size = new Size(124, 42);
            button3.TabIndex = 5;
            button3.Text = "Update";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // AddProduct
            // 
            AddProduct.Location = new Point(224, 107);
            AddProduct.Name = "AddProduct";
            AddProduct.Size = new Size(124, 42);
            AddProduct.TabIndex = 7;
            AddProduct.Text = "Add";
            AddProduct.UseVisualStyleBackColor = true;
            AddProduct.Click += AddProduct_Click;
            // 
            // DeleteButton
            // 
            DeleteButton.Location = new Point(381, 107);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(124, 42);
            DeleteButton.TabIndex = 7;
            DeleteButton.Text = "Delete";
            DeleteButton.UseVisualStyleBackColor = true;
            DeleteButton.Click += DeleteButton_Click;
            // 
            // Search
            // 
            Search.AutoSize = true;
            Search.Font = new Font("Segoe UI", 12F);
            Search.Location = new Point(12, 145);
            Search.Name = "Search";
            Search.Size = new Size(70, 28);
            Search.TabIndex = 11;
            Search.Text = "Search";
            // 
            // Supplier
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Lime;
            ClientSize = new Size(901, 669);
            Controls.Add(Search);
            Controls.Add(label1);
            Controls.Add(SuppliersListView);
            Controls.Add(SearchSupplier);
            Controls.Add(button3);
            Controls.Add(DeleteButton);
            Controls.Add(AddProduct);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Supplier";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Supplier";
            Load += Supplier_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListView SuppliersListView;
        private TextBox SearchSupplier;
        private Button button3;
        private Button AddProduct;
        private Button DeleteButton;
        private Label Search;
    }
}