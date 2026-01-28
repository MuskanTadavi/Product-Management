
using Product_Management.Model;

namespace Product_Management.Repository.Interface
{
    public interface IProductRepository
    {
        //ienumerabke used for read
        Task<IEnumerable<Product>> GetAllActiveAsync();
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task SaveAsync();
    }
}
