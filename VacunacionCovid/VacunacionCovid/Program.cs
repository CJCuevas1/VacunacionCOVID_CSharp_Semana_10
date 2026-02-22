using System;
using System.Collections.Generic;
using VacunacionCovid.Data;
using VacunacionCovid.Services;
using VacunacionCovid.Utils;

namespace VacunacionCovid
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // 1) Generar datos ficticios
            HashSet<int> universo = GeneradorDatos.GenerarUniversoCiudadanos(500);
            HashSet<int> pfizer = GeneradorDatos.GenerarVacunadosPfizer(75, universo);
            HashSet<int> astra = GeneradorDatos.GenerarVacunadosAstraZeneca(75, universo);

            // 2) Procesar con teoría de conjuntos
            var resultados = VacunacionService.ObtenerListados(universo, pfizer, astra);

            // 3) Mostrar resultados
            ImpresorResultados.ImprimirResumen(universo, pfizer, astra, resultados);

            Console.WriteLine("\nPresiona una tecla para salir...");
            Console.ReadKey();
        }
    }
}
