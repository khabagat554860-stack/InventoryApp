using InventoryApp.Models;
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

        // hello 
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            var products = productService.GetAll(textBox1.Text.Trim());
            dataGridView1.DataSource = products;
        }

        private void buttonCreate_Click(object sender, EventArgs e)
        {
            try
            {
                var product = new Product();
                product.ProductName = textBoxName.Text.Trim();
                product.Price = decimal.Parse(textBoxPrice.Text.Trim());
                product.StockQuantity = int.Parse(textBoxQty.Text.Trim());

                if (Convert.ToDecimal(textBoxPrice.Text.Trim()) <= 0)
                {
                    MessageBox.Show("Price must be greater than 0.");
                    return;
                }

                if (Convert.ToInt32(textBoxQty.Text.Trim()) < 0)
                {
                    MessageBox.Show("Stock Quantity cannot be negative.");
                    return;
                }

                productService.AddProduct(product);

                MessageBox.Show("Product added successfully!");

                Form1_Load(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxId.Text))
            {
                MessageBox.Show("Please select a product to delete.");
                return;
            }
            var productId = int.Parse(textBoxId.Text);
            productService.DeleteProduct(productId);
            MessageBox.Show("Product deleted successfully!");
            Form1_Load(sender, e);
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var product = new Product
            {
                ProductId = int.Parse(dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString()),
                ProductName = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString(),
                Price = decimal.Parse(dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString()),
                StockQuantity = int.Parse(dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString())
            };

            textBoxId.Text = product.ProductId.ToString();
            textBoxName.Text = product.ProductName;
            textBoxPrice.Text = product.Price.ToString();
            textBoxQty.Text = product.StockQuantity.ToString();
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if(string.IsNullOrEmpty(textBoxId.Text))
                {
                    MessageBox.Show("Please select a product to update.");
                    return;
                }

                var product = new Product();
                product.ProductId = int.Parse(textBoxId.Text);
                product.ProductName = textBoxName.Text.Trim();
                product.Price = decimal.Parse(textBoxPrice.Text.Trim());
                product.StockQuantity = int.Parse(textBoxQty.Text.Trim());

                if (Convert.ToDecimal(textBoxPrice.Text.Trim()) <= 0)
                {
                    MessageBox.Show("Price must be greater than 0.");
                    return;
                }

                if (Convert.ToInt32(textBoxQty.Text.Trim()) < 0)
                {
                    MessageBox.Show("Stock Quantity cannot be negative.");
                    return;
                }

                productService.UpdateProduct(product);

                MessageBox.Show("Product updated successfully!");

                Form1_Load(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
