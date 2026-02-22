using System;
using System.Collections.Generic;
using System.Linq;

namespace VacunacionCovid.Services
{
    public static class VacunacionService
    {
        public static ResultadoListados ObtenerListados(
            HashSet<int> universo,
            HashSet<int> pfizer,
            HashSet<int> astraZeneca)
        {
            if (universo == null || pfizer == null || astraZeneca == null)
                throw new ArgumentNullException("Los conjuntos no pueden ser nulos.");

            // Unión: P ∪ A
            var vacunadosAlMenosUna = new HashSet<int>(pfizer);
            vacunadosAlMenosUna.UnionWith(astraZeneca);

            // No vacunados: U - (P ∪ A)
            var noVacunados = new HashSet<int>(universo);
            noVacunados.ExceptWith(vacunadosAlMenosUna);

            // Ambas dosis: P ∩ A
            var ambasDosis = new HashSet<int>(pfizer);
            ambasDosis.IntersectWith(astraZeneca);

            // Solo Pfizer: P - A
            var soloPfizer = new HashSet<int>(pfizer);
            soloPfizer.ExceptWith(astraZeneca);

            // Solo AstraZeneca: A - P
            var soloAstraZeneca = new HashSet<int>(astraZeneca);
            soloAstraZeneca.ExceptWith(pfizer);

            return new ResultadoListados(
                noVacunados,
                ambasDosis,
                soloPfizer,
                soloAstraZeneca
            );
        }
    }

    public sealed class ResultadoListados
    {
        public HashSet<int> NoVacunados { get; }
        public HashSet<int> AmbasDosis { get; }
        public HashSet<int> SoloPfizer { get; }
        public HashSet<int> SoloAstraZeneca { get; }

        public ResultadoListados(
            HashSet<int> noVacunados,
            HashSet<int> ambasDosis,
            HashSet<int> soloPfizer,
            HashSet<int> soloAstraZeneca)
        {
            NoVacunados = noVacunados;
            AmbasDosis = ambasDosis;
            SoloPfizer = soloPfizer;
            SoloAstraZeneca = soloAstraZeneca;
        }
    }
}
