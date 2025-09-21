namespace IMS
{
    partial class AddAdmins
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
            label3 = new Label();
            label2 = new Label();
            AddProductButton = new Button();
            Emailtb = new TextBox();
            Passwordtb = new TextBox();
            Usernametb = new TextBox();
            label1 = new Label();
            label4 = new Label();
            Citytb = new TextBox();
            label5 = new Label();
            label6 = new Label();
            SecQuestb = new TextBox();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(183, 234);
            label3.Name = "label3";
            label3.Size = new Size(76, 20);
            label3.TabIndex = 36;
            label3.Text = "Password";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(182, 164);
            label2.Name = "label2";
            label2.Size = new Size(80, 20);
            label2.TabIndex = 32;
            label2.Text = "Username";
            // 
            // AddProductButton
            // 
            AddProductButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AddProductButton.Location = new Point(255, 456);
            AddProductButton.Name = "AddProductButton";
            AddProductButton.Size = new Size(198, 52);
            AddProductButton.TabIndex = 30;
            AddProductButton.Text = "ADD";
            AddProductButton.UseVisualStyleBackColor = true;
            AddProductButton.Click += AddProductButton_Click;
            // 
            // Emailtb
            // 
            Emailtb.Location = new Point(401, 190);
            Emailtb.Name = "Emailtb";
            Emailtb.Size = new Size(194, 27);
            Emailtb.TabIndex = 25;
            // 
            // Passwordtb
            // 
            Passwordtb.Location = new Point(127, 258);
            Passwordtb.Name = "Passwordtb";
            Passwordtb.Size = new Size(194, 27);
            Passwordtb.TabIndex = 26;
            Passwordtb.TextChanged += Passwordtb_TextChanged;
            // 
            // Usernametb
            // 
            Usernametb.Location = new Point(127, 188);
            Usernametb.Name = "Usernametb";
            Usernametb.Size = new Size(194, 27);
            Usernametb.TabIndex = 29;
            Usernametb.TextChanged += Usernametb_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F);
            label1.Location = new Point(255, 60);
            label1.Name = "label1";
            label1.Size = new Size(224, 50);
            label1.TabIndex = 24;
            label1.Text = "Add Admins";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(467, 167);
            label4.Name = "label4";
            label4.Size = new Size(47, 20);
            label4.TabIndex = 36;
            label4.Text = "Email";
            // 
            // Citytb
            // 
            Citytb.Location = new Point(401, 258);
            Citytb.Name = "Citytb";
            Citytb.Size = new Size(194, 27);
            Citytb.TabIndex = 25;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(478, 235);
            label5.Name = "label5";
            label5.Size = new Size(36, 20);
            label5.TabIndex = 36;
            label5.Text = "City";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.Location = new Point(127, 311);
            label6.Name = "label6";
            label6.Size = new Size(311, 20);
            label6.TabIndex = 36;
            label6.Text = "What is your Fav Food? (Security Question)";
            // 
            // SecQuestb
            // 
            SecQuestb.Location = new Point(127, 345);
            SecQuestb.Name = "SecQuestb";
            SecQuestb.Size = new Size(194, 27);
            SecQuestb.TabIndex = 26;
            SecQuestb.TextChanged += Passwordtb_TextChanged;
            // 
            // AddAdmins
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkGray;
            ClientSize = new Size(743, 546);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label6);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(AddProductButton);
            Controls.Add(Citytb);
            Controls.Add(Emailtb);
            Controls.Add(SecQuestb);
            Controls.Add(Passwordtb);
            Controls.Add(Usernametb);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.SizableToolWindow;
            Name = "AddAdmins";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AddAdmins";
            Load += AddAdmins_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private Label label2;
        private Button AddProductButton;
        private TextBox Emailtb;
        private TextBox Passwordtb;
        private TextBox Usernametb;
        private Label label1;
        private Label label4;
        private TextBox Citytb;
        private Label label5;
        private Label label6;
        private TextBox SecQuestb;
    }
}