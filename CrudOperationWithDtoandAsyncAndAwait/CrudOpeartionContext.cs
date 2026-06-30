using CrudOperationWithDtoandAsyncAndAwait.Models;
using Microsoft.EntityFrameworkCore;

namespace CrudOperationWithDtoandAsyncAndAwait
{
    public class CrudOpeartionContext:DbContext
    {
        public CrudOpeartionContext(DbContextOptions<CrudOpeartionContext> options) : base(options) { } 
        public DbSet<Product> Products { get; set; }
    }
}
