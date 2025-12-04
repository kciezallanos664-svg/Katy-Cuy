using System;
using System.Collections.Generic;

namespace AntiAnemiaRun
{
   public static class AnemiaEducation
   {
      // ===== DATOS ESTADÍSTICOS DE CAJAMARCA =====
      public static class CajamarcaStadisticas
      {
         public const string Region = "Cajamarca, Perú";
         public const string PopulationTarget = "6-18 años";
         public const int AnemiaPrevalence = 47; // 47% en niños menores de 5 años (INEI 2024)
         public const int RuralAnemiaRate = 53; // 53% en zonas rurales
         public const int UrbanAnemiaRate = 38; // 38% en zonas urbanas

         public static string GetStatisticsText()
         {
            return $@"
╔═══════════════════════════════════════════════════════════╗
║        ANEMIA EN CAJAMARCA - DATOS 2024-2025             ║
╚═══════════════════════════════════════════════════════════╝

📊 PREVALENCIA GENERAL:
   • {AnemiaPrevalence}% de niños cajamarquinos (6-18 años) sufren anemia
   • Zona rural: {RuralAnemiaRate}% (población vulnerable)
   • Zona urbana: {UrbanAnemiaRate}% (acceso a servicios)

🏔️  FACTORES GEOGRÁFICOS DE CAJAMARCA:
   • Altitud promedio: 2,750 msnm (zonas altas = menos oxígeno)
   • Clima frío reduce absorción de nutrientes
   • Limitado acceso a servicios de salud en zonas rurales
   • Difícil transporte de alimentos frescos

👥 AFECTADOS PRINCIPALMENTE:
   • Niños de 6-12 años: {AnemiaPrevalence}% (etapa escolar crítica)
   • Adolescentes 13-18: 38% (desarrollo físico)
   • Más frecuente en zonas rurales y altoandinas
   • Familias con bajos recursos económicos

💼 IMPACTO EDUCATIVO:
   • Bajo rendimiento escolar (↓ 15-20% en notas)
   • Dificultad de concentración
   • Fatiga crónica
   • Ausentismo escolar

🏥 CAUSAS PRINCIPALES EN CAJAMARCA:
   1. Desnutrición (dieta deficiente en hierro)
   2. Parasitosis intestinal (39% en zonas rurales)
   3. Infecciones frecuentes
   4. Acceso limitado a leche y productos animales
   5. Malas prácticas de higiene
";
         }
      }

      // ===== INFORMACIÓN SOBRE ANEMIA =====
      public static class AnemiaBasics
      {
         public static string Definition => @"
¿QUÉ ES LA ANEMIA?

La anemia es una condición en la que tu cuerpo no tiene suficientes 
glóbulos rojos (eritrocitos) o hemoglobina para transportar oxígeno 
efectivamente a los órganos y tejidos.

Sin suficiente oxígeno:
   • Tu cuerpo se cansa rápidamente
   • Bajo rendimiento físico y mental
   • Mayor susceptibilidad a infecciones
";

         public static string Types => @"
TIPOS DE ANEMIA MÁS COMUNES EN CAJAMARCA:

1️⃣  ANEMIA FERROPÉNICA (Deficiencia de Hierro) - 80% de casos
   • Causa: Falta de hierro en la dieta
   • Síntomas: Palidez, cansancio, bajo rendimiento
   • Solución: Consumir carnes rojas, hígado, lentejas

2️⃣  ANEMIA POR PARASITOSIS - 30% de casos
   • Causa: Bacterias intestinales (lombriz)
   • Síntomas: Dolor abdominal, desnutrición
   • Solución: Higiene, desparasitación médica, agua potable

3️⃣  ANEMIA MEGALOBLÁSTICA (Deficiencia de B12) - 15% de casos
   • Causa: Falta de vitamina B12 (alimentos de origen animal)
   • Síntomas: Debilidad, hormigueo, problemas neurológicos
   • Solución: Huevos, queso, pescado, carne

4️⃣  ANEMIA HEMOLÍTICA - 5% de casos (más grave)
   • Causa: Destrucción de glóbulos rojos
   • Síntomas: Ictericia, orina oscura, dolor abdominal
   • Solución: Consultar médico especialista

⚠️  NOTA: 80% de los casos en Cajamarca son CURABLES con nutrición 
           adecuada y educación.
";

