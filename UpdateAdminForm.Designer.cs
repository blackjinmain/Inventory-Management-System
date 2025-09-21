namespace IMS
{
    partial class UpdateAdminForm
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
            Updateemailtb = new TextBox();
            Updatepasswordtb = new TextBox();
            Updateusernametb = new TextBox();
            label1 = new Label();
            Updatecitytb = new TextBox();
            label5 = new Label();
            label6 = new Label();
            Updatesecuritytb = new TextBox();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(461, 174);
            label4.Name = "label4";
            label4.Size = new Size(47, 20);
            label4.TabIndex = 43;
            label4.Text = "Email";
            label4.Click += label4_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(160, 242);
            label3.Name = "label3";
            label3.Size = new Size(76, 20);
            label3.TabIndex = 44;
            label3.Text = "Password";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(159, 165);
            label2.Name = "label2";
            label2.Size = new Size(80, 20);
            label2.TabIndex = 42;
            label2.Text = "Username";
            // 
            // AddProductButton
            // 
            AddProductButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AddProductButton.Location = new Point(255, 469);
            AddProductButton.Name = "AddProductButton";
            AddProductButton.Size = new Size(198, 52);
            AddProductButton.TabIndex = 41;
            AddProductButton.Text = "Update";
            AddProductButton.UseVisualStyleBackColor = true;
            AddProductButton.Click += AddProductButton_Click;
            // 
            // Updateemailtb
            // 
            Updateemailtb.Location = new Point(384, 197);
            Updateemailtb.Name = "Updateemailtb";
            Updateemailtb.Size = new Size(194, 27);
            Updateemailtb.TabIndex = 38;
            // 
            // Updatepasswordtb
            // 
            Updatepasswordtb.Location = new Point(104, 270);
            Updatepasswordtb.Name = "Updatepasswordtb";
            Updatepasswordtb.Size = new Size(194, 27);
            Updatepasswordtb.TabIndex = 39;
            // 
            // Updateusernametb
            // 
            Updateusernametb.Location = new Point(104, 194);
            Updateusernametb.Name = "Updateusernametb";
            Updateusernametb.Size = new Size(194, 27);
            Updateusernametb.TabIndex = 40;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F);
            label1.Location = new Point(232, 61);
            label1.Name = "label1";
            label1.Size = new Size(260, 50);
            label1.TabIndex = 37;
            label1.Text = "Update Admin";
            // 
            // Updatecitytb
            // 
            Updatecitytb.Location = new Point(384, 270);
            Updatecitytb.Name = "Updatecitytb";
            Updatecitytb.Size = new Size(194, 27);
            Updatecitytb.TabIndex = 38;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(461, 247);
            label5.Name = "label5";
            label5.Size = new Size(36, 20);
            label5.TabIndex = 43;
            label5.Text = "City";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.Location = new Point(104, 343);
            label6.Name = "label6";
            label6.Size = new Size(176, 20);
            label6.TabIndex = 44;
            label6.Text = "What is your Fav Food ?\r\n";
            // 
            // Updatesecuritytb
            // 
            Updatesecuritytb.Location = new Point(104, 377);
            Updatesecuritytb.Name = "Updatesecuritytb";
            Updatesecuritytb.Size = new Size(194, 27);
            Updatesecuritytb.TabIndex = 39;
            // 
            // UpdateAdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(743, 546);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label6);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(AddProductButton);
            Controls.Add(Updatecitytb);
            Controls.Add(Updateemailtb);
            Controls.Add(Updatesecuritytb);
            Controls.Add(Updatepasswordtb);
            Controls.Add(Updateusernametb);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "UpdateAdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "UpdateAdminForm";
            Load += UpdateAdminForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label4;
        private Label label3;
        private Label label2;
        private Button AddProductButton;
        private TextBox Updateemailtb;
        private TextBox Updatepasswordtb;
        private TextBox Updateusernametb;
        private Label label1;
        private TextBox Updatecitytb;
        private Label label5;
        private Label label6;
        private TextBox Updatesecuritytb;
    }
}