namespace IMS
{
    partial class DashBoard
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
            panel1 = new Panel();
            SalesCount = new Label();
            label1 = new Label();
            panel2 = new Panel();
            TodaySalesCount = new Label();
            label2 = new Label();
            panel3 = new Panel();
            ProfitCount = new Label();
            label3 = new Label();
            panel4 = new Panel();
            TodayProfitCount = new Label();
            label4 = new Label();
            panel5 = new Panel();
            PurchaseCount = new Label();
            label6 = new Label();
            panel6 = new Panel();
            TotalPurchaseCount = new Label();
            label5 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Navy;
            panel1.Controls.Add(SalesCount);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(24, 27);
            panel1.Name = "panel1";
            panel1.Size = new Size(388, 172);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // SalesCount
            // 
            SalesCount.AutoSize = true;
            SalesCount.Font = new Font("LEMON MILK Medium", 16.2F, FontStyle.Bold);
            SalesCount.ForeColor = Color.White;
            SalesCount.Location = new Point(23, 77);
            SalesCount.Name = "SalesCount";
            SalesCount.Size = new Size(38, 40);
            SalesCount.TabIndex = 0;
            SalesCount.Text = "0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("LEMON MILK Medium", 16.2F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(23, 27);
            label1.Name = "label1";
            label1.Size = new Size(208, 40);
            label1.TabIndex = 0;
            label1.Text = "Total Sales";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Black;
            panel2.Controls.Add(TodaySalesCount);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(489, 27);
            panel2.Name = "panel2";
            panel2.Size = new Size(388, 172);
            panel2.TabIndex = 0;
            // 
            // TodaySalesCount
            // 
            TodaySalesCount.AutoSize = true;
            TodaySalesCount.Font = new Font("LEMON MILK Medium", 16.2F, FontStyle.Bold);
            TodaySalesCount.ForeColor = Color.White;
            TodaySalesCount.Location = new Point(25, 77);
            TodaySalesCount.Name = "TodaySalesCount";
            TodaySalesCount.Size = new Size(38, 40);
            TodaySalesCount.TabIndex = 0;
            TodaySalesCount.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("LEMON MILK Medium", 16.2F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(25, 27);
            label2.Name = "label2";
            label2.Size = new Size(212, 40);
            label2.TabIndex = 0;
            label2.Text = "Today Sales";
            // 
            // panel3
            // 
            panel3.BackColor = Color.Red;
            panel3.Controls.Add(ProfitCount);
            panel3.Controls.Add(label3);
            panel3.ForeColor = Color.SaddleBrown;
            panel3.Location = new Point(24, 256);
            panel3.Name = "panel3";
            panel3.Size = new Size(388, 172);
            panel3.TabIndex = 0;
            // 
            // ProfitCount
            // 
            ProfitCount.AutoSize = true;
            ProfitCount.Font = new Font("LEMON MILK Medium", 16.2F, FontStyle.Bold);
            ProfitCount.ForeColor = Color.White;
            ProfitCount.Location = new Point(23, 75);
            ProfitCount.Name = "ProfitCount";
            ProfitCount.Size = new Size(38, 40);
            ProfitCount.TabIndex = 0;
            ProfitCount.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("LEMON MILK Medium", 16.2F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(23, 29);
            label3.Name = "label3";
            label3.Size = new Size(222, 40);
            label3.TabIndex = 0;
            label3.Text = "Total Profit";
            // 
            // panel4
            // 
            panel4.BackColor = Color.Yellow;
            panel4.Controls.Add(TodayProfitCount);
            panel4.Controls.Add(label4);
            panel4.Location = new Point(489, 256);
            panel4.Name = "panel4";
            panel4.Size = new Size(388, 172);
            panel4.TabIndex = 0;
            // 
            // TodayProfitCount
            // 
            TodayProfitCount.AutoSize = true;
            TodayProfitCount.Font = new Font("LEMON MILK Medium", 16.2F, FontStyle.Bold);
            TodayProfitCount.ForeColor = Color.Black;
            TodayProfitCount.Location = new Point(25, 75);
            TodayProfitCount.Name = "TodayProfitCount";
            TodayProfitCount.Size = new Size(38, 40);
            TodayProfitCount.TabIndex = 0;
            TodayProfitCount.Text = "0";
            TodayProfitCount.Click += TodayProfitCount_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("LEMON MILK Medium", 16.2F, FontStyle.Bold);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(25, 29);
            label4.Name = "label4";
            label4.Size = new Size(226, 40);
            label4.TabIndex = 0;
            label4.Text = "Today Profit";
            // 
            // panel5
            // 
            panel5.BackColor = Color.SpringGreen;
            panel5.Controls.Add(PurchaseCount);
            panel5.Controls.Add(label6);
            panel5.Location = new Point(24, 485);
            panel5.Name = "panel5";
            panel5.Size = new Size(388, 172);
            panel5.TabIndex = 0;
            // 
            // PurchaseCount
            // 
            PurchaseCount.AutoSize = true;
            PurchaseCount.Font = new Font("LEMON MILK Medium", 16.2F, FontStyle.Bold);
            PurchaseCount.ForeColor = Color.Black;
            PurchaseCount.Location = new Point(23, 79);
            PurchaseCount.Name = "PurchaseCount";
            PurchaseCount.Size = new Size(38, 40);
            PurchaseCount.TabIndex = 0;
            PurchaseCount.Text = "0";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("LEMON MILK Medium", 16.2F, FontStyle.Bold);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(23, 31);
            label6.Name = "label6";
            label6.Size = new Size(274, 40);
            label6.TabIndex = 0;
            label6.Text = "Total Purchase";
            // 
            // panel6
            // 
            panel6.BackColor = SystemColors.HotTrack;
            panel6.Controls.Add(TotalPurchaseCount);
            panel6.Controls.Add(label5);
            panel6.Location = new Point(489, 485);
            panel6.Name = "panel6";
            panel6.Size = new Size(388, 172);
            panel6.TabIndex = 0;
            // 
            // TotalPurchaseCount
            // 
            TotalPurchaseCount.AutoSize = true;
            TotalPurchaseCount.Font = new Font("LEMON MILK Medium", 16.2F, FontStyle.Bold);
            TotalPurchaseCount.ForeColor = Color.White;
            TotalPurchaseCount.Location = new Point(25, 79);
            TotalPurchaseCount.Name = "TotalPurchaseCount";
            TotalPurchaseCount.Size = new Size(38, 40);
            TotalPurchaseCount.TabIndex = 0;
            TotalPurchaseCount.Text = "0";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("LEMON MILK Medium", 16.2F, FontStyle.Bold);
            label5.ForeColor = Color.White;
            label5.Location = new Point(25, 31);
            label5.Name = "label5";
            label5.Size = new Size(278, 40);
            label5.TabIndex = 0;
            label5.Text = "Today Purchase";
            // 
            // DashBoard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(901, 669);
            Controls.Add(panel6);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "DashBoard";
            Text = "DashBoard";
            Load += DashBoard_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private Panel panel5;
        private Panel panel6;
        private Label label1;
        private Label SalesCount;
        private Label TodaySalesCount;
        private Label label2;
        private Label ProfitCount;
        private Label label3;
        private Label label4;
        private Label PurchaseCount;
        private Label label6;
        private Label label5;
        private Label TodayProfitCount;
        private Label TotalPurchaseCount;
    }
}