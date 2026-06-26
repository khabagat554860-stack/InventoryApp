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
        public List<Product> GetAll() => productDataAccess.GetAllProducts();
    }
}
