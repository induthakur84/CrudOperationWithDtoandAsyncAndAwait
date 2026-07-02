using CrudOperationWithDtoandAsyncAndAwait.DTO;
using System.Collections;

namespace CrudOperationWithDtoandAsyncAndAwait.Services.IServices
{
    // [AddScoped]
    //[AddTransient]
    //[AddSingleton]    
    public interface IProductService
    {
         Task<IEnumerable<ProductGetDto>> GetAll();

         Task<ProductGetDto> GetById(int id);

         Task<ProductGetDto> Create(ProductCreateDto productCreateDto);

         Task<ProductGetDto> Update(ProductUpdateDto productUpdateDto);

         Task<bool> Delete(int id);

    }
}
