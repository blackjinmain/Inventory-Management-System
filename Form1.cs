using System.Data.SQLite;

namespace IMS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadDashboard();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void LoadFormProduct()
        {
            products formproduct = new products();
            formproduct.TopLevel = false;
            formproduct.FormBorderStyle = FormBorderStyle.None;
            formproduct.Dock = DockStyle.Fill;
            ProductsPanel.Controls.Clear();
            ProductsPanel.Controls.Add(formproduct);
            formproduct.Show();
        }
        private void ProductsButton_Click(object sender, EventArgs e)
        {
            LoadFormProduct();
        }
        private void LoadDashboard()
        {
            DashBoard DashBoard = new DashBoard();
            DashBoard.TopLevel = false;
            DashBoard.FormBorderStyle = FormBorderStyle.None;
            DashBoard.Dock = DockStyle.Fill;
            ProductsPanel.Controls.Clear();
            ProductsPanel.Controls.Add(DashBoard);
            DashBoard.Show();
        }
        private void LoadFormSupplier()
        {
            Supplier formsupplier = new Supplier();
            formsupplier.TopLevel = false;
            formsupplier.FormBorderStyle = FormBorderStyle.None;
            formsupplier.Dock = DockStyle.Fill;
            ProductsPanel.Controls.Clear();
            ProductsPanel.Controls.Add(formsupplier);
            formsupplier.Show();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            LoadFormSupplier();
        }
        private void LoadFormPurchase()
        {
            Purchases formpurchase = new Purchases();
            formpurchase.TopLevel = false;
            formpurchase.FormBorderStyle = FormBorderStyle.None;
            formpurchase.Dock = DockStyle.Fill;
            ProductsPanel.Controls.Clear();
            ProductsPanel.Controls.Add(formpurchase);
            formpurchase.Show();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            LoadFormPurchase();
        }
        private void LoadFormSales()
        {
            Sales formsales = new Sales();
            formsales.TopLevel = false;
            formsales.FormBorderStyle = FormBorderStyle.None;
            formsales.Dock = DockStyle.Fill;
            ProductsPanel.Controls.Clear();
            ProductsPanel.Controls.Add(formsales);
            formsales.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            LoadFormSales();
        }

        private void LoadFormCategories()
        {
            Categories formcategories = new Categories();
            formcategories.TopLevel = false;
            formcategories.FormBorderStyle = FormBorderStyle.None;
            formcategories.Dock = DockStyle.Fill;
            ProductsPanel.Controls.Clear();
            ProductsPanel.Controls.Add(formcategories);
            formcategories.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            LoadFormCategories();
        }

        private void LoadFormAdmin()
        {
            Admin formadmin = new Admin();
            formadmin.TopLevel = false;
            formadmin.FormBorderStyle = FormBorderStyle.None;
            formadmin.Dock = DockStyle.Fill;
            ProductsPanel.Controls.Clear();
            ProductsPanel.Controls.Add(formadmin);
            formadmin.Show();
        }
        private void button6_Click(object sender, EventArgs e)
        {
            LoadFormAdmin();
        }

        private void LogoutButton_Click(object sender, EventArgs e)
        {
            Loginform loginform = new Loginform();
            loginform.Show();
            this.Hide();
        }

        private void Dashboardbtn_Click(object sender, EventArgs e)
        {
            LoadDashboard();

        }

        private void ProductsPanel_Paint(object sender, PaintEventArgs e)
        {


        }
        private void ExitApplication()
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit the application?",
                "Exit Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ExitApplication();
        }
    }
}
