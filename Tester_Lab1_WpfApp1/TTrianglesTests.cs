using Lab1_WpfApp1.Models;
using Xunit;

namespace Lab1_WpfApp1_Tests
{
    public class TTriangleTests
    {
        //[Fact] позначаЇ простий тест без параметр≥в Ч один конкретний сценар≥й.
        [Fact]
        public void Constructor_Default()
        {
            TTriangle triangle = new();

            Assert.Equal(4, triangle.A);
            Assert.Equal(5, triangle.B);
            Assert.Equal(6, triangle.C);
        }

        [Fact]
        public void Constructor_ValidSides()
        {
            TTriangle triangle = new(3, 4, 5);

            Assert.Equal(3, triangle.A);
            Assert.Equal(4, triangle.B);
            Assert.Equal(5, triangle.C);
        }

        //[Theory] дозвол€Ї запускати тест ≥з р≥зними вх≥дними параметрами через атрибути
        [Theory]
        //InlineData використовуЇтьс€ разом з [Theory] дл€ наданн€ конкретних значень,
        //€к≥ будуть передан≥ €к аргументи в тестовий метод.
        [InlineData(0, 4, 5)]
        [InlineData(3, 0, 5)]
        [InlineData(3, 4, 0)]
        [InlineData(-1, 4, 5)]
        public void Constructor_InvalidSides(int a, int b, int c)
        {
            Assert.Throws<ArgumentException>(() => new TTriangle(a, b, c));
        }

        [Theory]
        [InlineData(1, 2, 3)]
        [InlineData(1, 1, 2)]
        [InlineData(10, 1, 1)]
        public void Constructor_ImpossibleTriangle(int a, int b, int c)
        {
            Assert.Throws<ArgumentException>(() => new TTriangle(a, b, c));
        }

        [Fact]
        public void Constructor_Copy()
        {
            TTriangle original = new(3, 4, 5);

            TTriangle copy = new(original);

            Assert.Equal(original.A, copy.A);
            Assert.Equal(original.B, copy.B);
            Assert.Equal(original.C, copy.C);
        }

        [Fact]
        public void Properties_SetValidValues()
        {
            TTriangle triangle = new(3, 4, 5);

            Assert.Equal(6, triangle.A = 6);
            Assert.Equal(8, triangle.B = 8);
            Assert.Equal(10, triangle.C = 10);
        }

        [Fact]
        public void Properties_SetInvalidValue()
        {
            TTriangle triangle = new(3, 4, 5);

            Assert.Throws<ArgumentException>(() => triangle.A = 100);
        }

        [Fact]
        public void Area_ValidTriangle()
        {
            TTriangle triangle = new(3, 4, 5);

            Assert.Equal(6.0, triangle.Area(), 2);
        }

        [Fact]
        public void Perimeter_ValidTriangle()
        {
            TTriangle triangle = new(3, 4, 5);

            Assert.Equal(12.0, triangle.Perimeter());
        }

        [Fact]
        public void Equals_EqualTriangles()
        {
            TTriangle triangle1 = new(3, 4, 5);
            TTriangle triangle2 = new(3, 4, 5);

            Assert.Equal("“рикутники р≥вн≥.", triangle1.Equals(triangle2));
        }

        [Fact]
        public void Equals_DifferentTriangles()
        {
            TTriangle triangle1 = new(3, 4, 5);
            TTriangle triangle2 = new(5, 12, 13);
            
            Assert.Equal("“рикутники нер≥вн≥.", triangle1.Equals(triangle2));
        }

        [Fact]
        public void Equals_DifferentOrderButEqualSides()
        {
            TTriangle triangle1 = new(3, 4, 5);
            TTriangle triangle2 = new(5, 3, 4);

            Assert.Equal("“рикутники р≥вн≥.", triangle1.Equals(triangle2));
        }

        [Fact]
        public void MultiplyOperator_PositiveFactor()
        {
            TTriangle triangle = new TTriangle(3, 4, 5) * 2;

            Assert.Equal(6, triangle.A);
            Assert.Equal(8, triangle.B);
            Assert.Equal(10, triangle.C);
        }

        [Fact]
        public void MultiplyOperator_ZeroFactor()
        {
            TTriangle triangle = new(3, 4, 5);

            Assert.Throws<ArgumentException>(() => triangle * 0);
        }

        [Fact]
        public void MultiplyOperator_NegativeFactor()
        {
            TTriangle triangle = new(3, 4, 5);

            Assert.Throws<ArgumentException>(() => triangle * -2);
        }

        [Fact]
        public void MultiplyOperator_Commutative()
        {
            TTriangle triangle = new(3, 4, 5);

            TTriangle result1 = triangle * 2;
            TTriangle result2 = 2 * triangle;

            Assert.Equal(result1.A, result2.A);
            Assert.Equal(result1.B, result2.B);
            Assert.Equal(result1.C, result2.C);
        }

        [Fact]
        public void ToString_CorrectFormat()
        {
            TTriangle triangle = new(3, 4, 5);

            Assert.Contains("“рикутник з≥ сторонами: a=3, b=4, c=5", triangle.ToString());
        }
    }
}