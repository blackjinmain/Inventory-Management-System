namespace IMS
{
    partial class Admin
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
            AdminListView = new ListView();
            SearchAdmins = new TextBox();
            button3 = new Button();
            DeleteButton = new Button();
            AddProduct = new Button();
            Search = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F);
            label1.ForeColor = SystemColors.Menu;
            label1.Location = new Point(366, 21);
            label1.Name = "label1";
            label1.Size = new Size(146, 50);
            label1.TabIndex = 31;
            label1.Text = "Admins";
            // 
            // AdminListView
            // 
            AdminListView.Location = new Point(12, 217);
            AdminListView.Name = "AdminListView";
            AdminListView.Size = new Size(877, 433);
            AdminListView.TabIndex = 30;
            AdminListView.UseCompatibleStateImageBehavior = false;
            AdminListView.SelectedIndexChanged += AdminListView_SelectedIndexChanged;
            // 
            // SearchAdmins
            // 
            SearchAdmins.Location = new Point(12, 169);
            SearchAdmins.Name = "SearchAdmins";
            SearchAdmins.Size = new Size(877, 27);
            SearchAdmins.TabIndex = 29;
            SearchAdmins.TextChanged += textBox1_TextChanged;
            // 
            // button3
            // 
            button3.Location = new Point(525, 85);
            button3.Name = "button3";
            button3.Size = new Size(124, 42);
            button3.TabIndex = 26;
            button3.Text = "Update";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // DeleteButton
            // 
            DeleteButton.Location = new Point(369, 85);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(124, 42);
            DeleteButton.TabIndex = 27;
            DeleteButton.Text = "Delete";
            DeleteButton.UseVisualStyleBackColor = true;
            DeleteButton.Click += DeleteButton_Click;
            // 
            // AddProduct
            // 
            AddProduct.Location = new Point(210, 85);
            AddProduct.Name = "AddProduct";
            AddProduct.Size = new Size(124, 42);
            AddProduct.TabIndex = 28;
            AddProduct.Text = "Add";
            AddProduct.UseVisualStyleBackColor = true;
            AddProduct.Click += AddProduct_Click;
            // 
            // Search
            // 
            Search.AutoSize = true;
            Search.Font = new Font("Segoe UI", 12F);
            Search.ForeColor = Color.White;
            Search.Location = new Point(12, 138);
            Search.Name = "Search";
            Search.Size = new Size(70, 28);
            Search.TabIndex = 32;
            Search.Text = "Search";
            // 
            // Admin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(901, 669);
            Controls.Add(Search);
            Controls.Add(label1);
            Controls.Add(AdminListView);
            Controls.Add(SearchAdmins);
            Controls.Add(button3);
            Controls.Add(DeleteButton);
            Controls.Add(AddProduct);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Admin";
            Text = "Admin";
            Load += Admin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListView AdminListView;
        private TextBox SearchAdmins;
        private Button button3;
        private Button DeleteButton;
        private Button AddProduct;
        private Label Search;
    }
}