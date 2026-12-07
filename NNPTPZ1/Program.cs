using System;
using System.Drawing;
using System.Globalization;
using NNPTPZ1.Fractal;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1
{
    /// <summary>
    /// Program vykresli Newtonuv fraktal do obrazku.
    /// Argumenty: sirka vyska xMin xMax yMin yMax [vystupniSoubor]
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length < 6)
            {
                Console.WriteLine("Usage: NNPTPZ1 width height xMin xMax yMin yMax [outputFile]");
                return;
            }

            int width = int.Parse(args[0]);
            int height = int.Parse(args[1]);
            double xMin = double.Parse(args[2], CultureInfo.InvariantCulture);
            double xMax = double.Parse(args[3], CultureInfo.InvariantCulture);
            double yMin = double.Parse(args[4], CultureInfo.InvariantCulture);
            double yMax = double.Parse(args[5], CultureInfo.InvariantCulture);
            string outputFile = args.Length > 6 ? args[6] : "out.png";

            // polynom x^3 + 1
            Polynomial polynomial = new Polynomial();
            polynomial.Add(new ComplexNumber(1, 0));
            polynomial.Add(ComplexNumber.Zero);
            polynomial.Add(ComplexNumber.Zero);
            polynomial.Add(new ComplexNumber(1, 0));

            Console.WriteLine(polynomial);
            Console.WriteLine(polynomial.Derive());

            NewtonFractalRenderer renderer = new NewtonFractalRenderer(polynomial);
            Bitmap bitmap = renderer.Render(width, height, xMin, xMax, yMin, yMax);
            bitmap.Save(outputFile);
        }
    }
}
