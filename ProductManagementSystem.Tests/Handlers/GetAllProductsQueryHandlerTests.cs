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
    public class GetAllProductsQueryHandlerTests
    {
        private readonly Mock<IProductRepository> _mockProductRepository;
        private readonly Mock<IMapper<Product, ProductDto>> _mockMapper;
        private readonly GetAllProductsQueryHandler _handler;

        public GetAllProductsQueryHandlerTests()
        {
            _mockProductRepository = new Mock<IProductRepository>();
            _mockMapper = new Mock<IMapper<Product, ProductDto>>();
            _handler = new GetAllProductsQueryHandler(_mockProductRepository.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnAllProducts_WhenRepositoryReturnsProducts()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "Test Product 1",
                    QuantityPerUnit = QuantityPerUnit.Box,
                    UnitPrice = 10.99m,
                    UnitsInStock = 100,
                    UnitsOnOrder = 0,
                    ReorderLevel = 10,
                    SupplierId = 1
                },
                new Product
                {
                    Id = 2,
                    Name = "Test Product 2",
                    QuantityPerUnit = QuantityPerUnit.Kilo,
                    UnitPrice = 25.50m,
                    UnitsInStock = 50,
                    UnitsOnOrder = 5,
                    ReorderLevel = 15,
                    SupplierId = 2
                }
            };

            var expectedDtos = new List<ProductDto>
            {
                new ProductDto
                {
                    Id = 1,
                    Name = "Test Product 1",
                    QuantityPerUnit = QuantityPerUnit.Box,
                    UnitPrice = 10.99m,
                    UnitsInStock = 100,
                    UnitsOnOrder = 0,
                    ReorderLevel = 10,
                    SupplierId = 1
                },
                new ProductDto
                {
                    Id = 2,
                    Name = "Test Product 2",
                    QuantityPerUnit = QuantityPerUnit.Kilo,
                    UnitPrice = 25.50m,
                    UnitsInStock = 50,
                    UnitsOnOrder = 5,
                    ReorderLevel = 15,
                    SupplierId = 2
                }
            };

            _mockProductRepository.Setup(r => r.GetAllWithSupplierAsync())
                .ReturnsAsync(products);

            _mockMapper.Setup(m => m.MapToDto(It.IsAny<Product>()))
                .Returns<Product>(p => expectedDtos.First(dto => dto.Id == p.Id));

            // Act
            var result = await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            
            var resultList = result.ToList();
            Assert.Equal("Test Product 1", resultList[0].Name);
            Assert.Equal("Test Product 2", resultList[1].Name);
            
            _mockProductRepository.Verify(r => r.GetAllWithSupplierAsync(), Times.Once);
            _mockMapper.Verify(m => m.MapToDto(It.IsAny<Product>()), Times.Exactly(2));
        }

        [Fact]
        public async Task Handle_ShouldReturnEmptyList_WhenRepositoryReturnsNoProducts()
        {
            // Arrange
            _mockProductRepository.Setup(r => r.GetAllWithSupplierAsync())
                .ReturnsAsync(new List<Product>());

            // Act
            var result = await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
            
            _mockProductRepository.Verify(r => r.GetAllWithSupplierAsync(), Times.Once);
            _mockMapper.Verify(m => m.MapToDto(It.IsAny<Product>()), Times.Never);
        }

        [Fact]
        public async Task Handle_ShouldHandleNullProducts_WhenRepositoryReturnsNull()
        {
            // Arrange
            _mockProductRepository.Setup(r => r.GetAllWithSupplierAsync())
                .ReturnsAsync((IEnumerable<Product>)null);

            // Act
            var result = await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

            // Assert
            Assert.Null(result);
            
            _mockProductRepository.Verify(r => r.GetAllWithSupplierAsync(), Times.Once);
            _mockMapper.Verify(m => m.MapToDto(It.IsAny<Product>()), Times.Never);
        }

        [Fact]
        public async Task Handle_ShouldPassCorrectCancellationToken()
        {
            // Arrange
            var cancellationToken = new CancellationToken();
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Test Product" }
            };

            _mockProductRepository.Setup(r => r.GetAllWithSupplierAsync())
                .ReturnsAsync(products);

            _mockMapper.Setup(m => m.MapToDto(It.IsAny<Product>()))
                .Returns(new ProductDto { Id = 1, Name = "Test Product" });

            // Act
            await _handler.Handle(new GetAllProductsQuery(), cancellationToken);

            // Assert
            _mockProductRepository.Verify(r => r.GetAllWithSupplierAsync(), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldMapEachProductCorrectly()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Product 1" },
                new Product { Id = 2, Name = "Product 2" },
                new Product { Id = 3, Name = "Product 3" }
            };

            _mockProductRepository.Setup(r => r.GetAllWithSupplierAsync())
                .ReturnsAsync(products);

            var callCount = 0;
            _mockMapper.Setup(m => m.MapToDto(It.IsAny<Product>()))
                .Returns<Product>(p => 
                {
                    callCount++;
                    return new ProductDto { Id = p.Id, Name = p.Name };
                });

            // Act
            var result = await _handler.Handle(new GetAllProductsQuery(), CancellationToken.None);

            // Assert
            Assert.Equal(3, callCount);
            Assert.Equal(3, result.Count());
            
            _mockMapper.Verify(m => m.MapToDto(It.IsAny<Product>()), Times.Exactly(3));
        }
    }
} 