using System;

namespace RhFrontendWebForms.Models
{
    /// <summary>Espelha FeriasReadDTO.</summary>
    public class Ferias
    {
        public long Id { get; set; }
        public long IdFuncionario { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public string Status { get; set; }
    }

    /// <summary>Espelha FeriasCreateDTO.</summary>
    public class FeriasCreate
    {
        public long IdFuncionario { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
    }

    /// <summary>Espelha FeriasUpdateDTO.</summary>
    public class FeriasUpdate
    {
        public long Id { get; set; }
        public long IdFuncionario { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
    }
}
