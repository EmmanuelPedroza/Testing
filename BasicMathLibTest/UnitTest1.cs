using System.Security.Cryptography.X509Certificates;
using BasicMathLib;

namespace BasicMathLibTest
{
    public class UnitTest1
    {
        BaiscMath basicMath = new BaiscMath();

        //[Fact]
        [Theory]
        [InlineData(1, 2, 3)]
        [InlineData(-1, -3, -4)]
        [InlineData(0, 0, 0)]
        [InlineData(-1, 1, 0)]
        public void Test_Add(int a, int b, int expected)
        {
            //Assert.Equal(5, basicMath.Add(2, 3));
            var result = basicMath.Add(a, b);
            Assert.Equal(expected, result);
        }

        //[Fact]
        [Theory]
        [InlineData(4, 3, 1)]
        [InlineData(0, 0, 0)]
        [InlineData(-1, -3, 2)]
        public void Test_Subtract(int a, int b, int expected) 
        {
            //Assert.Equal(1, basicMath.Subtract(4,3));
            var result = basicMath.Subtract(a, b);
            Assert.Equal(expected, result);
        }

        //[Fact]
        [Theory]
        [InlineData(2, 3, 6)]
        [InlineData(-1, -3, 3)]
        [InlineData(0, 5, 0)]
        public void Test_Multiply(int a, int b, int expected)
        {
            //Assert.Equal(6, basicMath.Multiply(2, 3));
            var result = basicMath.Multiply(a, b);
            Assert.Equal(expected, result);
        }

        //[Fact]
        [Theory]
        [InlineData(6, 3, 2)]
        [InlineData(0, 1, 0)]
        [InlineData(-6, -3, 2)]
        public void Test_Divide(int a, int b, int expected)
        {
            //Assert.Equal(2, basicMath.Divide(6, 3));
            if (b == 0)
            {
                Assert.Throws<DivideByZeroException>(() => basicMath.Divide(a, b));
            }
            else
            {
                var result = basicMath.Divide(a, b);
                Assert.Equal(expected, result);
            }
        }
    }
}