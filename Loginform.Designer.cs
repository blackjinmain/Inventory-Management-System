namespace IMS
{
    partial class Loginform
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
            forgotbtn = new Button();
            LoginButton = new Button();
            Passwordtb = new TextBox();
            Usernametb = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            Register = new Button();
            SuspendLayout();
            // 
            // forgotbtn
            // 
            forgotbtn.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            forgotbtn.Location = new Point(299, 488);
            forgotbtn.Name = "forgotbtn";
            forgotbtn.Size = new Size(103, 38);
            forgotbtn.TabIndex = 8;
            forgotbtn.Text = "Forgot";
            forgotbtn.UseVisualStyleBackColor = true;
            forgotbtn.Click += forgotbtn_Click;
            // 
            // LoginButton
            // 
            LoginButton.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LoginButton.Location = new Point(283, 427);
            LoginButton.Name = "LoginButton";
            LoginButton.Size = new Size(136, 55);
            LoginButton.TabIndex = 3;
            LoginButton.Text = "Login";
            LoginButton.UseVisualStyleBackColor = true;
            LoginButton.Click += LoginButton_Click;
            // 
            // Passwordtb
            // 
            Passwordtb.Location = new Point(193, 330);
            Passwordtb.Name = "Passwordtb";
            Passwordtb.Size = new Size(329, 27);
            Passwordtb.TabIndex = 1;
            // 
            // Usernametb
            // 
            Usernametb.Location = new Point(192, 232);
            Usernametb.Name = "Usernametb";
            Usernametb.Size = new Size(329, 27);
            Usernametb.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("LEMON MILK Bold", 10F, FontStyle.Bold);
            label3.Location = new Point(193, 303);
            label3.Name = "label3";
            label3.Size = new Size(113, 24);
            label3.TabIndex = 3;
            label3.Text = "Password";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("LEMON MILK Bold", 10F, FontStyle.Bold);
            label2.Location = new Point(192, 205);
            label2.Name = "label2";
            label2.Size = new Size(68, 24);
            label2.TabIndex = 4;
            label2.Text = "Email";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("LEMON MILK Bold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(251, 105);
            label1.Name = "label1";
            label1.Size = new Size(223, 43);
            label1.TabIndex = 5;
            label1.Text = "Login Page";
            // 
            // Register
            // 
            Register.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Register.Location = new Point(299, 532);
            Register.Name = "Register";
            Register.Size = new Size(103, 38);
            Register.TabIndex = 8;
            Register.Text = "Register";
            Register.UseVisualStyleBackColor = true;
            Register.Click += Register_Click;
            // 
            // Loginform
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(746, 607);
            Controls.Add(Register);
            Controls.Add(forgotbtn);
            Controls.Add(LoginButton);
            Controls.Add(Passwordtb);
            Controls.Add(Usernametb);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Loginform";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Loginform";
            Load += Loginform_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button forgotbtn;
        private Button LoginButton;
        private TextBox Passwordtb;
        private TextBox Usernametb;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button Register;
    }
}