using InventoryApp.Services;

namespace InventoryApp
{
    public partial class Form1 : Form
    {
        private readonly ProductService productService;
        public Form1()
        {
            productService = new ProductService();
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var products = productService.GetAll();
            dataGridView1.DataSource = products;
        }
    }
}
