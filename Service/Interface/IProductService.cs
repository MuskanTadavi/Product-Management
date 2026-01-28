using Product_Management.Dto.Product;


namespace Product_Management.service.Interface
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponseDto>> GetAllAsync();
        Task CreateAsync(ProductCreateDto dto);
        Task UpdateAsync(int id, ProductUpdateDto dto);
        Task<bool> SoftDeleteAsync(int id);
    }
}
