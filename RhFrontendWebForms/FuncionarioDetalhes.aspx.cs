using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;
using RhFrontendWebForms.Models;
using RhFrontendWebForms.Services;

namespace RhFrontendWebForms
{
    public partial class FuncionarioDetalhes : Page
    {
        protected Literal litErro;
        protected Literal litMensagem;
        protected Panel pnlConteudo;
        protected Literal litNome;
        protected Literal litCargo;
        protected Literal litDataAdmissao;
        protected Literal litSalario;
        protected Literal litStatus;
        protected HyperLink linkEditar;
        protected Button btnDesligar;
        protected Literal litFeriasVazio;
        protected GridView gridFerias;
        protected Literal litHistoricoVazio;
        protected GridView gridHistorico;

        private long? FuncionarioId
        {
            get
            {
                var valor = Request.QueryString["id"];
                return long.TryParse(valor, out var id) ? (long?)id : null;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!FuncionarioId.HasValue)
                {
                    MostrarErro("Funcionário não informado.");
                    return;
                }

                RegisterAsyncTask(new PageAsyncTask(CarregarAsync));
            }
        }

        private async Task CarregarAsync()
        {
            var id = FuncionarioId.Value;

            try
            {
                var detalhes = await RhApiClient.ObterDetalhesFuncionarioAsync(id);

                litNome.Text = System.Web.HttpUtility.HtmlEncode(detalhes.Nome);
                litCargo.Text = System.Web.HttpUtility.HtmlEncode(detalhes.Cargos.FirstOrDefault()?.Nome ?? "-");
                litDataAdmissao.Text = detalhes.DataAdmissao.ToString("dd/MM/yyyy");
                litSalario.Text = detalhes.Salario.ToString("N2");
                litStatus.Text = detalhes.Status
                    ? "<span class='status-pill status-ativo'>Ativo</span>"
                    : "<span class='status-pill status-inativo'>Inativo</span>";

                linkEditar.NavigateUrl = $"FuncionarioForm.aspx?id={id}";
                btnDesligar.Visible = detalhes.Status;

                pnlConteudo.Visible = true;
            }
            catch (Exception ex)
            {
                MostrarErro(ex is RhApiException ? ex.Message : "Funcionário não encontrado.");
                return;
            }

            try
            {
                var ferias = await RhApiClient.ListarFeriasPorFuncionarioAsync(id);
                gridFerias.DataSource = ferias;
                gridFerias.DataBind();
                litFeriasVazio.Visible = ferias.Count == 0;
                gridFerias.Visible = ferias.Count > 0;
            }
            catch
            {
                litFeriasVazio.Visible = true;
                gridFerias.Visible = false;
            }

            try
            {
                var historico = await RhApiClient.ListarHistoricoPorFuncionarioAsync(id);
                gridHistorico.DataSource = historico;
                gridHistorico.DataBind();
                litHistoricoVazio.Visible = historico.Count == 0;
                gridHistorico.Visible = historico.Count > 0;
            }
            catch
            {
                litHistoricoVazio.Visible = true;
                gridHistorico.Visible = false;
            }
        }

        protected void btnDesligar_Click(object sender, EventArgs e)
        {
            if (!FuncionarioId.HasValue)
            {
                return;
            }

            RegisterAsyncTask(new PageAsyncTask(DesligarAsync));
        }

        private async Task DesligarAsync()
        {
            var id = FuncionarioId.Value;

            try
            {
                var detalhes = await RhApiClient.ObterDetalhesFuncionarioAsync(id);
                var cargoAtual = detalhes.Cargos.FirstOrDefault()?.Nome ?? "";

                await RhApiClient.AtualizarFuncionarioAsync(new FuncionarioComCargoUpdate
                {
                    Id = id,
                    Nome = detalhes.Nome,
                    DataAdmissao = detalhes.DataAdmissao,
                    Salario = detalhes.Salario,
                    Status = false,
                    CargoAntigo = new Cargo { Nome = cargoAtual },
                    CargoNovo = new Cargo { Nome = cargoAtual }
                });

                litMensagem.Text = "<div class='mensagem-sucesso'>Funcionário desligado.</div>";
                litMensagem.Visible = true;

                await CarregarAsync();
            }
            catch (Exception ex)
            {
                MostrarErro(ex is RhApiException ? ex.Message : "Não foi possível desligar o funcionário.");
            }
        }

        private void MostrarErro(string mensagem)
        {
            litErro.Text = $"<div class='mensagem-erro'>{System.Web.HttpUtility.HtmlEncode(mensagem)}</div>";
            litErro.Visible = true;
        }
    }
}
