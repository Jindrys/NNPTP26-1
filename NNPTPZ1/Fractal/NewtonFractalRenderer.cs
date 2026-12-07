using System;
using System.Collections.Generic;
using System.Drawing;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1.Fractal
{
    /// <summary>
    /// Vykresluje Newtonuv fraktal pro zadany polynom.
    /// Vice viz: https://en.wikipedia.org/wiki/Newton_fractal
    /// </summary>
    public class NewtonFractalRenderer
    {
        private const int MaxIterations = 1000;

        private readonly Color[] colors =
        {
            Color.Red, Color.Blue, Color.Green, Color.Yellow, Color.Orange,
            Color.Fuchsia, Color.Gold, Color.Cyan, Color.Magenta
        };

        private readonly Polynomial polynomial;
        private readonly Polynomial derivative;
        // koreny nalezene behem vykreslovani, podle indexu se pak vybira barva
        private readonly List<ComplexNumber> roots = new List<ComplexNumber>();

        public NewtonFractalRenderer(Polynomial polynomial)
        {
            this.polynomial = polynomial;
            derivative = polynomial.Derive();
        }

        public Bitmap Render(int width, int height, double xMin, double xMax, double yMin, double yMax)
        {
            Bitmap bitmap = new Bitmap(width, height);
            double xStep = (xMax - xMin) / width;
            double yStep = (yMax - yMin) / height;
            roots.Clear();

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    // prevod pixelu na bod v komplexni rovine
                    ComplexNumber point = new ComplexNumber(xMin + x * xStep, yMin + y * yStep);

                    int iterations;
                    ComplexNumber root = FindRoot(point, out iterations);
                    int rootIndex = GetRootIndex(root);

                    bitmap.SetPixel(x, y, GetColor(rootIndex, iterations));
                }
            }

            return bitmap;
        }

        /// <summary>
        /// Newtonova metoda - konci po 30 malych krocich (nebo po MaxIterations)
        /// </summary>
        private ComplexNumber FindRoot(ComplexNumber point, out int iterations)
        {
            // v nule muze byt derivace nulova, proto bod trochu posuneme
            if (point.Real == 0)
                point.Real = 0.0001;
            if (point.Imaginary == 0)
                point.Imaginary = 0.0001;

            iterations = 0;
            int smallSteps = 0;
            while (smallSteps < 30 && iterations < MaxIterations)
            {
                ComplexNumber step = polynomial.Evaluate(point).Divide(derivative.Evaluate(point));
                point = point.Subtract(step);
                iterations++;

                if (step.Real * step.Real + step.Imaginary * step.Imaginary < 0.5)
                {
                    smallSteps++;
                }
            }
            return point;
        }

        // vrati index uz znameho korene, jinak koren prida jako novy
        private int GetRootIndex(ComplexNumber root)
        {
            for (int i = 0; i < roots.Count; i++)
            {
                double dx = root.Real - roots[i].Real;
                double dy = root.Imaginary - roots[i].Imaginary;
                if (dx * dx + dy * dy <= 0.01)
                {
                    return i;
                }
            }

            roots.Add(root);
            return roots.Count - 1;
        }

        // barva podle korene, cim vic iteraci tim tmavsi
        private Color GetColor(int rootIndex, int iterations)
        {
            Color color = colors[rootIndex % colors.Length];
            int darken = iterations * 2;

            int r = Math.Min(Math.Max(0, color.R - darken), 255);
            int g = Math.Min(Math.Max(0, color.G - darken), 255);
            int b = Math.Min(Math.Max(0, color.B - darken), 255);
            return Color.FromArgb(r, g, b);
        }
    }
}
