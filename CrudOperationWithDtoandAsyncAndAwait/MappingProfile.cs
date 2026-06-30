using AutoMapper;
using CrudOperationWithDtoandAsyncAndAwait.DTO;
using CrudOperationWithDtoandAsyncAndAwait.Models;

namespace CrudOperationWithDtoandAsyncAndAwait
{
    public class MappingProfile :Profile
    {

        public MappingProfile() {



            //we are getting from product domain table and we can pass data

            //to product domain table to productgetdto 
            CreateMap<Product, ProductGetDto>().ForMember(dest =>dest.AbcName,
              opt=>opt.MapFrom(src=>src.Name));


            //when we add new record
            // then we can get data from the request dto and pass to domain model prouct

            CreateMap<ProductCreateDto, Product>();


            CreateMap<ProductUpdateDto, Product>();
        
        }
    }
}
