using Microsoft.AspNetCore.Mvc;
using MVC_Learning.Dto;
using MVC_Learning.Services;

namespace MVC_Learning.Controllers
{
    public class ProductsController : Controller
    {
        Iproduct _product;

        public ProductsController(Iproduct product)
        {
            _product = product;
        }
        
        public async Task<IActionResult> GetAll()
        {
            return View(await _product.GetAllAsync());
        }
        public async Task<IActionResult> GetById(Guid id)
        {
            return View(await _product.GetAllById(id));
        }
        [HttpGet]
        public async Task<IActionResult> AddProduct()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddProduct(ProductDto product)
        {
            var res = await _product.AddProduct(product);
            return View();
        }
        public async Task<IActionResult> UpdateProduct(ProductDto product,Guid id)
        {
            var res=await _product.UpdateProduct(product, id);
            return View();
        }
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            return View(await _product.DeleteProduct(id));
        }

    }
}
