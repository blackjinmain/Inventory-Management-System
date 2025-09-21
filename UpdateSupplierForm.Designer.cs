namespace IMS
{
    partial class UpdateSupplierForm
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
            UpdateSupplier = new Button();
            SupplierNameTB = new TextBox();
            EmailTB = new TextBox();
            ContactTB = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(338, 310);
            label4.Name = "label4";
            label4.Size = new Size(47, 20);
            label4.TabIndex = 40;
            label4.Text = "Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(328, 236);
            label3.Name = "label3";
            label3.Size = new Size(63, 20);
            label3.TabIndex = 41;
            label3.Text = "Contact";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(310, 157);
            label2.Name = "label2";
            label2.Size = new Size(112, 20);
            label2.TabIndex = 39;
            label2.Text = "Supplier Name";
            // 
            // UpdateSupplier
            // 
            UpdateSupplier.Font = new Font("Segoe UI", 15F);
            UpdateSupplier.Location = new Point(269, 431);
            UpdateSupplier.Name = "UpdateSupplier";
            UpdateSupplier.Size = new Size(198, 52);
            UpdateSupplier.TabIndex = 38;
            UpdateSupplier.Text = "Update";
            UpdateSupplier.UseVisualStyleBackColor = true;
            UpdateSupplier.Click += UpdateSupplier_Click;
            // 
            // SupplierNameTB
            // 
            SupplierNameTB.Location = new Point(269, 190);
            SupplierNameTB.Name = "SupplierNameTB";
            SupplierNameTB.Size = new Size(197, 27);
            SupplierNameTB.TabIndex = 36;
            // 
            // EmailTB
            // 
            EmailTB.Location = new Point(269, 340);
            EmailTB.Name = "EmailTB";
            EmailTB.Size = new Size(197, 27);
            EmailTB.TabIndex = 35;
            // 
            // ContactTB
            // 
            ContactTB.Location = new Point(269, 265);
            ContactTB.Name = "ContactTB";
            ContactTB.Size = new Size(197, 27);
            ContactTB.TabIndex = 37;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F);
            label1.Location = new Point(221, 63);
            label1.Name = "label1";
            label1.Size = new Size(303, 50);
            label1.TabIndex = 34;
            label1.Text = "Update Suppliers";
            // 
            // UpdateSupplierForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SpringGreen;
            ClientSize = new Size(743, 546);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(UpdateSupplier);
            Controls.Add(SupplierNameTB);
            Controls.Add(EmailTB);
            Controls.Add(ContactTB);
            Controls.Add(label1);
            Name = "UpdateSupplierForm";
            Text = "UpdateSupplierForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label4;
        private Label label3;
        private Label label2;
        private Button UpdateSupplier;
        private TextBox SupplierNameTB;
        private TextBox EmailTB;
        private TextBox ContactTB;
        private Label label1;
    }
}