using Lab1_WpfApp1.Models;
using Xunit;

namespace Lab1_WpfApp1_Tests
{
    public class TTrianglePrizmTests
    {
        [Fact]
        public void Constructor_Default()
        {
            TTrianglePrizm prizm = new();

            Assert.Equal(4, prizm.A);
            Assert.Equal(5, prizm.B);
            Assert.Equal(6, prizm.C);
            Assert.Equal(1, prizm.H);
        }

        [Fact]
        public void Constructor_ValidParameters()
        {
            TTrianglePrizm prizm = new(3, 4, 5, 10);

            Assert.Equal(3, prizm.A);
            Assert.Equal(4, prizm.B);
            Assert.Equal(5, prizm.C);
            Assert.Equal(10, prizm.H);
        }

        [Fact]
        public void Constructor_InvalidHeight()
        {
            Assert.Throws<ArgumentException>(() => new TTrianglePrizm(3, 4, 5, 0));
        }

        [Fact]
        public void Constructor_Copy()
        {
            TTrianglePrizm original = new(3, 4, 5, 2);

            TTrianglePrizm copy = new(original);

            Assert.Equal(original.A, copy.A);
            Assert.Equal(original.B, copy.B);
            Assert.Equal(original.C, copy.C);
            Assert.Equal(original.H, copy.H);
        }

        [Fact]
        public void Volume_ValidPrizm()
        {
            TTrianglePrizm prizm = new(3, 4, 5, 10);

            Assert.Equal(60.0, prizm.Volume(), 2);
        }

        [Fact]
        public void Area_ValidPrizm()
        {
            TTrianglePrizm prizm = new(3, 4, 5, 10);
            
            Assert.Equal(132.0, prizm.Area(), 2);
        }

        [Fact]
        public void Perimeter_ValidPrizm()
        {
            TTrianglePrizm prizm = new(3, 4, 5, 10);

            Assert.Equal(54.0, prizm.Perimeter(), 2);
        }

        [Fact]
        public void Equals_EqualPrizms()
        {
            TTrianglePrizm prizm1 = new(3, 4, 5, 10);
            TTrianglePrizm prizm2 = new(3, 4, 5, 10);

            Assert.Equal("Призми рівні.", prizm1.Equals(prizm2));
        }

        [Fact]
        public void Equals_DifferentHeights()
        {
            TTrianglePrizm prizm1 = new(3, 4, 5, 10);
            TTrianglePrizm prizm2 = new(3, 4, 5, 15);

            Assert.Equal("Призми нерівні.", prizm1.Equals(prizm2));
        }

        [Fact]
        public void MultiplyOperator_PositiveFactor()
        {
            TTrianglePrizm prizm = new TTrianglePrizm(3, 4, 5, 10) * 2;
            
            Assert.Equal(6, prizm.A);
            Assert.Equal(8, prizm.B);
            Assert.Equal(10, prizm.C);
            Assert.Equal(20, prizm.H);
        }

        [Fact]
        public void MultiplyOperator_ZeroFactor()
        {
            TTrianglePrizm prizm = new(3, 4, 5, 3);

            Assert.Throws<ArgumentException>(() => prizm * 0);
        }

        [Fact]
        public void MultiplyOperator_NegativeFactor()
        {
            TTrianglePrizm prizm = new(3, 4, 5, 3);

            Assert.Throws<ArgumentException>(() => prizm * -2);
        }

        [Fact]
        public void MultiplyOperator_Commutative()
        {
            TTrianglePrizm prizm = new(3, 4, 5, 3);

            TTrianglePrizm result1 = prizm * 2;
            TTrianglePrizm result2 = 2 * prizm;

            Assert.Equal(result1.A, result2.A);
            Assert.Equal(result1.B, result2.B);
            Assert.Equal(result1.C, result2.C);
        }

        [Fact]
        public void ToString_CorrectFormat()
        {
            TTrianglePrizm prizm = new(3, 4, 5, 5);

            Assert.Contains("Трикутна призма: основа - Трикутник зі сторонами: a=3, b=4, c=5, висота - h=5", prizm.ToString());
        }
    }
}