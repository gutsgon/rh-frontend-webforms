using System;
using System.Collections.Generic;

namespace RhFrontendWebForms.Models
{
    /// <summary>Espelha FuncionarioReadDTO (listagem simples, sem cargo).</summary>
    public class FuncionarioRead
    {
        public long Id { get; set; }
        public string Nome { get; set; }
        public DateTime DataAdmissao { get; set; }
        public decimal Salario { get; set; }
        public bool Status { get; set; }
    }

    /// <summary>Espelha FuncionarioComCargoReadDTO (retorno de criar/atualizar).</summary>
    public class FuncionarioComCargo
    {
        public long Id { get; set; }
        public string Nome { get; set; }
        public DateTime DataAdmissao { get; set; }
        public decimal Salario { get; set; }
        public bool Status { get; set; }
        public Cargo Cargo { get; set; }
    }

    /// <summary>Espelha FuncionarioComCargoCreateDTO.</summary>
    public class FuncionarioComCargoCreate
    {
        public string Nome { get; set; }
        public DateTime DataAdmissao { get; set; }
        public decimal Salario { get; set; }
        public bool Status { get; set; }
        public Cargo Cargo { get; set; }
    }

    /// <summary>Espelha FuncionarioComCargoUpdateDTO.</summary>
    public class FuncionarioComCargoUpdate
    {
        public long Id { get; set; }
        public string Nome { get; set; }
        public DateTime DataAdmissao { get; set; }
        public decimal Salario { get; set; }
        public bool Status { get; set; }
        public Cargo CargoAntigo { get; set; }
        public Cargo CargoNovo { get; set; }
    }

    /// <summary>Espelha o item de férias embutido em FuncionarioDetalhesDTO.Ferias (FeriasCreateDTO).</summary>
    public class FeriasResumo
    {
        public long IdFuncionario { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
    }

    /// <summary>Espelha FuncionarioDetalhesDTO — não tem Id (a API não devolve); o chamador já sabe o id da consulta.</summary>
    public class FuncionarioDetalhes
    {
        public string Nome { get; set; }
        public DateTime DataAdmissao { get; set; }
        public decimal Salario { get; set; }
        public bool Status { get; set; }
        public List<Cargo> Cargos { get; set; } = new List<Cargo>();
        public List<FeriasResumo> Ferias { get; set; } = new List<FeriasResumo>();
    }

    /// <summary>Espelha FuncionarioMediaSalarioDTO.</summary>
    public class FuncionarioMediaSalario
    {
        public decimal SalarioMedio { get; set; }
    }
}
