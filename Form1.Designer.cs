namespace IMS
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            button1 = new Button();
            Dashboardbtn = new Button();
            LogoutButton = new Button();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            ProductsButton = new Button();
            label2 = new Label();
            label1 = new Label();
            ProductsPanel = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Aqua;
            panel1.Controls.Add(button1);
            panel1.Controls.Add(Dashboardbtn);
            panel1.Controls.Add(LogoutButton);
            panel1.Controls.Add(button6);
            panel1.Controls.Add(button5);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(ProductsButton);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(257, 711);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // button1
            // 
            button1.BackColor = Color.Yellow;
            button1.Font = new Font("LEMON MILK Bold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(48, 651);
            button1.Name = "button1";
            button1.Size = new Size(155, 45);
            button1.TabIndex = 2;
            button1.Text = "Exit";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Dashboardbtn
            // 
            Dashboardbtn.Font = new Font("LEMON MILK Bold", 8.25F);
            Dashboardbtn.Location = new Point(48, 121);
            Dashboardbtn.Name = "Dashboardbtn";
            Dashboardbtn.Size = new Size(155, 45);
            Dashboardbtn.TabIndex = 0;
            Dashboardbtn.Text = "Dashboard";
            Dashboardbtn.UseVisualStyleBackColor = true;
            Dashboardbtn.Click += Dashboardbtn_Click;
            // 
            // LogoutButton
            // 
            LogoutButton.BackColor = Color.Red;
            LogoutButton.Font = new Font("LEMON MILK Bold", 9F, FontStyle.Bold);
            LogoutButton.ForeColor = Color.White;
            LogoutButton.Location = new Point(48, 585);
            LogoutButton.Name = "LogoutButton";
            LogoutButton.Size = new Size(155, 45);
            LogoutButton.TabIndex = 1;
            LogoutButton.Text = "Log Out";
            LogoutButton.UseVisualStyleBackColor = false;
            LogoutButton.Click += LogoutButton_Click;
            // 
            // button6
            // 
            button6.Font = new Font("LEMON MILK Bold", 9F, FontStyle.Bold);
            button6.Location = new Point(48, 518);
            button6.Name = "button6";
            button6.Size = new Size(155, 45);
            button6.TabIndex = 1;
            button6.Text = "Admins";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button5
            // 
            button5.Font = new Font("LEMON MILK Bold", 9F, FontStyle.Bold);
            button5.Location = new Point(48, 451);
            button5.Name = "button5";
            button5.Size = new Size(155, 45);
            button5.TabIndex = 1;
            button5.Text = "CATEGORIES";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.Font = new Font("LEMON MILK Bold", 9F, FontStyle.Bold);
            button4.Location = new Point(48, 386);
            button4.Name = "button4";
            button4.Size = new Size(155, 45);
            button4.TabIndex = 1;
            button4.Text = "SALES";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Font = new Font("LEMON MILK Bold", 9F, FontStyle.Bold);
            button3.Location = new Point(48, 319);
            button3.Name = "button3";
            button3.Size = new Size(155, 45);
            button3.TabIndex = 1;
            button3.Text = "PURCHASES";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Font = new Font("LEMON MILK Bold", 9F, FontStyle.Bold);
            button2.Location = new Point(48, 253);
            button2.Name = "button2";
            button2.Size = new Size(155, 45);
            button2.TabIndex = 1;
            button2.Text = "SUPPLIERS";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // ProductsButton
            // 
            ProductsButton.Font = new Font("LEMON MILK Bold", 9F, FontStyle.Bold);
            ProductsButton.Location = new Point(48, 190);
            ProductsButton.Name = "ProductsButton";
            ProductsButton.Size = new Size(155, 45);
            ProductsButton.TabIndex = 1;
            ProductsButton.Text = "PRODUCTS";
            ProductsButton.UseVisualStyleBackColor = true;
            ProductsButton.Click += ProductsButton_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("LEMON MILK Bold", 13.8F, FontStyle.Bold);
            label2.Location = new Point(30, 55);
            label2.Name = "label2";
            label2.Size = new Size(200, 33);
            label2.TabIndex = 1;
            label2.Text = "MANAGEMENT";
            label2.Click += label1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("LEMON MILK Bold", 13.8F, FontStyle.Bold);
            label1.Location = new Point(48, 22);
            label1.Name = "label1";
            label1.Size = new Size(159, 33);
            label1.TabIndex = 1;
            label1.Text = "INVENTORY";
            label1.Click += label1_Click;
            // 
            // ProductsPanel
            // 
            ProductsPanel.Location = new Point(277, 30);
            ProductsPanel.Name = "ProductsPanel";
            ProductsPanel.Size = new Size(901, 669);
            ProductsPanel.TabIndex = 1;
            ProductsPanel.Paint += ProductsPanel_Paint;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1190, 711);
            Controls.Add(ProductsPanel);
            Controls.Add(panel1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button ProductsButton;
        private Label label2;
        private Button button6;
        private Panel ProductsPanel;
        private Button LogoutButton;
        private Button Dashboardbtn;
        private Button button1;
    }
}
