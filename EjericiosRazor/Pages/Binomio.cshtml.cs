using System;
using System.Collections.Generic;
using System.Numerics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjericiosRazor.Pages
{
    public class BinomioModel : PageModel
    {
        [BindProperty]
        public double A { get; set; } = 1;

        [BindProperty]
        public double B { get; set; } = 1;

        [BindProperty]
        public double X { get; set; } = 1;

        [BindProperty]
        public double Y { get; set; } = 1;

        [BindProperty]
        public int N { get; set; } = 3;

        public double ResultadoDirecto { get; set; }
        public double ResultadoSumatoria { get; set; }
        public bool Calculated { get; set; } = false;

        public List<TerminoDesglose> DesgloseTerminos { get; set; } = new List<TerminoDesglose>();

        public class TerminoDesglose
        {
            public int K { get; set; }
            public BigInteger CoeficienteBinomial { get; set; }
            public double AxElevado { get; set; }
            public double ByElevado { get; set; }
            public double ValorTermo { get; set; }
            public string ExpresionFormula { get; set; }
            public string ExpresionValores { get; set; }
        }

        public void OnGet()
        {
            Calculated = false;
        }

        public IActionResult OnPost()
        {
            if (N < 0)
            {
                ModelState.AddModelError(string.Empty, "El exponente n debe ser un número entero mayor o igual a 0.");
                return Page();
            }

            if (N > 100)
            {
                ModelState.AddModelError(string.Empty, "Para evitar un excesivo consumo de memoria en el servidor, el exponente n está limitado a un máximo de 100.");
                return Page();
            }

            double ax = A * X;
            double by = B * Y;

            // 1. Calcular de forma directa: (ax + by)^n
            ResultadoDirecto = Math.Pow(ax + by, N);

            // 2. Desarrollar la sumatoria
            double sumatoria = 0;
            DesgloseTerminos.Clear();

            for (int k = 0; k <= N; k++)
            {
                BigInteger binomial = CalcularCoeficienteBinomial(N, k);
                double axElevado = Math.Pow(ax, N - k);
                double byElevado = Math.Pow(by, k);
                double valorTermo = (double)binomial * axElevado * byElevado;
                sumatoria += valorTermo;

                // Crear representaciones en formato de texto claro
                string formulaStr = $"T_{k} = \\binom{{{N}}}{{{k}}} \\cdot ({A}x)^{{{N - k}}} \\cdot ({B}y)^{{{k}}}";
                string valoresStr = $"{binomial} \\cdot ({ax:F2})^{{{N - k}}} \\cdot ({by:F2})^{{{k}}} = {binomial} \\cdot ({axElevado:F4}) \\cdot ({byElevado:F4})";

                DesgloseTerminos.Add(new TerminoDesglose
                {
                    K = k,
                    CoeficienteBinomial = binomial,
                    AxElevado = Math.Round(axElevado, 6),
                    ByElevado = Math.Round(byElevado, 6),
                    ValorTermo = Math.Round(valorTermo, 6),
                    ExpresionFormula = formulaStr,
                    ExpresionValores = valoresStr
                });
            }

            ResultadoSumatoria = Math.Round(sumatoria, 6);
            Calculated = true;

            return Page();
        }

        // Calcula n! utilizando BigInteger para evitar desbordamiento
        private BigInteger CalcularFactorial(int num)
        {
            if (num <= 1) return 1;
            BigInteger fact = 1;
            for (int i = 2; i <= num; i++)
            {
                fact *= i;
            }
            return fact;
        }

        // Calcula C(n, k) = n! / (k! * (n-k)!)
        private BigInteger CalcularCoeficienteBinomial(int n, int k)
        {
            if (k < 0 || k > n) return 0;
            BigInteger numerador = CalcularFactorial(n);
            BigInteger denominador = CalcularFactorial(k) * CalcularFactorial(n - k);
            return numerador / denominador;
        }
    }
}
