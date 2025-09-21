namespace IMS
{
    partial class Categories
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
            CategoriesListView = new ListView();
            SearchCategories = new TextBox();
            DeleteCategoriesButton = new Button();
            AddProduct = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F);
            label1.ForeColor = SystemColors.WindowText;
            label1.Location = new Point(338, 19);
            label1.Name = "label1";
            label1.Size = new Size(197, 50);
            label1.TabIndex = 24;
            label1.Text = "Categories";
            // 
            // CategoriesListView
            // 
            CategoriesListView.Location = new Point(12, 217);
            CategoriesListView.Name = "CategoriesListView";
            CategoriesListView.Size = new Size(877, 433);
            CategoriesListView.TabIndex = 23;
            CategoriesListView.UseCompatibleStateImageBehavior = false;
            // 
            // SearchCategories
            // 
            SearchCategories.Font = new Font("Segoe UI", 12F);
            SearchCategories.Location = new Point(12, 169);
            SearchCategories.Name = "SearchCategories";
            SearchCategories.Size = new Size(877, 34);
            SearchCategories.TabIndex = 22;
            SearchCategories.TextChanged += SearchCategories_TextChanged;
            // 
            // DeleteCategoriesButton
            // 
            DeleteCategoriesButton.Location = new Point(452, 104);
            DeleteCategoriesButton.Name = "DeleteCategoriesButton";
            DeleteCategoriesButton.Size = new Size(124, 42);
            DeleteCategoriesButton.TabIndex = 20;
            DeleteCategoriesButton.Text = "Delete";
            DeleteCategoriesButton.UseVisualStyleBackColor = true;
            DeleteCategoriesButton.Click += DeleteCategoriesButton_Click;
            // 
            // AddProduct
            // 
            AddProduct.Location = new Point(293, 104);
            AddProduct.Name = "AddProduct";
            AddProduct.Size = new Size(124, 42);
            AddProduct.TabIndex = 21;
            AddProduct.Text = "Add";
            AddProduct.UseVisualStyleBackColor = true;
            AddProduct.Click += AddProduct_Click;
            // 
            // Categories
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Coral;
            ClientSize = new Size(901, 669);
            Controls.Add(label1);
            Controls.Add(CategoriesListView);
            Controls.Add(SearchCategories);
            Controls.Add(DeleteCategoriesButton);
            Controls.Add(AddProduct);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Categories";
            Text = "Categories";
            Load += Categories_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListView CategoriesListView;
        private TextBox SearchCategories;
        private Button DeleteCategoriesButton;
        private Button AddProduct;
    }
}