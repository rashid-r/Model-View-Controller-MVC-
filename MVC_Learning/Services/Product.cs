using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using MVC_Learning.Auto_Mapper;
using MVC_Learning.Db_Context;
using MVC_Learning.Dto;
using MVC_Learning.Models;

namespace MVC_Learning.Services
{
    public class Product : Iproduct
    {
        AppDbContext _dbContext;
        IMapper _mapper;

        public Product(AppDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<ResponseDto> AddProduct(ProductDto product) {

            try
            {
                var map = _mapper.Map<ProductEntity>(product);
                await _dbContext.AddAsync(map);
                await _dbContext.SaveChangesAsync();
                return new ResponseDto { Message = "Product Added Successfully" };
            }
            catch (Exception ex) 
            {
                throw new Exception ($"Error Occured = {ex.Message}", ex);
            }
            
        }
        public async Task<ResponseDto> UpdateProduct(ProductDto product,Guid id)
        {
            try
            {
                var pro = await _dbContext.Products.FirstOrDefaultAsync(x => x.Id == id);
                if (pro != null)
                {
                    var map = _mapper.Map<ProductEntity>(product);
                    await _dbContext.SaveChangesAsync();
                    return new ResponseDto { Message = "Product Updated Successfully" };
                }
                return new ResponseDto { Message = "Enter A Valid Product Id" };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error Occured = {ex.Message}", ex);
            }
        }
        public async Task<ProductDto> GetAllById(Guid id)
        {
            try
            {
                var pro = _dbContext.Products.FirstOrDefault(x => x.Id == id);
                if(pro == null)
                {
                    throw new ArgumentNullException("Enter A Valid Id");
                }
                return _mapper.Map<ProductDto>(pro);
            }
            catch(Exception ex)
            {
                throw new Exception($"Error Occured = {ex.Message}", ex);
            }
        }
        public async Task<List<ProductEntity>> GetAllAsync()
        {
            return await _dbContext.Products.ToListAsync();
        }
        public async Task<ResponseDto> DeleteProduct(Guid id)
        {
            var pro = await _dbContext.Products.FirstOrDefaultAsync(x=>x.Id==id);
            if(pro != null)
            {
                _dbContext.Products.Remove(pro);
                await _dbContext.SaveChangesAsync();
                return new ResponseDto { Message = "Product Deleted Successfully" };
            }
            return new ResponseDto { Message = "Enter A Valid Id" };
        }
    }
}
