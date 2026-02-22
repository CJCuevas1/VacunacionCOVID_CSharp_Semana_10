namespace VacunacionCovid.Models
{
    public class Ciudadano
    {
        public int Id { get; }
        public string Nombre { get; }

        public Ciudadano(int id)
        {
            Id = id;
            Nombre = $"Ciudadano {id}";
        }

        public override string ToString() => Nombre;
    }
}
