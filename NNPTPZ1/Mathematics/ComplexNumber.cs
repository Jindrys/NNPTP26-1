using System;
using System.Globalization;

namespace NNPTPZ1.Mathematics
{
    public class ComplexNumber
    {
        public static readonly ComplexNumber Zero = new ComplexNumber(0, 0);

        public double Real { get; set; }
        public double Imaginary { get; set; }

        public ComplexNumber(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        public ComplexNumber Add(ComplexNumber other)
        {
            return new ComplexNumber(Real + other.Real, Imaginary + other.Imaginary);
        }

        public ComplexNumber Subtract(ComplexNumber other)
        {
            return new ComplexNumber(Real - other.Real, Imaginary - other.Imaginary);
        }

        public ComplexNumber Multiply(ComplexNumber other)
        {
            // (a + bi)(c + di) = (ac - bd) + (ad + bc)i
            double real = Real * other.Real - Imaginary * other.Imaginary;
            double imaginary = Real * other.Imaginary + Imaginary * other.Real;
            return new ComplexNumber(real, imaginary);
        }

        public ComplexNumber Divide(ComplexNumber other)
        {
            // citatel i jmenovatel vynasobime komplexne sdruzenym cislem jmenovatele
            ComplexNumber numerator = Multiply(new ComplexNumber(other.Real, -other.Imaginary));
            double denominator = other.Real * other.Real + other.Imaginary * other.Imaginary;
            return new ComplexNumber(numerator.Real / denominator, numerator.Imaginary / denominator);
        }

        public double GetAbs()
        {
            return Math.Sqrt(Real * Real + Imaginary * Imaginary);
        }

        // uhel ve stupnich, Atan2 resi i spravny kvadrant
        public double GetAngleInDegrees()
        {
            return Math.Atan2(Imaginary, Real) * 180 / Math.PI;
        }

        public override bool Equals(object obj)
        {
            ComplexNumber other = obj as ComplexNumber;
            if (other == null)
            {
                return false;
            }
            return Real == other.Real && Imaginary == other.Imaginary;
        }

        public override int GetHashCode()
        {
            return Real.GetHashCode() ^ Imaginary.GetHashCode();
        }

        public override string ToString()
        {
            return "(" + Real.ToString(CultureInfo.InvariantCulture) + " + "
                + Imaginary.ToString(CultureInfo.InvariantCulture) + "i)";
        }
    }
}
