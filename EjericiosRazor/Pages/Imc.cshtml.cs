using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjericiosRazor.Pages
{
    public class ImcModel : PageModel
    {
        [BindProperty]
        public double? Peso { get; set; }

        [BindProperty]
        public double? Altura { get; set; }

        public double? ImcValue { get; set; }
        public string Clasificacion { get; set; }
        public string Recomendacion { get; set; }
        public string AlertClass { get; set; }
        public string ImcSvg { get; set; }
        public double PointerPercentage { get; set; }
        
        // Propiedades para almacenar la imagen en Base64
        public string ImageSrc { get; set; }
        public string ImageError { get; set; }
        
        public bool Calculated { get; set; } = false;

        public void OnGet()
        {
            Calculated = false;
        }

        public IActionResult OnPost()
        {
            if (Peso == null || Altura == null || Peso <= 0 || Altura <= 0)
            {
                ModelState.AddModelError(string.Empty, "Por favor ingrese valores de peso y altura válidos y mayores a cero.");
                return Page();
            }

            // Evitar valores absurdos
            if (Altura > 3)
            {
                // Si ingresan altura en centímetros (ej. 175) en lugar de metros (1.75)
                Altura = Altura / 100.0;
            }

            double alturaM = Altura.Value;
            double pesoKg = Peso.Value;

            double imc = pesoKg / (alturaM * alturaM);
            ImcValue = Math.Round(imc, 2);
            Calculated = true;

            string imagePath = "";

            // Determinar clasificación, recomendaciones e imagen correspondiente
            if (imc < 18)
            {
                Clasificacion = "Peso Bajo";
                AlertClass = "result-box-primary";
                Recomendacion = "Se recomienda aumentar la ingesta calórica diaria de forma saludable, incluyendo alimentos ricos en nutrientes (frutos secos, legumbres, grasas saludables) y realizar entrenamiento de fuerza para ganar masa muscular. Considere consultar a un nutricionista.";
                imagePath = "C:\\Users\\damia\\Downloads\\pesobajo.png";
                PointerPercentage = Math.Max(5, Math.Min(20, ((imc - 10) / 8.0) * 20.0));
            }
            else if (imc >= 18 && imc < 25)
            {
                Clasificacion = "Peso Normal (Saludable)";
                AlertClass = "result-box-success";
                Recomendacion = "¡Excelente! Te encuentras en un rango óptimo y saludable. Continúa con una dieta equilibrada rica en vegetales, frutas, granos enteros y proteínas magras. Combínalo con al menos 150 minutos de actividad física semanal e hidratación constante.";
                imagePath = "C:\\Users\\damia\\Downloads\\pesonormal.jpg";
                PointerPercentage = 20 + (((imc - 18) / 7.0) * 25.0);
            }
            else if (imc >= 25 && imc < 27)
            {
                Clasificacion = "Sobrepeso";
                AlertClass = "result-box-warning";
                Recomendacion = "Estás ligeramente por encima del rango saludable. Sería beneficioso ajustar el tamaño de las porciones, reducir azúcares añadidos, carbohidratos refinados y alimentos procesados. Incrementa el ejercicio de tipo cardiovascular como caminar, trotar o ciclismo.";
                imagePath = "C:\\Users\\damia\\Downloads\\sobrepeso1.jpg";
                PointerPercentage = 45 + (((imc - 25) / 2.0) * 15.0);
            }
            else if (imc >= 27 && imc < 30)
            {
                Clasificacion = "Obesidad Grado I";
                AlertClass = "result-box-danger";
                Recomendacion = "Te encuentras en la categoría de Obesidad Grado I. Se recomienda iniciar cambios moderados pero firmes en el estilo de vida. Un plan nutricional enfocado en el déficit calórico gradual y el aumento de la actividad física de bajo impacto (evitando lesiones de articulaciones) será clave.";
                imagePath = "C:\\Users\\damia\\Downloads\\sobrepeso2.jpg";
                PointerPercentage = 60 + (((imc - 27) / 3.0) * 15.0);
            }
            else if (imc >= 30 && imc < 40)
            {
                Clasificacion = "Obesidad Grado II";
                AlertClass = "result-box-danger";
                Recomendacion = "Esta clasificación indica un riesgo moderado-alto de desarrollar comorbilidades (como hipertensión, diabetes tipo II y problemas respiratorios). Es de vital importancia consultar a un médico y a un nutricionista titulado para estructurar un programa integral y guiado.";
                imagePath = "C:\\Users\\damia\\Downloads\\sobrepeso3.jpg";
                PointerPercentage = 75 + (((imc - 30) / 10.0) * 15.0);
            }
            else
            {
                Clasificacion = "Obesidad Grado III (Mórbida)";
                AlertClass = "result-box-danger";
                Recomendacion = "Usted se encuentra en el rango de Obesidad Mórbida, lo cual conlleva un riesgo severo para su salud cardíaca, endocrina y metabólica. Se requiere con carácter de urgencia el apoyo de un equipo médico multidisciplinario (cardiólogos, endocrinólogos, nutricionistas) para prevenir complicaciones graves.";
                imagePath = "C:\\Users\\damia\\Downloads\\obesidad.jpg";
                PointerPercentage = 90 + Math.Min(10, ((imc - 40) / 20.0) * 10.0);
            }

            // Cargar la imagen de forma segura y convertirla a Base64 para mostrarla en el navegador
            try
            {
                if (System.IO.File.Exists(imagePath))
                {
                    byte[] imageBytes = System.IO.File.ReadAllBytes(imagePath);
                    string base64 = Convert.ToBase64String(imageBytes);
                    string extension = System.IO.Path.GetExtension(imagePath).ToLower();
                    string mimeType = extension == ".png" ? "image/png" : "image/jpeg";
                    ImageSrc = $"data:{mimeType};base64,{base64}";
                }
                else
                {
                    ImageError = $"Imagen no encontrada en la ruta especificada: {imagePath}";
                }
            }
            catch (Exception ex)
            {
                ImageError = $"Error al leer la imagen: {ex.Message}";
            }

            return Page();
        }
    }
}
