namespace RhFrontendWebForms.Models
{
    /// <summary>Espelha CargoCreateDTO da API (usado embutido em outros DTOs).</summary>
    public class Cargo
    {
        public string Nome { get; set; }
    }

    /// <summary>Espelha CargoReadDTO da API.</summary>
    public class CargoRead
    {
        public long Id { get; set; }
        public string Nome { get; set; }
    }
}
