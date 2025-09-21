namespace IMS
{
    partial class Addsuppliers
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
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            AddProductButton = new Button();
            EmailTB = new TextBox();
            ContactTB = new TextBox();
            label1 = new Label();
            SupplierNameTB = new TextBox();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(330, 310);
            label4.Name = "label4";
            label4.Size = new Size(47, 20);
            label4.TabIndex = 32;
            label4.Text = "Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(320, 236);
            label3.Name = "label3";
            label3.Size = new Size(63, 20);
            label3.TabIndex = 33;
            label3.Text = "Contact";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(302, 157);
            label2.Name = "label2";
            label2.Size = new Size(112, 20);
            label2.TabIndex = 30;
            label2.Text = "Supplier Name";
            // 
            // AddProductButton
            // 
            AddProductButton.Font = new Font("Segoe UI", 15F);
            AddProductButton.Location = new Point(261, 431);
            AddProductButton.Name = "AddProductButton";
            AddProductButton.Size = new Size(198, 52);
            AddProductButton.TabIndex = 28;
            AddProductButton.Text = "ADD";
            AddProductButton.UseVisualStyleBackColor = true;
            AddProductButton.Click += AddProductButton_Click;
            // 
            // EmailTB
            // 
            EmailTB.Location = new Point(261, 340);
            EmailTB.Name = "EmailTB";
            EmailTB.Size = new Size(197, 27);
            EmailTB.TabIndex = 25;
            // 
            // ContactTB
            // 
            ContactTB.Location = new Point(261, 265);
            ContactTB.Name = "ContactTB";
            ContactTB.Size = new Size(197, 27);
            ContactTB.TabIndex = 26;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F);
            label1.Location = new Point(238, 63);
            label1.Name = "label1";
            label1.Size = new Size(251, 50);
            label1.TabIndex = 24;
            label1.Text = "Add Suppliers";
            // 
            // SupplierNameTB
            // 
            SupplierNameTB.Location = new Point(261, 190);
            SupplierNameTB.Name = "SupplierNameTB";
            SupplierNameTB.Size = new Size(197, 27);
            SupplierNameTB.TabIndex = 26;
            // 
            // Addsuppliers
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gold;
            ClientSize = new Size(743, 546);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(AddProductButton);
            Controls.Add(SupplierNameTB);
            Controls.Add(EmailTB);
            Controls.Add(ContactTB);
            Controls.Add(label1);
            Name = "Addsuppliers";
            Text = "Addsuppliers";
            Load += Addsuppliers_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label4;
        private Label label3;
        private Label label2;
        private Button AddProductButton;
        private TextBox EmailTB;
        private TextBox ContactTB;
        private Label label1;
        private TextBox SupplierNameTB;
    }
}