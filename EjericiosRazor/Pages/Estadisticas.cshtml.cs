using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjericiosRazor.Pages
{
    public class EstadisticasModel : PageModel
    {
        public int[] NumerosOriginales { get; set; } = new int[20];
        public int[] NumerosOrdenados { get; set; } = new int[20];
        
        public int Suma { get; set; }
        public double Promedio { get; set; }
        public double Mediana { get; set; }
        public List<int> Modas { get; set; } = new List<int>();
        public int FrecuenciaModa { get; set; }
        public bool Calculated { get; set; } = false;

        public void OnGet()
        {
            GenerarYCalcularEstadisticas();
        }

        public IActionResult OnPost()
        {
            GenerarYCalcularEstadisticas();
            return Page();
        }

        private void GenerarYCalcularEstadisticas()
        {
            Random rand = new Random();
            int[] array = new int[20];
            
            // Generar 20 números aleatorios entre 0 y 100
            for (int i = 0; i < 20; i++)
            {
                array[i] = rand.Next(0, 101); // 0 a 100 inclusivo
            }

            NumerosOriginales = array;
            
            // Ordenar arreglo
            NumerosOrdenados = array.OrderBy(x => x).ToArray();

            // Calcular Suma
            Suma = NumerosOriginales.Sum();

            // Calcular Promedio
            Promedio = Math.Round((double)Suma / NumerosOriginales.Length, 2);

            // Calcular Mediana (Promedio de los dos centrales en un arreglo de longitud 20)
            int index1 = 9;  // 10mo elemento (0-indexed)
            int index2 = 10; // 11er elemento (0-indexed)
            Mediana = (NumerosOrdenados[index1] + NumerosOrdenados[index2]) / 2.0;

            // Calcular Moda (el o los números que más se repiten)
            var grupos = NumerosOriginales
                .GroupBy(n => n)
                .Select(g => new { Numero = g.Key, Frecuencia = g.Count() })
                .ToList();

            int maxFrecuencia = grupos.Max(g => g.Frecuencia);
            FrecuenciaModa = maxFrecuencia;

            if (maxFrecuencia > 1)
            {
                Modas = grupos
                    .Where(g => g.Frecuencia == maxFrecuencia)
                    .Select(g => g.Numero)
                    .OrderBy(n => n)
                    .ToList();
            }
            else
            {
                // Todos aparecen exactamente 1 vez
                Modas = new List<int>();
            }

            Calculated = true;
        }
    }
}
