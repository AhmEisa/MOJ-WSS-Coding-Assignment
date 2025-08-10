using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProductManagementSystem.Application.Services;
using ProductManagementSystem.Domain.Enums;
using Xunit;

namespace ProductManagementSystem.Tests.Services
{
    public class LookupServiceTests
    {
        private readonly LookupService _lookupService;

        public LookupServiceTests()
        {
            _lookupService = new LookupService();
        }

        [Fact]
        public async Task GetQuantityPerUnitValuesAsync_ShouldReturnAllEnumValues()
        {
            // Arrange
            var expectedValues = Enum.GetValues(typeof(QuantityPerUnit))
                .Cast<QuantityPerUnit>()
                .ToList();

            // Act
            var result = await _lookupService.GetQuantityPerUnitValuesAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedValues.Count, result.Count());

            var resultList = result.ToList();
            foreach (var expectedValue in expectedValues)
            {
                var found = resultList.Any(r => 
                    r.GetType().GetProperty("value")?.GetValue(r)?.ToString() == ((int)expectedValue).ToString() &&
                    r.GetType().GetProperty("label")?.GetValue(r)?.ToString() == expectedValue.ToString());
                
                Assert.True(found, $"Expected value {expectedValue} not found in result");
            }
        }

        [Fact]
        public async Task GetQuantityPerUnitValuesAsync_ShouldReturnCorrectStructure()
        {
            // Act
            var result = await _lookupService.GetQuantityPerUnitValuesAsync();

            // Assert
            Assert.NotNull(result);
            var firstItem = result.First();
            
            // Check that each item has 'value' and 'label' properties
            var valueProperty = firstItem.GetType().GetProperty("value");
            var labelProperty = firstItem.GetType().GetProperty("label");
            
            Assert.NotNull(valueProperty);
            Assert.NotNull(labelProperty);
        }

        [Fact]
        public async Task GetQuantityPerUnitValuesAsync_ShouldReturnCorrectValues()
        {
            // Act
            var result = await _lookupService.GetQuantityPerUnitValuesAsync();

            // Assert
            var resultList = result.ToList();
            
            // Check specific enum values
            var kiloItem = resultList.FirstOrDefault(r => 
                r.GetType().GetProperty("label")?.GetValue(r)?.ToString() == "Kilo");
            Assert.NotNull(kiloItem);
            Assert.Equal("0", kiloItem.GetType().GetProperty("value")?.GetValue(kiloItem)?.ToString());

            var boxItem = resultList.FirstOrDefault(r => 
                r.GetType().GetProperty("label")?.GetValue(r)?.ToString() == "Box");
            Assert.NotNull(boxItem);
            Assert.Equal("1", boxItem.GetType().GetProperty("value")?.GetValue(boxItem)?.ToString());

            var canItem = resultList.FirstOrDefault(r => 
                r.GetType().GetProperty("label")?.GetValue(r)?.ToString() == "Can");
            Assert.NotNull(canItem);
            Assert.Equal("2", canItem.GetType().GetProperty("value")?.GetValue(canItem)?.ToString());

            var literItem = resultList.FirstOrDefault(r => 
                r.GetType().GetProperty("label")?.GetValue(r)?.ToString() == "Liter");
            Assert.NotNull(literItem);
            Assert.Equal("3", literItem.GetType().GetProperty("value")?.GetValue(literItem)?.ToString());

            var bottleItem = resultList.FirstOrDefault(r => 
                r.GetType().GetProperty("label")?.GetValue(r)?.ToString() == "Bottle");
            Assert.NotNull(bottleItem);
            Assert.Equal("4", bottleItem.GetType().GetProperty("value")?.GetValue(bottleItem)?.ToString());
        }

        [Fact]
        public async Task GetQuantityPerUnitValuesAsync_ShouldReturnCorrectOrder()
        {
            // Act
            var result = await _lookupService.GetQuantityPerUnitValuesAsync();

            // Assert
            var resultList = result.ToList();
            
            // Check that values are in the correct order (as defined in the enum)
            Assert.Equal("Kilo", resultList[0].GetType().GetProperty("label")?.GetValue(resultList[0])?.ToString());
            Assert.Equal("Box", resultList[1].GetType().GetProperty("label")?.GetValue(resultList[1])?.ToString());
            Assert.Equal("Can", resultList[2].GetType().GetProperty("label")?.GetValue(resultList[2])?.ToString());
            Assert.Equal("Liter", resultList[3].GetType().GetProperty("label")?.GetValue(resultList[3])?.ToString());
            Assert.Equal("Bottle", resultList[4].GetType().GetProperty("label")?.GetValue(resultList[4])?.ToString());
        }

        [Fact]
        public async Task GetQuantityPerUnitValuesAsync_ShouldReturnCorrectCount()
        {
            // Arrange
            var expectedCount = Enum.GetValues(typeof(QuantityPerUnit)).Length;

            // Act
            var result = await _lookupService.GetQuantityPerUnitValuesAsync();

            // Assert
            Assert.Equal(expectedCount, result.Count());
        }

        [Fact]
        public async Task GetQuantityPerUnitValuesAsync_ShouldReturnUniqueValues()
        {
            // Act
            var result = await _lookupService.GetQuantityPerUnitValuesAsync();

            // Assert
            var resultList = result.ToList();
            var uniqueValues = resultList.Select(r => 
                r.GetType().GetProperty("value")?.GetValue(r)?.ToString()).Distinct().ToList();
            var uniqueLabels = resultList.Select(r => 
                r.GetType().GetProperty("label")?.GetValue(r)?.ToString()).Distinct().ToList();

            Assert.Equal(resultList.Count, uniqueValues.Count);
            Assert.Equal(resultList.Count, uniqueLabels.Count);
        }

        [Fact]
        public async Task GetQuantityPerUnitValuesAsync_ShouldHandleAsyncOperation()
        {
            // Act
            var task = _lookupService.GetQuantityPerUnitValuesAsync();
            
            // Assert
            Assert.True(task.IsCompleted);
            var result = await task;
            Assert.NotNull(result);
        }

        [Fact]
        public async Task GetQuantityPerUnitValuesAsync_ShouldReturnExpectedDataTypes()
        {
            // Act
            var result = await _lookupService.GetQuantityPerUnitValuesAsync();

            // Assert
            var firstItem = result.First();
            var valueProperty = firstItem.GetType().GetProperty("value");
            var labelProperty = firstItem.GetType().GetProperty("label");

            Assert.NotNull(valueProperty);
            Assert.NotNull(labelProperty);

            // Check that value is an integer
            var value = valueProperty.GetValue(firstItem);
            Assert.True(int.TryParse(value?.ToString(), out _));

            // Check that label is a string
            var label = labelProperty.GetValue(firstItem);
            Assert.IsType<string>(label);
        }
    }
} 