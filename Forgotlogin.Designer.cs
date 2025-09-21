namespace IMS
{
    partial class Forgotlogin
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
            button1 = new Button();
            Securitytb = new TextBox();
            Usernametb = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            button2 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(294, 435);
            button1.Name = "button1";
            button1.Size = new Size(136, 55);
            button1.TabIndex = 15;
            button1.Text = "Login";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Securitytb
            // 
            Securitytb.Location = new Point(189, 355);
            Securitytb.Name = "Securitytb";
            Securitytb.Size = new Size(329, 27);
            Securitytb.TabIndex = 13;
            // 
            // Usernametb
            // 
            Usernametb.Location = new Point(188, 257);
            Usernametb.Name = "Usernametb";
            Usernametb.Size = new Size(329, 27);
            Usernametb.TabIndex = 14;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("LEMON MILK Bold", 10F, FontStyle.Bold);
            label3.Location = new Point(189, 328);
            label3.Name = "label3";
            label3.Size = new Size(250, 24);
            label3.TabIndex = 10;
            label3.Text = "What is your Fav Food?";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("LEMON MILK Bold", 10F, FontStyle.Bold);
            label2.Location = new Point(188, 230);
            label2.Name = "label2";
            label2.Size = new Size(114, 24);
            label2.TabIndex = 11;
            label2.Text = "Username";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("LEMON MILK Bold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(81, 109);
            label1.Name = "label1";
            label1.Size = new Size(595, 43);
            label1.TabIndex = 12;
            label1.Text = "What is the name of Your City ?";
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(294, 496);
            button2.Name = "button2";
            button2.Size = new Size(136, 43);
            button2.TabIndex = 16;
            button2.Text = "Back";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Forgotlogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Yellow;
            ClientSize = new Size(746, 607);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(Securitytb);
            Controls.Add(Usernametb);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Forgotlogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Forgotlogin";
            Load += Forgotlogin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox Securitytb;
        private TextBox Usernametb;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button button2;
    }
}