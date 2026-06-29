using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryApp.Models;
using Microsoft.Data.SqlClient;

namespace InventoryApp.DAL
{
   public class ProductDataAccess
    {
        private readonly string _connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=InventoryDb;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";

        //C - Create (CRUD)
        public void AddProduct(Product product)
        {
            using (var connection = new SqlConnection(_connectionString))
            {

                var query = "insert into Product (ProductName, Price, StockQuantity) values (@ProductName, @Price, @StockQuantity)";
                var command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@ProductName", product.ProductName);
                command.Parameters.AddWithValue("@Price", product.Price);
                command.Parameters.AddWithValue("@StockQuantity", product.StockQuantity);

                connection.Open();

                command.ExecuteNonQuery();
            }
        }
        
        //R - Read (CRUD)
        public List<Product> GetAllProducts(string filter = "")
        {
            List<Product> products = [];

            using (var connection = new SqlConnection(_connectionString))
            {

                var query = "Select * from Product order by ProductId desc";
                var command = new SqlCommand(query, connection);

                connection.Open();

                using (var dataReader = command.ExecuteReader())
                {
                   while (dataReader.Read())
                    {
                        var product = new Product
                        {
                            ProductId = (int)dataReader["ProductId"],
                            ProductName = dataReader["ProductName"] as string,
                            Price = (decimal)dataReader["Price"],
                            StockQuantity = (int)dataReader["StockQuantity"]
                        };

                        products.Add(product);
                    }
                }
            }

            if(!string.IsNullOrEmpty(filter))
            {
                products = products.Where(p => p.ProductName.ToLower().Contains(filter) ||
                        p.ProductName.ToUpper().Contains(filter) ||
                        p.Price.ToString().Contains(filter) ||
                        p.ProductId.ToString().Contains(filter)||
                        p.StockQuantity.ToString().Contains(filter))
                    .ToList();
            }

            return products;
        }

        //U - Update (CRUD)
        public void UpdateProduct(Product product)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var query = "Update Product set ProductName = @ProductName, Price = @Price, StockQuantity = @StockQuantity where ProductId = @ProductId";
                var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ProductId", product.ProductId);
                command.Parameters.AddWithValue("@ProductName", product.ProductName);
                command.Parameters.AddWithValue("@Price", product.Price);
                command.Parameters.AddWithValue("@StockQuantity", product.StockQuantity);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        //D - Delete (CRUD)
        public void DeleteProduct(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var query = "Delete from Product where ProductId = @ProductId";
                var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ProductId", id);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
