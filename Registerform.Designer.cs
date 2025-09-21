namespace IMS
{
    partial class Registerform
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
            Usernametb = new TextBox();
            Passwordtb = new TextBox();
            label2 = new Label();
            label3 = new Label();
            RegisterButton = new Button();
            Emailtb = new TextBox();
            label4 = new Label();
            label5 = new Label();
            CityTB = new TextBox();
            LoginButton = new Button();
            label6 = new Label();
            Securityquestiontb = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("LEMON MILK Bold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(237, 40);
            label1.Name = "label1";
            label1.Size = new Size(272, 43);
            label1.TabIndex = 0;
            label1.Text = "Register Page";
            label1.Click += label1_Click;
            // 
            // Usernametb
            // 
            Usernametb.Location = new Point(199, 149);
            Usernametb.Name = "Usernametb";
            Usernametb.Size = new Size(329, 27);
            Usernametb.TabIndex = 0;
            // 
            // Passwordtb
            // 
            Passwordtb.Location = new Point(200, 247);
            Passwordtb.Name = "Passwordtb";
            Passwordtb.Size = new Size(329, 27);
            Passwordtb.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("LEMON MILK Bold", 10F, FontStyle.Bold);
            label2.Location = new Point(199, 122);
            label2.Name = "label2";
            label2.Size = new Size(114, 24);
            label2.TabIndex = 0;
            label2.Text = "Username";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("LEMON MILK Bold", 10F, FontStyle.Bold);
            label3.Location = new Point(200, 220);
            label3.Name = "label3";
            label3.Size = new Size(113, 24);
            label3.TabIndex = 0;
            label3.Text = "Password";
            // 
            // RegisterButton
            // 
            RegisterButton.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            RegisterButton.Location = new Point(281, 561);
            RegisterButton.Name = "RegisterButton";
            RegisterButton.Size = new Size(136, 55);
            RegisterButton.TabIndex = 2;
            RegisterButton.Text = "Register";
            RegisterButton.UseVisualStyleBackColor = true;
            RegisterButton.Click += RegisterButton_Click;
            // 
            // Emailtb
            // 
            Emailtb.Location = new Point(200, 332);
            Emailtb.Name = "Emailtb";
            Emailtb.Size = new Size(329, 27);
            Emailtb.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("LEMON MILK Bold", 10F, FontStyle.Bold);
            label4.Location = new Point(200, 305);
            label4.Name = "label4";
            label4.RightToLeft = RightToLeft.Yes;
            label4.Size = new Size(68, 24);
            label4.TabIndex = 3;
            label4.Text = "Email";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("LEMON MILK Bold", 10F, FontStyle.Bold);
            label5.Location = new Point(199, 390);
            label5.Name = "label5";
            label5.RightToLeft = RightToLeft.Yes;
            label5.Size = new Size(52, 24);
            label5.TabIndex = 3;
            label5.Text = "City";
            // 
            // CityTB
            // 
            CityTB.Location = new Point(199, 417);
            CityTB.Name = "CityTB";
            CityTB.Size = new Size(329, 27);
            CityTB.TabIndex = 3;
            // 
            // LoginButton
            // 
            LoginButton.Font = new Font("Segoe UI", 9.200001F, FontStyle.Bold);
            LoginButton.Location = new Point(637, 601);
            LoginButton.Name = "LoginButton";
            LoginButton.Size = new Size(97, 32);
            LoginButton.TabIndex = 2;
            LoginButton.Text = "login";
            LoginButton.UseVisualStyleBackColor = true;
            LoginButton.Click += LoginButton_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("LEMON MILK Bold", 10F, FontStyle.Bold);
            label6.Location = new Point(148, 471);
            label6.Name = "label6";
            label6.RightToLeft = RightToLeft.Yes;
            label6.Size = new Size(451, 24);
            label6.TabIndex = 3;
            label6.Text = "What is your Fav Food (Security Question)";
            // 
            // Securityquestiontb
            // 
            Securityquestiontb.Location = new Point(199, 507);
            Securityquestiontb.Name = "Securityquestiontb";
            Securityquestiontb.Size = new Size(329, 27);
            Securityquestiontb.TabIndex = 4;
            Securityquestiontb.TextChanged += textBox1_TextChanged;
            // 
            // Registerform
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DeepSkyBlue;
            ClientSize = new Size(746, 645);
            Controls.Add(Securityquestiontb);
            Controls.Add(CityTB);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(Emailtb);
            Controls.Add(label4);
            Controls.Add(LoginButton);
            Controls.Add(RegisterButton);
            Controls.Add(Passwordtb);
            Controls.Add(Usernametb);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Registerform";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registerform";
            Load += Registerform_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox Usernametb;
        private TextBox Passwordtb;
        private Label label2;
        private Label label3;
        private Button RegisterButton;
        private TextBox Emailtb;
        private Label label4;
        private Label label5;
        private TextBox CityTB;
        private Button LoginButton;
        private Label label6;
        private TextBox Securityquestiontb;
    }
}