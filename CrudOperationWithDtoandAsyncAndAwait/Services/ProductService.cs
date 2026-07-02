using AutoMapper;
using CrudOperationWithDtoandAsyncAndAwait.DTO;
using CrudOperationWithDtoandAsyncAndAwait.Models;
using CrudOperationWithDtoandAsyncAndAwait.Services.IServices;
using Microsoft.EntityFrameworkCore;

namespace CrudOperationWithDtoandAsyncAndAwait.Services
{
    public class ProductService : IProductService
    {

        private readonly CrudOpeartionContext _context;
        private readonly IMapper _mapper;
        public ProductService(CrudOpeartionContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<ProductGetDto> Create(ProductCreateDto productCreateDto)
        {
            // Map the ProductCreateDto to Product domain model
            var product = _mapper.Map<Product>(productCreateDto);
            // Add the product to the database
             _context.Products.Add(product);
            await _context.SaveChangesAsync();
            // Map the product to ProductGetDto and return it
           
            return _mapper.Map<ProductGetDto>(product);
        }

        public async Task<bool> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return false;
            }
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }

        public async  Task<IEnumerable<ProductGetDto>> GetAll()
        {
            var products = await _context.Products.ToListAsync();
            var productGetDtos = _mapper.Map<IEnumerable<ProductGetDto>>(products);
            return productGetDtos;
        }

        public async Task<ProductGetDto> GetById(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return null;

            }
            var productGetDto = _mapper.Map<ProductGetDto>(product);

            return productGetDto;
        }

        public async Task<ProductGetDto> Update(ProductUpdateDto productUpdateDto)
        {
            var product = await _context.Products.FindAsync(productUpdateDto.Id);
            if (product == null)
            {
                return null;
            }
            _mapper.Map(productUpdateDto, product);
            await _context.SaveChangesAsync();
            var productGetDto = _mapper.Map<ProductGetDto>(product);
            return productGetDto;
        }
    }
}
