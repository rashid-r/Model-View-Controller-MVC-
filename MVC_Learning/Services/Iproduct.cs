using MVC_Learning.Dto;
using MVC_Learning.Models;

namespace MVC_Learning.Services
{
    public interface Iproduct
    {
        Task<ResponseDto> AddProduct(ProductDto product);
        Task<ResponseDto> UpdateProduct(ProductDto product, Guid id);
        Task<ProductDto> GetAllById(Guid id);
        Task<List<ProductEntity>> GetAllAsync();
        Task<ResponseDto> DeleteProduct(Guid id);
    }
}
