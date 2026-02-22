using System;
using System.Collections.Generic;

namespace VacunacionCovid.Data
{
    public static class GeneradorDatos
    {
        public static HashSet<int> GenerarUniversoCiudadanos(int total)
        {
            if (total <= 0) throw new ArgumentException("El total debe ser mayor que 0.");

            var universo = new HashSet<int>();
            for (int i = 1; i <= total; i++)
                universo.Add(i);

            return universo;
        }

        public static HashSet<int> GenerarVacunadosPfizer(int cantidad, HashSet<int> universo)
        {
            return GenerarSubconjuntoAleatorio(cantidad, universo, semilla: 2026);
        }

        public static HashSet<int> GenerarVacunadosAstraZeneca(int cantidad, HashSet<int> universo)
        {
            return GenerarSubconjuntoAleatorio(cantidad, universo, semilla: 777);
        }

        private static HashSet<int> GenerarSubconjuntoAleatorio(int cantidad, HashSet<int> universo, int semilla)
        {
            if (universo == null || universo.Count == 0)
                throw new ArgumentException("El universo no puede ser nulo o vacío.");

            if (cantidad < 0 || cantidad > universo.Count)
                throw new ArgumentException("La cantidad solicitada es inválida.");

            var random = new Random(semilla);
            var seleccionados = new HashSet<int>();

            // Selección aleatoria sin repetir
            while (seleccionados.Count < cantidad)
            {
                int id = random.Next(1, universo.Count + 1); // asume universo 1..N
                if (universo.Contains(id))
                    seleccionados.Add(id);
            }

            return seleccionados;
        }
    }
}
