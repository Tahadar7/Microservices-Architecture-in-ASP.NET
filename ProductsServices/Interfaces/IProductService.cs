using GenericResponse;
using ProductsServices.DTO;

namespace ProductsServices.Interfaces
{
    public interface IProductService
    {
        Task<Result<string>> CreateProduct(ProductCreateDTO dto);
        Task<Result<ProductDTO>> GetProductById(int id);
        Task<Result<string>> UpdateProduct(int id, ProductUpdateDTO dto);
        Task<Result<string>> DeleteProduct(int id);
        Task<Result<List<ProductDTO>>> GetAllProducts();
    }
}
