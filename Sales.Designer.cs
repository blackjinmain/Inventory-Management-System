namespace IMS
{
    partial class Sales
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
            SalesListView = new ListView();
            SearchSalesTB = new TextBox();
            DeleteButton = new Button();
            AddSales = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(386, 22);
            label1.Name = "label1";
            label1.Size = new Size(105, 50);
            label1.TabIndex = 17;
            label1.Text = "Sales";
            // 
            // SalesListView
            // 
            SalesListView.Location = new Point(12, 217);
            SalesListView.Name = "SalesListView";
            SalesListView.Size = new Size(877, 433);
            SalesListView.TabIndex = 16;
            SalesListView.UseCompatibleStateImageBehavior = false;
            SalesListView.SelectedIndexChanged += SalesListView_SelectedIndexChanged;
            // 
            // SearchSalesTB
            // 
            SearchSalesTB.Font = new Font("Segoe UI", 12F);
            SearchSalesTB.Location = new Point(12, 169);
            SearchSalesTB.Name = "SearchSalesTB";
            SearchSalesTB.Size = new Size(877, 34);
            SearchSalesTB.TabIndex = 15;
            SearchSalesTB.TextChanged += SearchSalesTB_TextChanged;
            // 
            // DeleteButton
            // 
            DeleteButton.Location = new Point(456, 98);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(124, 42);
            DeleteButton.TabIndex = 13;
            DeleteButton.Text = "Delete";
            DeleteButton.UseVisualStyleBackColor = true;
            DeleteButton.Click += DeleteButton_Click;
            // 
            // AddSales
            // 
            AddSales.Location = new Point(297, 98);
            AddSales.Name = "AddSales";
            AddSales.Size = new Size(124, 42);
            AddSales.TabIndex = 14;
            AddSales.Text = "Add";
            AddSales.UseVisualStyleBackColor = true;
            AddSales.Click += AddProduct_Click;
            // 
            // Sales
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Blue;
            ClientSize = new Size(901, 669);
            Controls.Add(label1);
            Controls.Add(SalesListView);
            Controls.Add(SearchSalesTB);
            Controls.Add(DeleteButton);
            Controls.Add(AddSales);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Sales";
            Text = "Sales";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListView SalesListView;
        private TextBox SearchSalesTB;
        private Button DeleteButton;
        private Button AddSales;
    }
}