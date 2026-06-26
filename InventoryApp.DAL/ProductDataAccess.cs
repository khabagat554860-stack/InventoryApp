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

        public List<Product> GetAllProducts()
        {
            List<Product> products = [];

            using (var connection = new SqlConnection(_connectionString))
            {

                var query = "Select * from Products";
                var command = new SqlCommand(query, connection);

                connection.Open();

                using (var dataReader = command.ExecuteReader())
                {
                   while (dataReader.Read())
                    {
                        var product = new Product
                        {
                            ProductId = (int)dataReader["ProductID"],
                            ProductName = dataReader["ProductName"] as string,
                            Price = (decimal)dataReader["Price"],
                            StockQuantity = (int)dataReader["StockQuantity"]
                        };

                        products.Add(product);
                    }
                }
            }
            return products;
        }
    }
}
