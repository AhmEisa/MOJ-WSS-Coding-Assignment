using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Moq;
using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Application.Exceptions;
using ProductManagementSystem.Application.Mappers;
using ProductManagementSystem.Application.Repositories;
using ProductManagementSystem.Application.Services;
using ProductManagementSystem.Domain.Entities;
using ProductManagementSystem.Domain.Enums;
using Xunit;

namespace ProductManagementSystem.Tests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _mockProductRepository;
        private readonly Mock<ISupplierRepository> _mockSupplierRepository;
        private readonly Mock<IMapper<Product, ProductDto>> _mockProductMapper;
        private readonly Mock<IMapper<Supplier, SupplierDto>> _mockSupplierMapper;
        private readonly ProductService _productService;

        public ProductServiceTests()
        {
            _mockProductRepository = new Mock<IProductRepository>();
            _mockSupplierRepository = new Mock<ISupplierRepository>();
            _mockProductMapper = new Mock<IMapper<Product, ProductDto>>();
            _mockSupplierMapper = new Mock<IMapper<Supplier, SupplierDto>>();
            _productService = new ProductService(
                _mockProductRepository.Object,
                _mockSupplierRepository.Object,
                new Mock<IUnitOfWork>().Object,
                _mockProductMapper.Object);
        }

        [Fact]
        public async Task GetAllProductsAsync_ShouldReturnAllProducts()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Product 1" },
                new Product { Id = 2, Name = "Product 2" }
            };

            var expectedDtos = new List<ProductDto>
            {
                new ProductDto { Id = 1, Name = "Product 1" },
                new ProductDto { Id = 2, Name = "Product 2" }
            };

            _mockProductRepository.Setup(r => r.GetAllWithSupplierAsync())
                .ReturnsAsync(products);

            _mockProductMapper.Setup(m => m.MapToDto(It.IsAny<Product>()))
                .Returns<Product>(p => expectedDtos.First(dto => dto.Id == p.Id));

            // Act
            var result = await _productService.GetAllProductsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            
            _mockProductRepository.Verify(r => r.GetAllWithSupplierAsync(), Times.Once);
            _mockProductMapper.Verify(m => m.MapToDto(It.IsAny<Product>()), Times.Exactly(2));
        }

        [Fact]
        public async Task GetProductByIdAsync_ShouldReturnProduct_WhenProductExists()
        {
            // Arrange
            var productId = 1;
            var product = new Product { Id = 1, Name = "Test Product" };
            var expectedDto = new ProductDto { Id = 1, Name = "Test Product" };

            _mockProductRepository.Setup(r => r.GetByIdWithSupplierAsync(productId))
                .ReturnsAsync(product);

            _mockProductMapper.Setup(m => m.MapToDto(product))
                .Returns(expectedDto);

            // Act
            var result = await _productService.GetProductByIdAsync(productId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Product", result.Name);
            
            _mockProductRepository.Verify(r => r.GetByIdWithSupplierAsync(productId), Times.Once);
            _mockProductMapper.Verify(m => m.MapToDto(product), Times.Once);
        }

        [Fact]
        public async Task GetProductByIdAsync_ShouldReturnNull_WhenProductDoesNotExist()
        {
            // Arrange
            var productId = 999;

            _mockProductRepository.Setup(r => r.GetByIdWithSupplierAsync(productId))
                .ReturnsAsync((Product)null);

            // Act
            var result = await _productService.GetProductByIdAsync(productId);

            // Assert
            Assert.Null(result);
            
            _mockProductRepository.Verify(r => r.GetByIdWithSupplierAsync(productId), Times.Once);
            _mockProductMapper.Verify(m => m.MapToDto(It.IsAny<Product>()), Times.Never);
        }

        [Fact]
        public async Task CreateProductAsync_ShouldCreateProductSuccessfully()
        {
            // Arrange
            var productDto = new ProductDto
            {
                Name = "New Product",
                QuantityPerUnit = QuantityPerUnit.Box,
                ReorderLevel = 10,
                SupplierId = 1,
                UnitPrice = 25.99m,
                UnitsInStock = 100,
                UnitsOnOrder = 0
            };

            var product = new Product
            {
                Id = 1,
                Name = "New Product",
                QuantityPerUnit = QuantityPerUnit.Box,
                ReorderLevel = 10,
                SupplierId = 1,
                UnitPrice = 25.99m,
                UnitsInStock = 100,
                UnitsOnOrder = 0
            };

            var createdProduct = new Product
            {
                Id = 1,
                Name = "New Product",
                QuantityPerUnit = QuantityPerUnit.Box,
                ReorderLevel = 10,
                SupplierId = 1,
                UnitPrice = 25.99m,
                UnitsInStock = 100,
                UnitsOnOrder = 0
            };

            var expectedDto = new ProductDto
            {
                Id = 1,
                Name = "New Product",
                QuantityPerUnit = QuantityPerUnit.Box,
                ReorderLevel = 10,
                SupplierId = 1,
                UnitPrice = 25.99m,
                UnitsInStock = 100,
                UnitsOnOrder = 0
            };

            _mockProductRepository.Setup(r => r.AddAsync(It.IsAny<Product>()))
                .ReturnsAsync(product);

            _mockProductRepository.Setup(r => r.GetByIdWithSupplierAsync(product.Id))
                .ReturnsAsync(createdProduct);

            _mockProductMapper.Setup(m => m.MapToDto(createdProduct))
                .Returns(expectedDto);

            // Act
            var result = await _productService.CreateProductAsync(productDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("New Product", result.Name);
            Assert.Equal(25.99m, result.UnitPrice);
            
            _mockProductRepository.Verify(r => r.AddAsync(It.Is<Product>(p => 
                p.Name == "New Product" && 
                p.QuantityPerUnit == QuantityPerUnit.Box)), Times.Once);
            _mockProductRepository.Verify(r => r.GetByIdWithSupplierAsync(product.Id), Times.Once);
            _mockProductMapper.Verify(m => m.MapToDto(createdProduct), Times.Once);
        }

        [Fact]
        public async Task CreateProductAsync_ShouldThrowException_WhenCreatedProductIsNull()
        {
            // Arrange
            var productDto = new ProductDto
            {
                Name = "New Product",
                QuantityPerUnit = QuantityPerUnit.Box,
                ReorderLevel = 10,
                SupplierId = 1,
                UnitPrice = 25.99m,
                UnitsInStock = 100,
                UnitsOnOrder = 0
            };

            var product = new Product { Id = 1, Name = "New Product" };

            _mockProductRepository.Setup(r => r.AddAsync(It.IsAny<Product>()))
                .ReturnsAsync(product);

            _mockProductRepository.Setup(r => r.GetByIdWithSupplierAsync(product.Id))
                .ReturnsAsync((Product)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _productService.CreateProductAsync(productDto));

            Assert.Equal("Failed to create product", exception.Message);
        }

        [Fact]
        public async Task UpdateProductAsync_ShouldUpdateProductSuccessfully()
        {
            // Arrange
            var productId = 1;
            var productDto = new ProductDto
            {
                Id = 1,
                Name = "Updated Product",
                QuantityPerUnit = QuantityPerUnit.Kilo,
                ReorderLevel = 15,
                SupplierId = 2,
                UnitPrice = 35.99m,
                UnitsInStock = 150,
                UnitsOnOrder = 10
            };

            var existingProduct = new Product
            {
                Id = 1,
                Name = "Old Product",
                QuantityPerUnit = QuantityPerUnit.Box,
                ReorderLevel = 10,
                SupplierId = 1,
                UnitPrice = 25.99m,
                UnitsInStock = 100,
                UnitsOnOrder = 0
            };

            var updatedProduct = new Product
            {
                Id = 1,
                Name = "Updated Product",
                QuantityPerUnit = QuantityPerUnit.Kilo,
                ReorderLevel = 15,
                SupplierId = 2,
                UnitPrice = 35.99m,
                UnitsInStock = 150,
                UnitsOnOrder = 10
            };

            var expectedDto = new ProductDto
            {
                Id = 1,
                Name = "Updated Product",
                QuantityPerUnit = QuantityPerUnit.Kilo,
                ReorderLevel = 15,
                SupplierId = 2,
                UnitPrice = 35.99m,
                UnitsInStock = 150,
                UnitsOnOrder = 10
            };

            _mockProductRepository.Setup(r => r.GetByIdAsync(productId))
                .ReturnsAsync(existingProduct);

            _mockProductRepository.Setup(r => r.GetByIdWithSupplierAsync(productId))
                .ReturnsAsync(updatedProduct);

            _mockProductMapper.Setup(m => m.MapToDto(updatedProduct))
                .Returns(expectedDto);

            // Act
            var result = await _productService.UpdateProductAsync(productId, productDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Updated Product", result.Name);
            Assert.Equal(35.99m, result.UnitPrice);
            Assert.Equal(QuantityPerUnit.Kilo, result.QuantityPerUnit);
            
            _mockProductRepository.Verify(r => r.GetByIdAsync(productId), Times.Once);
            _mockProductRepository.Verify(r => r.GetByIdWithSupplierAsync(productId), Times.Once);
            _mockProductMapper.Verify(m => m.MapToDto(updatedProduct), Times.Once);
        }

        [Fact]
        public async Task UpdateProductAsync_ShouldThrowNotFoundException_WhenProductDoesNotExist()
        {
            // Arrange
            var productId = 999;
            var productDto = new ProductDto { Name = "Updated Product" };

            _mockProductRepository.Setup(r => r.GetByIdAsync(productId))
                .ReturnsAsync((Product)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ProductNotFoundException>(
                () => _productService.UpdateProductAsync(productId, productDto));

            Assert.Equal($"Product with ID {productId} not found", exception.Message);
        }

        [Fact]
        public async Task UpdateProductAsync_ShouldThrowException_WhenUpdatedProductIsNull()
        {
            // Arrange
            var productId = 1;
            var productDto = new ProductDto { Name = "Updated Product" };

            var existingProduct = new Product { Id = 1, Name = "Old Product" };

            _mockProductRepository.Setup(r => r.GetByIdAsync(productId))
                .ReturnsAsync(existingProduct);

            _mockProductRepository.Setup(r => r.GetByIdWithSupplierAsync(productId))
                .ReturnsAsync((Product)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _productService.UpdateProductAsync(productId, productDto));

            Assert.Equal("Failed to update product", exception.Message);
        }

        [Fact]
        public async Task DeleteProductAsync_ShouldDeleteProductSuccessfully()
        {
            // Arrange
            var productId = 1;
            var existingProduct = new Product { Id = 1, Name = "Test Product" };

            _mockProductRepository.Setup(r => r.GetByIdAsync(productId))
                .ReturnsAsync(existingProduct);

            // Act
            await _productService.DeleteProductAsync(productId);

            // Assert
            _mockProductRepository.Verify(r => r.GetByIdAsync(productId), Times.Once);
            _mockProductRepository.Verify(r => r.DeleteAsync(productId), Times.Once);
        }

        [Fact]
        public async Task DeleteProductAsync_ShouldThrowNotFoundException_WhenProductDoesNotExist()
        {
            // Arrange
            var productId = 999;

            _mockProductRepository.Setup(r => r.GetByIdAsync(productId))
                .ReturnsAsync((Product)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ProductNotFoundException>(
                () => _productService.DeleteProductAsync(productId));

            Assert.Equal($"Product with ID {productId} not found", exception.Message);
        }

        [Fact]
        public async Task GetProductsNeedingReorderAsync_ShouldReturnProductsBelowReorderLevel()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Low Stock 1", UnitsInStock = 5, ReorderLevel = 10 },
                new Product { Id = 2, Name = "Low Stock 2", UnitsInStock = 8, ReorderLevel = 15 }
            };

            var expectedDtos = new List<ProductDto>
            {
                new ProductDto { Id = 1, Name = "Low Stock 1", UnitsInStock = 5, ReorderLevel = 10 },
                new ProductDto { Id = 2, Name = "Low Stock 2", UnitsInStock = 8, ReorderLevel = 15 }
            };

            _mockProductRepository.Setup(r => r.GetProductsNeedingReorderAsync())
                .ReturnsAsync(products);

            _mockProductMapper.Setup(m => m.MapToDto(It.IsAny<Product>()))
                .Returns<Product>(p => expectedDtos.First(dto => dto.Id == p.Id));

            // Act
            var result = await _productService.GetProductsNeedingReorderAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            
            _mockProductRepository.Verify(r => r.GetProductsNeedingReorderAsync(), Times.Once);
            _mockProductMapper.Verify(m => m.MapToDto(It.IsAny<Product>()), Times.Exactly(2));
        }

        [Fact]
        public async Task GetProductWithMinimumOrdersAsync_ShouldReturnProductWithLowestOrders()
        {
            // Arrange
            var product = new Product { Id = 1, Name = "Min Orders Product", UnitsOnOrder = 0 };
            var expectedDto = new ProductDto { Id = 1, Name = "Min Orders Product", UnitsOnOrder = 0 };

            _mockProductRepository.Setup(r => r.GetProductWithMinimumOrdersAsync())
                .ReturnsAsync(product);

            _mockProductMapper.Setup(m => m.MapToDto(product))
                .Returns(expectedDto);

            // Act
            var result = await _productService.GetProductWithMinimumOrdersAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Min Orders Product", result.Name);
            Assert.Equal(0, result.UnitsOnOrder);
            
            _mockProductRepository.Verify(r => r.GetProductWithMinimumOrdersAsync(), Times.Once);
            _mockProductMapper.Verify(m => m.MapToDto(product), Times.Once);
        }

        [Fact]
        public async Task GetProductWithMinimumOrdersAsync_ShouldReturnNull_WhenNoProductsExist()
        {
            // Arrange
            _mockProductRepository.Setup(r => r.GetProductWithMinimumOrdersAsync())
                .ReturnsAsync((Product)null);

            // Act
            var result = await _productService.GetProductWithMinimumOrdersAsync();

            // Assert
            Assert.Null(result);
            
            _mockProductRepository.Verify(r => r.GetProductWithMinimumOrdersAsync(), Times.Once);
            _mockProductMapper.Verify(m => m.MapToDto(It.IsAny<Product>()), Times.Never);
        }
    }
} 