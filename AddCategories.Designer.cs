namespace IMS
{
    partial class AddCategories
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
            label2 = new Label();
            AddCategoryButton = new Button();
            CategoryNametb = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(294, 209);
            label2.Name = "label2";
            label2.Size = new Size(119, 20);
            label2.TabIndex = 32;
            label2.Text = "Category Name";
            label2.Click += label2_Click;
            // 
            // AddCategoryButton
            // 
            AddCategoryButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AddCategoryButton.Location = new Point(253, 388);
            AddCategoryButton.Name = "AddCategoryButton";
            AddCategoryButton.Size = new Size(198, 52);
            AddCategoryButton.TabIndex = 30;
            AddCategoryButton.Text = "ADD";
            AddCategoryButton.UseVisualStyleBackColor = true;
            AddCategoryButton.Click += AddProductButton_Click;
            // 
            // CategoryNametb
            // 
            CategoryNametb.Location = new Point(257, 246);
            CategoryNametb.Name = "CategoryNametb";
            CategoryNametb.Size = new Size(194, 27);
            CategoryNametb.TabIndex = 29;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F);
            label1.Location = new Point(215, 74);
            label1.Name = "label1";
            label1.Size = new Size(275, 50);
            label1.TabIndex = 24;
            label1.Text = "Add Categories";
            // 
            // AddCategories
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cyan;
            ClientSize = new Size(743, 546);
            Controls.Add(label2);
            Controls.Add(AddCategoryButton);
            Controls.Add(CategoryNametb);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "AddCategories";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AddCategories";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label2;
        private Button AddCategoryButton;
        private TextBox CategoryNametb;
        private Label label1;
    }
}