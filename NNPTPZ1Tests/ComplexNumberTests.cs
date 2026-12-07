using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NNPTPZ1.Mathematics.Tests
{
    [TestClass]
    public class ComplexNumberTests
    {
        [TestMethod]
        public void AddTest()
        {
            ComplexNumber a = new ComplexNumber(10, 20);
            ComplexNumber b = new ComplexNumber(1, 2);
            Assert.AreEqual(new ComplexNumber(11, 22), a.Add(b));

            a = new ComplexNumber(1, -1);
            Assert.AreEqual(new ComplexNumber(1, -1), a.Add(ComplexNumber.Zero));
        }

        [TestMethod]
        public void SubtractTest()
        {
            ComplexNumber a = new ComplexNumber(5, 3);
            ComplexNumber b = new ComplexNumber(2, 1);
            Assert.AreEqual(new ComplexNumber(3, 2), a.Subtract(b));
        }

        [TestMethod]
        public void MultiplyTest()
        {
            // (1 + 2i)(3 + 4i) = -5 + 10i
            ComplexNumber a = new ComplexNumber(1, 2);
            ComplexNumber b = new ComplexNumber(3, 4);
            Assert.AreEqual(new ComplexNumber(-5, 10), a.Multiply(b));
        }

        [TestMethod]
        public void DivideTest()
        {
            ComplexNumber a = new ComplexNumber(-5, 10);
            ComplexNumber b = new ComplexNumber(3, 4);
            Assert.AreEqual(new ComplexNumber(1, 2), a.Divide(b));
        }

        [TestMethod]
        public void ToStringTest()
        {
            Assert.AreEqual("(10 + 20i)", new ComplexNumber(10, 20).ToString());
            Assert.AreEqual("(1 + -1i)", new ComplexNumber(1, -1).ToString());
            Assert.AreEqual("(0 + 0i)", ComplexNumber.Zero.ToString());
        }
    }
}