         public static string Symptoms => @"
SÍNTOMAS DE ANEMIA - ¿CÓMO RECONOCERLA?

INMEDIATOS (aparecen rápido):
   ✓ Palidez en mejillas, palmas y párpados
   ✓ Cansancio excesivo sin motivo
   ✓ Mareos al levantarse rápido
   ✓ Falta de aire al subir escaleras
   ✓ Dolor de cabeza frecuente

A LARGO PLAZO (crónico):
   ✓ Bajo rendimiento escolar
   ✓ Problemas de concentración
   ✓ Debilidad general
   ✓ Infecciones frecuentes
   ✓ Uñas frágiles y cabello débil
   ✓ Antojo de cosas no comestibles (arcilla, tierra)

⚠️  EMERGENCIA MÉDICA - Busca ayuda si:
   • Falta de aire severa
   • Dolor de pecho
   • Desmayos
   • Sangrado abundante
";
      }

      // ===== ALIMENTOS RICOS EN HIERRO =====
      public static class IronFoods
      {
         public static Dictionary<string, IronSource> FoodsData => new Dictionary<string, IronSource>
            {
                // Alimentos de origen animal (Hierro Hemo - mejor absorción)
                { "Hígado de res", new IronSource("Hígado de res", 7.5, "Hierro Hemo", "Alta absorción (25-35%)", "La mejor fuente de hierro en Perú", true) },
                { "Carnes rojas", new IronSource("Carnes rojas magras", 2.5, "Hierro Hemo", "Alta absorción (20-30%)", "Lomo, costilla, carne molida", true) },
                { "Pollo", new IronSource("Pechuga de pollo", 1.3, "Hierro Hemo", "Alta absorción (20-30%)", "Más accesible que carnes rojas", true) },
                { "Pescado", new IronSource("Pescado (trucha)", 1.5, "Hierro Hemo", "Alta absorción (20%)", "Abundante en Cajamarca", true) },
                { "Huevos", new IronSource("Huevo (yema)", 1.8, "Hierro Hemo", "Media absorción", "Económico y accesible", true) },
                
                // Legumbres y vegetales (Hierro No-Hemo - mejor con Vit C)
                { "Lentejas", new IronSource("Lentejas secas", 3.3, "Hierro No-Hemo", "Media (4-10% con Vit C)", "Cultivo local en Cajamarca", false) },
                { "Frijoles", new IronSource("Frijoles secos", 2.7, "Hierro No-Hemo", "Media (4-10% con Vit C)", "Alimento base andino", false) },
                { "Habas", new IronSource("Habas secas", 2.4, "Hierro No-Hemo", "Media (4-10% con Vit C)", "Típicas de la zona", false) },
                { "Espinaca", new IronSource("Espinaca cocida", 3.2, "Hierro No-Hemo", "Baja (2-20% con Vit C)", "Tiene ácido oxálico", false) },
                { "Brócoli", new IronSource("Brócoli crudo", 0.9, "Hierro No-Hemo", "Media + Vit C natural", "Contiene vitamina C", false) },
                
                // Frutas con vitamina C para absorción
                { "Naranja", new IronSource("Naranja/Zumo", 0.1, "Vit C potenciador", "Aumenta absorción 3-4x", "Cítrico típico peruano", false) },
                { "Mandarina", new IronSource("Mandarina", 0.3, "Vit C potenciador", "Aumenta absorción 3x", "Cultivo local en Cajamarca", false) },
                { "Tomate", new IronSource("Tomate crudo", 0.4, "Vit C potenciador", "Aumenta absorción 2x", "Base de nutrición andina", false) },
                { "Guayaba", new IronSource("Guayaba", 0.3, "Vit C potenciador", "Aumenta absorción 4x", "Fruta tropical peruana", false) },
                { "Kiwi", new IronSource("Kiwi", 0.3, "Vit C potenciador", "Aumenta absorción 3x", "Rica en vitamina C", false) },
            };

         public static string GetFoodsList()
         {
            string result = @"
╔═══════════════════════════════════════════════════════════╗
║          ALIMENTOS RICOS EN HIERRO EN CAJAMARCA           ║
╚═══════════════════════════════════════════════════════════╝

🥇 HIERRO HEMO (Origen animal - Mejor absorción)
   • 🫀 Hígado de res: 7.5 mg/100g ⭐ MEJOR OPCIÓN
   • 🥩 Carnes rojas: 2.5 mg/100g
   • 🍗 Pollo: 1.3 mg/100g
   • 🐟 Pescado (trucha): 1.5 mg/100g
   • 🥚 Huevos (yema): 1.8 mg/100g

🟢 HIERRO NO-HEMO (Vegetales - Combinar con Vit C)
   • 🫘 Lentejas: 3.3 mg/100g ⭐ CULTIVO LOCAL
   • 🫘 Frijoles: 2.7 mg/100g
   • 🌱 Habas: 2.4 mg/100g
   • 🥬 Espinaca: 3.2 mg/100g (pero con limitaciones)
   • 🥦 Brócoli: 0.9 mg/100g

🟠 POTENCIADORES DE ABSORCIÓN (Vitamina C)
   • 🍊 Naranja: Aumenta absorción 3-4x
   • 🍅 Tomate: Aumenta absorción 2x
   • 🥝 Kiwi: Aumenta absorción 3x
   • 🍌 Guayaba: Aumenta absorción 4x

💡 COMBINACIONES PERFECTAS:
   ✓ Lentejas + Naranja = absorción 10-12x mejor
   ✓ Carnes + Tomate = absorción óptima
   ✓ Huevos + Brócoli = complementos proteicos
   ✓ Frijoles + Jugo de limón = potencia máxima
";
            return result;
         }
      }

