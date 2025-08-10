using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Application.Handlers;
using ProductManagementSystem.Application.Mappers;
using ProductManagementSystem.Application.Queries;
using ProductManagementSystem.Application.Repositories;
using ProductManagementSystem.Domain.Entities;
using ProductManagementSystem.Domain.Enums;
using Xunit;

namespace ProductManagementSystem.Tests.Handlers
{
    public class GetStatisticsQueryHandlerTests
    {
        private readonly Mock<IProductRepository> _mockProductRepository;
        private readonly Mock<ISupplierRepository> _mockSupplierRepository;
        private readonly Mock<IMapper<Product, ProductDto>> _mockProductMapper;
        private readonly Mock<IMapper<Supplier, SupplierDto>> _mockSupplierMapper;
        private readonly GetStatisticsQueryHandler _handler;

        public GetStatisticsQueryHandlerTests()
        {
            _mockProductRepository = new Mock<IProductRepository>();
            _mockSupplierRepository = new Mock<ISupplierRepository>();
            _mockProductMapper = new Mock<IMapper<Product, ProductDto>>();
            _mockSupplierMapper = new Mock<IMapper<Supplier, SupplierDto>>();
            _handler = new GetStatisticsQueryHandler(
                _mockProductRepository.Object,
                _mockSupplierRepository.Object,
                _mockProductMapper.Object,
                _mockSupplierMapper.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnCompleteStatistics_WhenAllDataExists()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Product 1", UnitsInStock = 5, ReorderLevel = 10 },
                new Product { Id = 2, Name = "Product 2", UnitsInStock = 15, ReorderLevel = 10 },
                new Product { Id = 3, Name = "Product 3", UnitsInStock = 8, ReorderLevel = 10 }
            };

            var suppliers = new List<Supplier>
            {
                new Supplier { Id = 1, Name = "Supplier 1" },
                new Supplier { Id = 2, Name = "Supplier 2" }
            };

            var productsNeedingReorder = new List<Product>
            {
                new Product { Id = 1, Name = "Product 1", UnitsInStock = 5, ReorderLevel = 10 },
                new Product { Id = 3, Name = "Product 3", UnitsInStock = 8, ReorderLevel = 10 }
            };

            var largestSupplier = new Supplier { Id = 1, Name = "Supplier 1" };
            var productWithMinOrders = new Product { Id = 2, Name = "Product 2", UnitsOnOrder = 0 };

            var productDtos = products.Select(p => new ProductDto 
            { 
                Id = p.Id, 
                Name = p.Name, 
                UnitsInStock = p.UnitsInStock,
                UnitsOnOrder = p.UnitsOnOrder,
                ReorderLevel = p.ReorderLevel
            }).ToList();

            var supplierDtos = suppliers.Select(s => new SupplierDto 
            { 
                Id = s.Id, 
                Name = s.Name 
            }).ToList();

            var productsNeedingReorderDtos = productsNeedingReorder.Select(p => new ProductDto 
            { 
                Id = p.Id, 
                Name = p.Name, 
                UnitsInStock = p.UnitsInStock,
                ReorderLevel = p.ReorderLevel
            }).ToList();

            var largestSupplierDto = new SupplierDto { Id = 1, Name = "Supplier 1" };
            var productWithMinOrdersDto = new ProductDto { Id = 2, Name = "Product 2", UnitsOnOrder = 0 };

            _mockProductRepository.Setup(r => r.GetCountAsync()).ReturnsAsync(3);
            _mockSupplierRepository.Setup(r => r.GetCountAsync()).ReturnsAsync(2);
            _mockProductRepository.Setup(r => r.GetProductsNeedingReorderAsync()).ReturnsAsync(productsNeedingReorder);
            _mockSupplierRepository.Setup(r => r.GetLargestSupplierAsync()).ReturnsAsync(largestSupplier);
            _mockSupplierRepository.Setup(r => r.GetProductCountAsync(1)).ReturnsAsync(5);
            _mockProductRepository.Setup(r => r.GetProductWithMinimumOrdersAsync()).ReturnsAsync(productWithMinOrders);

            _mockProductMapper.Setup(m => m.MapToDto(It.IsAny<Product>()))
                .Returns<Product>(p => productDtos.First(dto => dto.Id == p.Id));
            _mockSupplierMapper.Setup(m => m.MapToDto(It.IsAny<Supplier>()))
                .Returns<Supplier>(s => supplierDtos.First(dto => dto.Id == s.Id));

            // Act
            var result = await _handler.Handle(new GetStatisticsQuery(), CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.TotalProducts);
            Assert.Equal(2, result.TotalSuppliers);
            Assert.Equal(2, result.ProductsNeedingReorderCount);
            Assert.Equal(5, result.LargestSupplierProductCount);
            Assert.NotNull(result.ProductsNeedingReorder);
            Assert.Equal(2, result.ProductsNeedingReorder.Count());
            Assert.NotNull(result.LargestSupplier);
            Assert.Equal("Supplier 1", result.LargestSupplier.Name);
            Assert.NotNull(result.ProductWithMinimumOrders);
            Assert.Equal("Product 2", result.ProductWithMinimumOrders.Name);
        }

