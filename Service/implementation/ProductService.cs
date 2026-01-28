using Product_Management.Dto.Product;
using Product_Management.Model;
using Product_Management.Repository.Interface;
using Product_Management.service.Interface;


namespace Product_Management.API.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllAsync()
        {
            var products = await _productRepository.GetAllActiveAsync();

            return products.Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Category = p.Category
            });
        }

        public async Task CreateAsync(ProductCreateDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Category = dto.Category,
                IsActive = true,
                Date = DateTime.UtcNow
            };

            await _productRepository.AddAsync(product);
            await _productRepository.SaveAsync();
        }

        public async Task UpdateAsync(int id, ProductUpdateDto dto)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                throw new Exception("Product not found");

            product.Name = dto.Name;
            product.Price = dto.Price;
            product.Category = dto.Category;
            product.IsActive = dto.IsActive;

            await _productRepository.UpdateAsync(product);
            await _productRepository.SaveAsync();
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return false;

            product.IsActive = false;

            await _productRepository.UpdateAsync(product);
            await _productRepository.SaveAsync();

            return true;
        }
    }
}
