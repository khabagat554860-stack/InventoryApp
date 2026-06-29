using InventoryApp.DAL;
using InventoryApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryApp.Services
{
    public class ProductService
    {
        private readonly ProductDataAccess productDataAccess;
        
        public ProductService()
        {
            productDataAccess = new ProductDataAccess();
        }
        //R - READ (CRUD)
        public List<Product> GetAll(string filter = "") => 
                productDataAccess.GetAllProducts(filter);
        public void AddProduct(Product product) => 
                productDataAccess.AddProduct(product);

        public void UpdateProduct(Product product) => 
                productDataAccess.UpdateProduct(product);

        public void DeleteProduct(int productId) => 
                productDataAccess.DeleteProduct(productId);
    }
}