        [Fact]
        public async Task Handle_ShouldReturnZeroCounts_WhenNoDataExists()
        {
            // Arrange
            _mockProductRepository.Setup(r => r.GetCountAsync()).ReturnsAsync(0);
            _mockSupplierRepository.Setup(r => r.GetCountAsync()).ReturnsAsync(0);
            _mockProductRepository.Setup(r => r.GetProductsNeedingReorderAsync()).ReturnsAsync(new List<Product>());
            _mockSupplierRepository.Setup(r => r.GetLargestSupplierAsync()).ReturnsAsync((Supplier)null);
            _mockProductRepository.Setup(r => r.GetProductWithMinimumOrdersAsync()).ReturnsAsync((Product)null);

            // Act
            var result = await _handler.Handle(new GetStatisticsQuery(), CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.TotalProducts);
            Assert.Equal(0, result.TotalSuppliers);
            Assert.Equal(0, result.ProductsNeedingReorderCount);
            Assert.Equal(0, result.LargestSupplierProductCount);
            Assert.Empty(result.ProductsNeedingReorder);
            Assert.Null(result.LargestSupplier);
            Assert.Null(result.ProductWithMinimumOrders);
        }

        [Fact]
        public async Task Handle_ShouldHandleNullLargestSupplier_WhenNoSuppliersExist()
        {
            // Arrange
            _mockProductRepository.Setup(r => r.GetCountAsync()).ReturnsAsync(0);
            _mockSupplierRepository.Setup(r => r.GetCountAsync()).ReturnsAsync(0);
            _mockProductRepository.Setup(r => r.GetProductsNeedingReorderAsync()).ReturnsAsync(new List<Product>());
            _mockSupplierRepository.Setup(r => r.GetLargestSupplierAsync()).ReturnsAsync((Supplier)null);
            _mockProductRepository.Setup(r => r.GetProductWithMinimumOrdersAsync()).ReturnsAsync((Product)null);

            // Act
            var result = await _handler.Handle(new GetStatisticsQuery(), CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Null(result.LargestSupplier);
            Assert.Equal(0, result.LargestSupplierProductCount);
        }

        [Fact]
        public async Task Handle_ShouldHandleNullProductWithMinOrders_WhenNoProductsExist()
        {
            // Arrange
            _mockProductRepository.Setup(r => r.GetCountAsync()).ReturnsAsync(0);
            _mockSupplierRepository.Setup(r => r.GetCountAsync()).ReturnsAsync(0);
            _mockProductRepository.Setup(r => r.GetProductsNeedingReorderAsync()).ReturnsAsync(new List<Product>());
            _mockSupplierRepository.Setup(r => r.GetLargestSupplierAsync()).ReturnsAsync((Supplier)null);
            _mockProductRepository.Setup(r => r.GetProductWithMinimumOrdersAsync()).ReturnsAsync((Product)null);

            // Act
            var result = await _handler.Handle(new GetStatisticsQuery(), CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Null(result.ProductWithMinimumOrders);
        }

        [Fact]
        public async Task Handle_ShouldReturnCorrectProductsNeedingReorder_WhenSomeProductsNeedReorder()
        {
            // Arrange
            var productsNeedingReorder = new List<Product>
            {
                new Product { Id = 1, Name = "Low Stock Product 1", UnitsInStock = 3, ReorderLevel = 10 },
                new Product { Id = 2, Name = "Low Stock Product 2", UnitsInStock = 7, ReorderLevel = 15 },
                new Product { Id = 3, Name = "Low Stock Product 3", UnitsInStock = 0, ReorderLevel = 5 }
            };

            var productDtos = productsNeedingReorder.Select(p => new ProductDto 
            { 
                Id = p.Id, 
                Name = p.Name, 
                UnitsInStock = p.UnitsInStock,
                ReorderLevel = p.ReorderLevel
            }).ToList();

            _mockProductRepository.Setup(r => r.GetCountAsync()).ReturnsAsync(10);
            _mockSupplierRepository.Setup(r => r.GetCountAsync()).ReturnsAsync(5);
            _mockProductRepository.Setup(r => r.GetProductsNeedingReorderAsync()).ReturnsAsync(productsNeedingReorder);
            _mockSupplierRepository.Setup(r => r.GetLargestSupplierAsync()).ReturnsAsync(new Supplier { Id = 1, Name = "Supplier 1" });
            _mockSupplierRepository.Setup(r => r.GetProductCountAsync(1)).ReturnsAsync(3);
            _mockProductRepository.Setup(r => r.GetProductWithMinimumOrdersAsync()).ReturnsAsync(new Product { Id = 1, Name = "Product 1" });

            _mockProductMapper.Setup(m => m.MapToDto(It.IsAny<Product>()))
                .Returns<Product>(p => productDtos.First(dto => dto.Id == p.Id));

            // Act
            var result = await _handler.Handle(new GetStatisticsQuery(), CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.ProductsNeedingReorderCount);
            Assert.Equal(3, result.ProductsNeedingReorder.Count());
            
            var reorderProducts = result.ProductsNeedingReorder.ToList();
            Assert.Equal("Low Stock Product 1", reorderProducts[0].Name);
            Assert.Equal("Low Stock Product 2", reorderProducts[1].Name);
            Assert.Equal("Low Stock Product 3", reorderProducts[2].Name);
        }

        [Fact]
        public async Task Handle_ShouldReturnCorrectLargestSupplier_WhenSupplierHasMostProducts()
        {
            // Arrange
            var largestSupplier = new Supplier { Id = 3, Name = "Biggest Supplier" };

            _mockProductRepository.Setup(r => r.GetCountAsync()).ReturnsAsync(20);
            _mockSupplierRepository.Setup(r => r.GetCountAsync()).ReturnsAsync(8);
            _mockProductRepository.Setup(r => r.GetProductsNeedingReorderAsync()).ReturnsAsync(new List<Product>());
            _mockSupplierRepository.Setup(r => r.GetLargestSupplierAsync()).ReturnsAsync(largestSupplier);
            _mockSupplierRepository.Setup(r => r.GetProductCountAsync(3)).ReturnsAsync(12);
            _mockProductRepository.Setup(r => r.GetProductWithMinimumOrdersAsync()).ReturnsAsync(new Product { Id = 1, Name = "Product 1" });

            _mockSupplierMapper.Setup(m => m.MapToDto(largestSupplier))
                .Returns(new SupplierDto { Id = 3, Name = "Biggest Supplier" });

            // Act
            var result = await _handler.Handle(new GetStatisticsQuery(), CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.LargestSupplier);
            Assert.Equal("Biggest Supplier", result.LargestSupplier.Name);
            Assert.Equal(12, result.LargestSupplierProductCount);
        }

        [Fact]
        public async Task Handle_ShouldPassCorrectCancellationToken()
        {
            // Arrange
            var cancellationToken = new CancellationToken();

            _mockProductRepository.Setup(r => r.GetCountAsync()).ReturnsAsync(0);
            _mockSupplierRepository.Setup(r => r.GetCountAsync()).ReturnsAsync(0);
            _mockProductRepository.Setup(r => r.GetProductsNeedingReorderAsync()).ReturnsAsync(new List<Product>());
            _mockSupplierRepository.Setup(r => r.GetLargestSupplierAsync()).ReturnsAsync((Supplier)null);
            _mockProductRepository.Setup(r => r.GetProductWithMinimumOrdersAsync()).ReturnsAsync((Product)null);

            // Act
            await _handler.Handle(new GetStatisticsQuery(), cancellationToken);

            // Assert
            _mockProductRepository.Verify(r => r.GetCountAsync(), Times.Once);
            _mockSupplierRepository.Verify(r => r.GetCountAsync(), Times.Once);
            _mockProductRepository.Verify(r => r.GetProductsNeedingReorderAsync(), Times.Once);
            _mockSupplierRepository.Verify(r => r.GetLargestSupplierAsync(), Times.Once);
            _mockProductRepository.Verify(r => r.GetProductWithMinimumOrdersAsync(), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldCallAllRepositoryMethods_WhenProcessingStatistics()
        {
            // Arrange
            _mockProductRepository.Setup(r => r.GetCountAsync()).ReturnsAsync(5);
            _mockSupplierRepository.Setup(r => r.GetCountAsync()).ReturnsAsync(3);
            _mockProductRepository.Setup(r => r.GetProductsNeedingReorderAsync()).ReturnsAsync(new List<Product>());
            _mockSupplierRepository.Setup(r => r.GetLargestSupplierAsync()).ReturnsAsync(new Supplier { Id = 1, Name = "Supplier 1" });
            _mockSupplierRepository.Setup(r => r.GetProductCountAsync(1)).ReturnsAsync(2);
            _mockProductRepository.Setup(r => r.GetProductWithMinimumOrdersAsync()).ReturnsAsync(new Product { Id = 1, Name = "Product 1" });

            // Act
            await _handler.Handle(new GetStatisticsQuery(), CancellationToken.None);

            // Assert
            _mockProductRepository.Verify(r => r.GetCountAsync(), Times.Once);
            _mockSupplierRepository.Verify(r => r.GetCountAsync(), Times.Once);
            _mockProductRepository.Verify(r => r.GetProductsNeedingReorderAsync(), Times.Once);
            _mockSupplierRepository.Verify(r => r.GetLargestSupplierAsync(), Times.Once);
            _mockSupplierRepository.Verify(r => r.GetProductCountAsync(1), Times.Once);
            _mockProductRepository.Verify(r => r.GetProductWithMinimumOrdersAsync(), Times.Once);
        }
    }
} 