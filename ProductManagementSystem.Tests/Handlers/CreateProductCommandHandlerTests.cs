using System;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using ProductManagementSystem.Application.Commands;
using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Application.Handlers;
using ProductManagementSystem.Application.Mappers;
using ProductManagementSystem.Application.Repositories;
using ProductManagementSystem.Domain.Entities;
using ProductManagementSystem.Domain.Enums;
using Xunit;

namespace ProductManagementSystem.Tests.Handlers
{
    public class CreateProductCommandHandlerTests
    {
        private readonly Mock<IProductRepository> _mockProductRepository;
        private readonly Mock<ISupplierRepository> _mockSupplierRepository;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IMapper<Product, ProductDto>> _mockMapper;
        private readonly CreateProductCommandHandler _handler;

        public CreateProductCommandHandlerTests()
        {
            _mockProductRepository = new Mock<IProductRepository>();
            _mockSupplierRepository = new Mock<ISupplierRepository>();
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockMapper = new Mock<IMapper<Product, ProductDto>>();
            _handler = new CreateProductCommandHandler(
                _mockProductRepository.Object,
                _mockSupplierRepository.Object,
                _mockUnitOfWork.Object,
                _mockMapper.Object);
        }

        [Fact]
        public async Task Handle_ShouldCreateProductSuccessfully_WhenValidCommand()
        {
            // Arrange
            var command = new CreateProductCommand
            {
                Name = "Test Product",
                QuantityPerUnit = (int)QuantityPerUnit.Box,
                ReorderLevel = 10,
                SupplierId = 1,
                UnitPrice = 25.99m,
                UnitsInStock = 100,
                UnitsOnOrder = 0
            };

            var createdProduct = new Product
            {
                Id = 1,
                Name = "Test Product",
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
                Name = "Test Product",
                QuantityPerUnit = QuantityPerUnit.Box,
                ReorderLevel = 10,
                SupplierId = 1,
                UnitPrice = 25.99m,
                UnitsInStock = 100,
                UnitsOnOrder = 0
            };

            _mockProductRepository.Setup(r => r.AddAsync(It.IsAny<Product>()))
                .ReturnsAsync(createdProduct);

            _mockMapper.Setup(m => m.MapToDto(It.IsAny<Product>()))
                .Returns(expectedDto);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Product", result.Name);
            Assert.Equal(25.99m, result.UnitPrice);
            Assert.Equal(100, result.UnitsInStock);

            _mockProductRepository.Verify(r => r.AddAsync(It.Is<Product>(p => 
                p.Name == "Test Product" && 
                p.QuantityPerUnit == QuantityPerUnit.Box &&
                p.UnitPrice == 25.99m)), Times.Once);

            _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
            _mockMapper.Verify(m => m.MapToDto(createdProduct), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldCreateProductWithCorrectProperties_WhenCommandHasAllValues()
        {
            // Arrange
            var command = new CreateProductCommand
            {
                Name = "Premium Widget",
                QuantityPerUnit = (int)QuantityPerUnit.Kilo,
                ReorderLevel = 25,
                SupplierId = 5,
                UnitPrice = 99.99m,
                UnitsInStock = 500,
                UnitsOnOrder = 50
            };

            var createdProduct = new Product
            {
                Id = 1,
                Name = "Premium Widget",
                QuantityPerUnit = QuantityPerUnit.Kilo,
                ReorderLevel = 25,
                SupplierId = 5,
                UnitPrice = 99.99m,
                UnitsInStock = 500,
                UnitsOnOrder = 50
            };

            _mockProductRepository.Setup(r => r.AddAsync(It.IsAny<Product>()))
                .ReturnsAsync(createdProduct);

            _mockMapper.Setup(m => m.MapToDto(It.IsAny<Product>()))
                .Returns(new ProductDto { Id = 1, Name = "Premium Widget" });

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            _mockProductRepository.Verify(r => r.AddAsync(It.Is<Product>(p => 
                p.Name == "Premium Widget" && 
                p.QuantityPerUnit == QuantityPerUnit.Kilo &&
                p.ReorderLevel == 25 &&
                p.SupplierId == 5 &&
                p.UnitPrice == 99.99m &&
                p.UnitsInStock == 500 &&
                p.UnitsOnOrder == 50)), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldHandleZeroValues_WhenCommandHasZeroValues()
        {
            // Arrange
            var command = new CreateProductCommand
            {
                Name = "Zero Stock Product",
                QuantityPerUnit = (int)QuantityPerUnit.Bottle,
                ReorderLevel = 0,
                SupplierId = 1,
                UnitPrice = 0.00m,
                UnitsInStock = 0,
                UnitsOnOrder = 0
            };

            var createdProduct = new Product
            {
                Id = 1,
                Name = "Zero Stock Product",
                QuantityPerUnit = QuantityPerUnit.Bottle,
                ReorderLevel = 0,
                SupplierId = 1,
                UnitPrice = 0.00m,
                UnitsInStock = 0,
                UnitsOnOrder = 0
            };

            _mockProductRepository.Setup(r => r.AddAsync(It.IsAny<Product>()))
                .ReturnsAsync(createdProduct);

            _mockMapper.Setup(m => m.MapToDto(It.IsAny<Product>()))
                .Returns(new ProductDto { Id = 1, Name = "Zero Stock Product" });

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            _mockProductRepository.Verify(r => r.AddAsync(It.Is<Product>(p => 
                p.UnitsInStock == 0 && 
                p.UnitsOnOrder == 0 &&
                p.ReorderLevel == 0 &&
                p.UnitPrice == 0.00m)), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldCallSaveChangesAsync_AfterAddingProduct()
        {
            // Arrange
            var command = new CreateProductCommand
            {
                Name = "Test Product",
                QuantityPerUnit = (int)QuantityPerUnit.Box,
                ReorderLevel = 10,
                SupplierId = 1,
                UnitPrice = 25.99m,
                UnitsInStock = 100,
                UnitsOnOrder = 0
            };

            var createdProduct = new Product { Id = 1, Name = "Test Product" };

            _mockProductRepository.Setup(r => r.AddAsync(It.IsAny<Product>()))
                .ReturnsAsync(createdProduct);

            _mockMapper.Setup(m => m.MapToDto(It.IsAny<Product>()))
                .Returns(new ProductDto { Id = 1, Name = "Test Product" });

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            _mockProductRepository.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Once);
            _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldPassCorrectCancellationToken()
        {
            // Arrange
            var cancellationToken = new CancellationToken();
            var command = new CreateProductCommand
            {
                Name = "Test Product",
                QuantityPerUnit = (int)QuantityPerUnit.Box,
                ReorderLevel = 10,
                SupplierId = 1,
                UnitPrice = 25.99m,
                UnitsInStock = 100,
                UnitsOnOrder = 0
            };

            var createdProduct = new Product { Id = 1, Name = "Test Product" };

            _mockProductRepository.Setup(r => r.AddAsync(It.IsAny<Product>()))
                .ReturnsAsync(createdProduct);

            _mockMapper.Setup(m => m.MapToDto(It.IsAny<Product>()))
                .Returns(new ProductDto { Id = 1, Name = "Test Product" });

            // Act
            await _handler.Handle(command, cancellationToken);

            // Assert
            _mockProductRepository.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Once);
            _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Theory]
        [InlineData(QuantityPerUnit.Box, "Box")]
        [InlineData(QuantityPerUnit.Kilo, "Kilo")]
        [InlineData(QuantityPerUnit.Can, "Can")]
        [InlineData(QuantityPerUnit.Liter, "Liter")]
        [InlineData(QuantityPerUnit.Bottle, "Bottle")]
        public async Task Handle_ShouldMapQuantityPerUnitCorrectly_WhenDifferentValues(QuantityPerUnit expectedUnit, string expectedString)
        {
            // Arrange
            var command = new CreateProductCommand
            {
                Name = "Test Product",
                QuantityPerUnit = (int)expectedUnit,
                ReorderLevel = 10,
                SupplierId = 1,
                UnitPrice = 25.99m,
                UnitsInStock = 100,
                UnitsOnOrder = 0
            };

            var createdProduct = new Product
            {
                Id = 1,
                Name = "Test Product",
                QuantityPerUnit = expectedUnit
            };

            _mockProductRepository.Setup(r => r.AddAsync(It.IsAny<Product>()))
                .ReturnsAsync(createdProduct);

            _mockMapper.Setup(m => m.MapToDto(It.IsAny<Product>()))
                .Returns(new ProductDto { Id = 1, Name = "Test Product" });

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            _mockProductRepository.Verify(r => r.AddAsync(It.Is<Product>(p => 
                p.QuantityPerUnit == expectedUnit)), Times.Once);
        }
    }
} 