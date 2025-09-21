namespace IMS
{
    partial class UpdateProductForm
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
            UpdateProductButton = new Button();
            label1 = new Label();
            UpdateCategoryCB = new ComboBox();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            UpdateProductRP = new TextBox();
            UpdateProductQT = new TextBox();
            UpdateProductMQ = new TextBox();
            UpdateProductSP = new TextBox();
            UpdateProductTB = new TextBox();
            SuspendLayout();
            // 
            // UpdateProductButton
            // 
            UpdateProductButton.Font = new Font("Segoe UI", 15F);
            UpdateProductButton.Location = new Point(336, 431);
            UpdateProductButton.Name = "UpdateProductButton";
            UpdateProductButton.Size = new Size(198, 52);
            UpdateProductButton.TabIndex = 16;
            UpdateProductButton.Text = "Update";
            UpdateProductButton.UseVisualStyleBackColor = true;
            UpdateProductButton.Click += UpdateProductButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(286, 75);
            label1.Name = "label1";
            label1.Size = new Size(281, 50);
            label1.TabIndex = 9;
            label1.Text = "Update Product";
            label1.Click += label1_Click;
            // 
            // UpdateCategoryCB
            // 
            UpdateCategoryCB.FormattingEnabled = true;
            UpdateCategoryCB.Location = new Point(503, 201);
            UpdateCategoryCB.Name = "UpdateCategoryCB";
            UpdateCategoryCB.Size = new Size(194, 28);
            UpdateCategoryCB.TabIndex = 33;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label7.ForeColor = Color.White;
            label7.Location = new Point(503, 326);
            label7.Name = "label7";
            label7.Size = new Size(65, 20);
            label7.TabIndex = 29;
            label7.Text = "Min Qty";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label8.ForeColor = Color.White;
            label8.Location = new Point(503, 254);
            label8.Name = "label8";
            label8.Size = new Size(104, 20);
            label8.TabIndex = 30;
            label8.Text = "Supplier Price";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label9.ForeColor = Color.White;
            label9.Location = new Point(193, 326);
            label9.Name = "label9";
            label9.Size = new Size(87, 20);
            label9.TabIndex = 31;
            label9.Text = "Retail Price";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label10.ForeColor = Color.White;
            label10.Location = new Point(196, 254);
            label10.Name = "label10";
            label10.Size = new Size(96, 20);
            label10.TabIndex = 32;
            label10.Text = "Product QTY";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label11.ForeColor = Color.White;
            label11.Location = new Point(502, 173);
            label11.Name = "label11";
            label11.Size = new Size(73, 20);
            label11.TabIndex = 27;
            label11.Text = "Category";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label12.ForeColor = Color.White;
            label12.Location = new Point(196, 173);
            label12.Name = "label12";
            label12.Size = new Size(110, 20);
            label12.TabIndex = 28;
            label12.Text = "Product Name";
            // 
            // UpdateProductRP
            // 
            UpdateProductRP.Location = new Point(193, 349);
            UpdateProductRP.Name = "UpdateProductRP";
            UpdateProductRP.Size = new Size(194, 27);
            UpdateProductRP.TabIndex = 22;
            // 
            // UpdateProductQT
            // 
            UpdateProductQT.Location = new Point(193, 277);
            UpdateProductQT.Name = "UpdateProductQT";
            UpdateProductQT.Size = new Size(194, 27);
            UpdateProductQT.TabIndex = 23;
            // 
            // UpdateProductMQ
            // 
            UpdateProductMQ.Location = new Point(503, 349);
            UpdateProductMQ.Name = "UpdateProductMQ";
            UpdateProductMQ.Size = new Size(194, 27);
            UpdateProductMQ.TabIndex = 24;
            // 
            // UpdateProductSP
            // 
            UpdateProductSP.Location = new Point(503, 277);
            UpdateProductSP.Name = "UpdateProductSP";
            UpdateProductSP.Size = new Size(194, 27);
            UpdateProductSP.TabIndex = 25;
            // 
            // UpdateProductTB
            // 
            UpdateProductTB.Location = new Point(193, 201);
            UpdateProductTB.Name = "UpdateProductTB";
            UpdateProductTB.Size = new Size(194, 27);
            UpdateProductTB.TabIndex = 26;
            // 
            // UpdateProductForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RoyalBlue;
            ClientSize = new Size(897, 606);
            Controls.Add(UpdateCategoryCB);
            Controls.Add(label7);
            Controls.Add(label8);
            Controls.Add(label9);
            Controls.Add(label10);
            Controls.Add(label11);
            Controls.Add(label12);
            Controls.Add(UpdateProductRP);
            Controls.Add(UpdateProductQT);
            Controls.Add(UpdateProductMQ);
            Controls.Add(UpdateProductSP);
            Controls.Add(UpdateProductTB);
            Controls.Add(UpdateProductButton);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "UpdateProductForm";
            Text = "UpdateProductForm";
            Load += UpdateProductForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button CloseButton;
        private Button UpdateProductButton;
        private Label label1;
        private ComboBox UpdateCategoryCB;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private TextBox UpdateProductRP;
        private TextBox UpdateProductQT;
        private TextBox UpdateProductMQ;
        private TextBox UpdateProductSP;
        private TextBox UpdateProductTB;
    }
}