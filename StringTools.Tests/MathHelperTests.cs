using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using StringTools;

namespace StringTools.Tests
{
    [TestClass]
    public class MathHelperTests
    {
        [DataTestMethod]
        [DataRow(0, 1L)]
        [DataRow(1, 1L)]
        [DataRow(5, 120L)]
        [DataRow(10, 3628800L)]
        public void Factorial_ValidN_ReturnsExpected(int n, long expected)
        {
            Assert.AreEqual(expected, MathHelper.Factorial(n));
        }

        [TestMethod]
        public void Factorial_Negative_ThrowsArgumentOutOfRange()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
                MathHelper.Factorial(-1));
        }

        [TestMethod]
        public void IsPrime_PrimeNumber_ReturnsTrue()
        {
            Assert.IsTrue(MathHelper.IsPrime(7));
            Assert.IsTrue(MathHelper.IsPrime(13));
        }

        [TestMethod]
        public void IsPrime_NonPrime_ReturnsFalse()
        {
            Assert.IsFalse(MathHelper.IsPrime(1));
            Assert.IsFalse(MathHelper.IsPrime(9));
        }

        [TestMethod]
        public void CircleArea_PositiveRadius_ReturnsCorrectArea()
        {
            double area = MathHelper.CircleArea(5);
            Assert.AreEqual(Math.PI * 25, area, delta: 1e-10);
        }

        [TestMethod]
        public void CircleArea_NegativeRadius_Throws()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
                MathHelper.CircleArea(-1));
        }
    }
}