
using System;
using Xunit;
using ShoppingApp;

namespace ShoppingApp.Tests
{
    public class DiscountCalculatorTests
    {
        // Test 1: Standard Discount
        [Fact]
        public void StandardDiscount_ReturnsCorrectFinalPrice()
        {
            // Arrange
            var calculator = new DiscountCalculator();
            decimal originalPrice = 1000m;
            decimal discountPercentage = 10m;

            // Act
            decimal result = calculator.CalculateFinalPrice(
                originalPrice, discountPercentage);

            // Assert
            Assert.Equal(900m, result);
        }

        // Test 2: Zero Discount
        [Fact]
        public void ZeroDiscount_ReturnsOriginalPrice()
        {
            // Arrange
            var calculator = new DiscountCalculator();
            decimal originalPrice = 1000m;

            // Act
            decimal result = calculator.CalculateFinalPrice(
                originalPrice, 0m);

            // Assert
            Assert.Equal(originalPrice, result);
        }

        // Test 3: Invalid Discount
        [Fact]
        public void InvalidDiscount_ThrowsArgumentException()
        {
            // Arrange
            var calculator = new DiscountCalculator();

            // Act and Assert
            Assert.Throws<ArgumentException>(() =>
                calculator.CalculateFinalPrice(1000m, 120m));
        }

        // Test 4: Negative Price
        [Fact]
        public void NegativePrice_ThrowsArgumentException()
        {
            // Arrange
            var calculator = new DiscountCalculator();

            // Act and Assert
            Assert.Throws<ArgumentException>(() =>
                calculator.CalculateFinalPrice(-1000m, 10m));
        }
    }
}
