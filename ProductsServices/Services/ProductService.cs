using GenericResponse;
using Microsoft.EntityFrameworkCore;
using ProductsServices.Data;
using ProductsServices.DTO;
using ProductsServices.Entities;
using ProductsServices.Interfaces;

namespace ProductsServices.Services
{
    public class ProductService(ProductDbContext context) : IProductService
    {
        public async Task<Result<string>> CreateProduct(ProductCreateDTO dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.ProductName) || dto.Price <= 0 || dto.StockQuantity < 0)
            {
                return Result<string>.Failure("Invalid product data", 400);  // Bad Request
            }

            var product = new Product
            {
                ProductName = dto.ProductName,
                Price = dto.Price,
                Description = dto.Description,
                CreatedDate = DateTime.UtcNow,
                StockQuantity = dto.StockQuantity
            };

            context.Products.Add(product);
            await context.SaveChangesAsync();

            return Result<string>.Success(product.ProductId.ToString(), "Product created successfully", 201);  // Created
        }
        public async Task<Result<ProductDTO>> GetProductById(int id)
        {
            if (id <= 0)
            {
                return Result<ProductDTO>.Failure("Invalid product ID", 400);  // Bad Request
            }

            var product = await context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductId == id);
            if (product == null)
            {
                return Result<ProductDTO>.Failure("Product not found", 404);  // Not Found
            }
            var productdata = new ProductDTO
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Price = product.Price,
                Description = product.Description,
                UpdatedDate = product.UpdatedDate,
                CreatedDate = product.CreatedDate,
                StockQuantity = product.StockQuantity
            };
            return Result<ProductDTO>.Success(productdata, "Product retrieved successfully", 200);  // OK
        }
        public async Task<Result<string>> UpdateProduct(int id, ProductUpdateDTO dto)
        {
            if (id <= 0)
                return Result<string>.Failure("Invalid product ID", 400);

            if (dto.Price.HasValue && dto.Price <= 0)
                return Result<string>.Failure("Price must be greater than 0", 400);

            if (dto.StockQuantity.HasValue && dto.StockQuantity < 0)
                return Result<string>.Failure("Stock cannot be negative", 400);

            if (dto.ProductName == null &&
                dto.Description == null &&
                !dto.Price.HasValue &&
                !dto.StockQuantity.HasValue)
            {
                return Result<string>.Failure("No fields provided to update", 400);
            }

            var product = await context.Products.FindAsync(id);

            if (product == null)
                return Result<string>.Failure("Product not found", 404);

            product.ProductName = string.IsNullOrWhiteSpace(dto.ProductName)
                ? product.ProductName
                : dto.ProductName;

            product.Description = string.IsNullOrWhiteSpace(dto.Description)
                ? product.Description
                : dto.Description;

            if (dto.Price.HasValue)
                product.Price = dto.Price.Value;

            if (dto.StockQuantity.HasValue)
                product.StockQuantity = dto.StockQuantity.Value;

            product.UpdatedDate = DateTime.UtcNow;

            context.Products.Update(product);

            await context.SaveChangesAsync();

            return Result<string>.Success(product.ProductId.ToString(), "Product updated successfully", 200);
        }
        public async Task<Result<string>> DeleteProduct(int id)
        {
            if (id <= 0)
            {
                return Result<string>.Failure("Invalid product ID", 400);  // Bad Request
            }

            var product = await context.Products.FindAsync(id);
            if (product == null)
            {
                return Result<string>.Failure("Product not found", 404);  // Not Found
            }

            context.Products.Remove(product);
            await context.SaveChangesAsync();
            return Result<string>.Success(product.ProductId.ToString(), "Product deleted successfully", 200);  // OK
        }

    public async Task<Result<List<ProductDTO>>> GetAllProducts()
        {
            var productlist = await context.Products.AsNoTracking().Select(p => new ProductDTO
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                Price = p.Price,
                Description = p.Description,
                UpdatedDate = p.UpdatedDate,
                CreatedDate = p.CreatedDate,
                StockQuantity = p.StockQuantity
            }).ToListAsync();
            
            return Result<List<ProductDTO>>.Success(productlist, "Products retrieved successfully", 200);  // OK
        }
    }
}
