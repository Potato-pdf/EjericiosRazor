using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjericiosRazor.Pages
{
    public class CesarModel : PageModel
    {
        [BindProperty]
        public string Mensaje { get; set; }

        [BindProperty]
        public int Desplazamiento { get; set; } = 3;

        [BindProperty]
        public string Operacion { get; set; } = "cifrar";

        [BindProperty]
        public string TipoAlfabeto { get; set; } = "latin25";

        public string Resultado { get; set; }
        public bool Calculated { get; set; } = false;
        public List<KeyValuePair<string, string>> LetrasMapeadas { get; set; } = new List<KeyValuePair<string, string>>();

        // Alfabeto latino de 25 caracteres (sin W)
        private static readonly string AlfabetoLatin25String = "ABCDEFGHIJKLMNOPQRSTUVXYZ";
        
        private static readonly string AlfabetoEsp27String = "ABCDEFGHIJKLMNÑOPQRSTUVWXYZ"; // 27 letras
        private static readonly string AlfabetoEng26String = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"; // 26 letras

        public void OnGet()
        {
            Calculated = false;
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(Mensaje))
            {
                ModelState.AddModelError(string.Empty, "Por favor ingrese un mensaje para procesar.");
                return Page();
            }

            if (Desplazamiento < 0)
            {
                ModelState.AddModelError(string.Empty, "El desplazamiento debe ser un número entero positivo.");
                return Page();
            }

            // Seleccionar el alfabeto correspondiente
            string alfabeto = TipoAlfabeto switch
            {
                "es27" => AlfabetoEsp27String,
                "en26" => AlfabetoEng26String,
                _ => AlfabetoLatin25String
            };

            int n = Desplazamiento;
            Resultado = ProcesarCesar(Mensaje, n, Operacion == "cifrar", alfabeto);
            Calculated = true;

            // Generar ejemplos interactivos de mapeo
            GenerarEjemplosDeMapeo(n, Operacion == "cifrar", alfabeto);

            return Page();
        }

        private string ProcesarCesar(string texto, int shift, bool cifrar, string alfabeto)
        {
            int L = alfabeto.Length;
            char[] resultado = new char[texto.Length];

            for (int i = 0; i < texto.Length; i++)
            {
                char c = texto[i];
                char cUpper = char.ToUpper(c);
                int idx = alfabeto.IndexOf(cUpper);

                if (idx != -1)
                {
                    int newIdx;
                    if (cifrar)
                    {
                        newIdx = (idx + (shift % L) + L) % L;
                    }
                    else
                    {
                        newIdx = (idx - (shift % L) + L) % L;
                    }

                    char nuevoCaracter = alfabeto[newIdx];
                    // Preservar la capitalización original
                    resultado[i] = char.IsLower(c) ? char.ToLower(nuevoCaracter) : nuevoCaracter;
                }
                else
                {
                    // No está en el alfabeto (ej. espacios, puntuación, números), queda intacto
                    resultado[i] = c;
                }
            }

            return new string(resultado);
        }

        private void GenerarEjemplosDeMapeo(int shift, bool cifrar, string alfabeto)
        {
            // Tomamos una muestra de letras para mostrar el mapeo visual: A, E, I, O, S, T, X, Z (o Ñ si es español)
            char[] muestra = TipoAlfabeto == "es27" 
                ? new char[] { 'A', 'E', 'I', 'Ñ', 'S', 'T', 'X', 'Z' }
                : new char[] { 'A', 'E', 'I', 'L', 'S', 'T', 'X', 'Z' };

            foreach (char c in muestra)
            {
                int idx = alfabeto.IndexOf(c);
                if (idx != -1)
                {
                    int newIdx = cifrar 
                        ? (idx + (shift % alfabeto.Length) + alfabeto.Length) % alfabeto.Length
                        : (idx - (shift % alfabeto.Length) + alfabeto.Length) % alfabeto.Length;

                    LetrasMapeadas.Add(new KeyValuePair<string, string>(c.ToString(), alfabeto[newIdx].ToString()));
                }
            }
        }
    }
}
