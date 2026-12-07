using System.Collections.Generic;

namespace NNPTPZ1.Mathematics
{
    public class Polynomial
    {
        /// <summary>
        /// Coefficients[i] je koeficient u x^i
        /// </summary>
        public List<ComplexNumber> Coefficients { get; set; }

        public Polynomial()
        {
            Coefficients = new List<ComplexNumber>();
        }

        public void Add(ComplexNumber coefficient)
        {
            Coefficients.Add(coefficient);
        }

        public Polynomial Derive()
        {
            Polynomial derivative = new Polynomial();
            for (int i = 1; i < Coefficients.Count; i++)
            {
                derivative.Add(Coefficients[i].Multiply(new ComplexNumber(i, 0)));
            }
            return derivative;
        }

        public ComplexNumber Evaluate(double x)
        {
            return Evaluate(new ComplexNumber(x, 0));
        }

        public ComplexNumber Evaluate(ComplexNumber x)
        {
            ComplexNumber result = ComplexNumber.Zero;
            ComplexNumber power = new ComplexNumber(1, 0); // x^0

            for (int i = 0; i < Coefficients.Count; i++)
            {
                result = result.Add(Coefficients[i].Multiply(power));
                power = power.Multiply(x);
            }
            return result;
        }

        public override string ToString()
        {
            string result = "";
            for (int i = 0; i < Coefficients.Count; i++)
            {
                if (i > 0)
                {
                    result += " + ";
                }
                result += Coefficients[i] + new string('x', i);
            }
            return result;
        }
    }
}
