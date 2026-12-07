using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NNPTPZ1.Mathematics.Tests
{
    [TestClass]
    public class PolynomialTests
    {
        // 1 + x^2
        private Polynomial CreatePolynomial()
        {
            Polynomial polynomial = new Polynomial();
            polynomial.Add(new ComplexNumber(1, 0));
            polynomial.Add(new ComplexNumber(0, 0));
            polynomial.Add(new ComplexNumber(1, 0));
            return polynomial;
        }

        [TestMethod]
        public void EvaluateTest()
        {
            Polynomial polynomial = CreatePolynomial();

            Assert.AreEqual(new ComplexNumber(1, 0), polynomial.Evaluate(0));
            Assert.AreEqual(new ComplexNumber(2, 0), polynomial.Evaluate(1));
            Assert.AreEqual(new ComplexNumber(5, 0), polynomial.Evaluate(2));
            Assert.AreEqual(ComplexNumber.Zero, polynomial.Evaluate(new ComplexNumber(0, 1)));
        }

        [TestMethod]
        public void DeriveTest()
        {
            // (1 + x^2)' = 2x
            Polynomial derivative = CreatePolynomial().Derive();

            Assert.AreEqual(2, derivative.Coefficients.Count);
            Assert.AreEqual(new ComplexNumber(0, 0), derivative.Coefficients[0]);
            Assert.AreEqual(new ComplexNumber(2, 0), derivative.Coefficients[1]);
        }

        [TestMethod]
        public void ToStringTest()
        {
            Assert.AreEqual("(1 + 0i) + (0 + 0i)x + (1 + 0i)xx", CreatePolynomial().ToString());
        }
    }
}