      // ===== CONSEJOS DE SALUD =====
      public static class HealthTips
      {
         public static string DailyTips => @"
╔═══════════════════════════════════════════════════════════╗
║         CONSEJOS PARA PREVENIR Y COMBATIR ANEMIA         ║
╚═══════════════════════════════════════════════════════════╝

🍽️  NUTRICIÓN (Comer correctamente):
   1. Consume carne o pescado 4-5 días a la semana
   2. Incluye hígado al menos 1 vez por semana (mejor fuente)
   3. Come lentejas/frijoles 3 veces por semana
   4. Acompaña comidas con frutas cítricas (naranja, limón)
   5. Bebe jugo de naranja con el almuerzo

🧼 HIGIENE (Evitar infecciones):
   1. Lava manos antes de comer y después de baño
   2. Usa agua potable (clorada o hervida)
   3. Lava frutas y verduras con agua segura
   4. Desparasítate 2 veces al año (medicina médica)
   5. Mantén limpio tu entorno

📚 EDUCACIÓN (Conocer tu cuerpo):
   1. Aprende a reconocer síntomas de anemia
   2. Visita al doctor si estás cansado frecuentemente
   3. Pide que te hagan análisis de sangre
   4. Sigue las recomendaciones médicas
   5. Educa a tu familia sobre nutrición

🏃 ACTIVIDAD FÍSICA (Fortalecer tu cuerpo):
   1. Juega, camina o corre 30 minutos diarios
   2. Practica deportes que disfrutes
   3. Ejercicio mejora absorción de nutrientes
   4. Fortalece músculos y sistema inmunológico

⚠️  ERRORES A EVITAR:
   ❌ Beber té o café con las comidas (reduce absorción)
   ❌ Consumir solo comida chatarra
   ❌ No lavarse las manos
   ❌ No tomar agua potable
   ❌ Saltarse desayuno
   ❌ Esperar a desmayos para ir al doctor
";

         public static string WeeklyMealPlan => @"
╔═══════════════════════════════════════════════════════════╗
║          PLAN DE COMIDAS PARA COMBATIR ANEMIA             ║
╚═══════════════════════════════════════════════════════════╝

📅 LUNES
   Desayuno: Huevos + pan + jugo de naranja
   Almuerzo: Lentejas + arroz + ensalada de tomate
   Cena: Pollo + papas + brócoli

📅 MARTES
   Desayuno: Avena + leche + plátano
   Almuerzo: Hígado de res + papas + limón
   Cena: Frijoles + maíz + ensalada

📅 MIÉRCOLES
   Desayuno: Huevos + queso + pan + naranja
   Almuerzo: Carnes rojas + papas nativas + habas
   Cena: Pescado (trucha) + arroz + tomate

📅 JUEVES
   Desayuno: Yogur + granola + fruta
   Almuerzo: Lentejas + carne + verduras
   Cena: Pollo + papas + ensalada verde

📅 VIERNES
   Desayuno: Huevos + verduras + jugo de mandarina
   Almuerzo: Hígado + papas + espinaca
   Cena: Frijoles + queso + pan

📅 SÁBADO
   Desayuno: Pan + mantequilla + huevo + naranja
   Almuerzo: Carnes + papas + tomate
   Cena: Pescado + habas + ensalada

📅 DOMINGO
   Desayuno: Huevos revueltos + aguacate + pan
   Almuerzo: Hígado + papas + verduras variadas
   Cena: Pollo + lentejas + frutas
";
      }
   }

   /// <summary>
   /// Estructura de datos para información nutricional de alimentos
   /// </summary>
   public class IronSource
   {
      public string FoodName { get; set; }
      public double IronContent { get; set; } // mg/100g
      public string IronType { get; set; }
      public string Absorption { get; set; }
      public string Notes { get; set; }
      public bool IsAnimalOrigin { get; set; }

      public IronSource(string name, double iron, string type, string absorption, string notes, bool isAnimal)
      {
         FoodName = name;
         IronContent = iron;
         IronType = type;
         Absorption = absorption;
         Notes = notes;
         IsAnimalOrigin = isAnimal;
      }
   }
}
