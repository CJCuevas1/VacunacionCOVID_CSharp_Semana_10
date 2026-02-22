using System;
using System.Collections.Generic;
using System.Linq;
using VacunacionCovid.Models;
using VacunacionCovid.Services;

namespace VacunacionCovid.Utils
{
    public static class ImpresorResultados
    {
        public static void ImprimirResumen(
            HashSet<int> universo,
            HashSet<int> pfizer,
            HashSet<int> astra,
            ResultadoListados r)
        {
            Console.WriteLine("==============================================");
            Console.WriteLine("   CAMPAÑA DE VACUNACIÓN COVID-19 (FICTICIA)");
            Console.WriteLine("==============================================");
            Console.WriteLine($"Total ciudadanos (U): {universo.Count}");
            Console.WriteLine($"Vacunados Pfizer (P): {pfizer.Count}");
            Console.WriteLine($"Vacunados AstraZeneca (A): {astra.Count}");

            Console.WriteLine("\n--- LISTADOS SOLICITADOS (Teoría de Conjuntos) ---");

            ImprimirLista("1) Ciudadanos NO vacunados  -> U - (P ∪ A)", r.NoVacunados, 20);
            ImprimirLista("2) Ciudadanos con AMBAS dosis -> P ∩ A", r.AmbasDosis, 50); // aquí puedes mostrar todos si son pocos
            ImprimirLista("3) Ciudadanos SOLO Pfizer -> P - A", r.SoloPfizer, 20);
            ImprimirLista("4) Ciudadanos SOLO AstraZeneca -> A - P", r.SoloAstraZeneca, 20);
        }

        private static void ImprimirLista(string titulo, HashSet<int> ids, int maxMostrar)
        {
            Console.WriteLine($"\n{titulo}");
            Console.WriteLine($"Cantidad: {ids.Count}");
            Console.WriteLine("----------------------------------------------");

            var ordenados = ids.OrderBy(x => x).ToList();

            int mostrar = Math.Min(maxMostrar, ordenados.Count);
            for (int i = 0; i < mostrar; i++)
            {
                var c = new Ciudadano(ordenados[i]);
                Console.WriteLine(c.ToString());
            }

            if (ordenados.Count > maxMostrar)
            {
                Console.WriteLine($"... (mostrando {mostrar} de {ordenados.Count})");
            }
        }
    }
}
