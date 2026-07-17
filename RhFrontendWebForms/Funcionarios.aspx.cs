using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;
using RhFrontendWebForms.Models;
using RhFrontendWebForms.Services;

namespace RhFrontendWebForms
{
    public partial class Funcionarios : Page
    {
        protected DropDownList ddlCargo;
        protected GridView gridFuncionarios;
        protected Literal litVazio;
        protected Literal litErro;
        protected Literal litMensagem;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                RegisterAsyncTask(new PageAsyncTask(CarregarCargosEListaAsync));
            }
        }

        protected void ddlCargo_SelectedIndexChanged(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(CarregarListaAsync));
        }

        protected void gridFuncionarios_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Desligar")
            {
                var id = Convert.ToInt64(e.CommandArgument);
                RegisterAsyncTask(new PageAsyncTask(() => DesligarAsync(id)));
            }
        }

        private async Task CarregarCargosEListaAsync()
        {
            try
            {
                var cargos = await RhApiClient.ListarCargosAsync();
                ddlCargo.Items.Clear();
                ddlCargo.Items.Add(new ListItem("Todos os cargos", ""));
                foreach (var cargo in cargos)
                {
                    ddlCargo.Items.Add(new ListItem(cargo.Nome, cargo.Nome));
                }
            }
            catch
            {
                // Segue sem opções de filtro; a listagem completa abaixo ainda funciona.
            }

            await CarregarListaAsync();
        }

        private async Task CarregarListaAsync()
        {
            try
            {
                var cargoSelecionado = ddlCargo.SelectedValue;
                var funcionarios = string.IsNullOrEmpty(cargoSelecionado)
                    ? await RhApiClient.ListarFuncionariosAsync()
                    : await RhApiClient.ListarFuncionariosPorCargoAsync(cargoSelecionado);

                gridFuncionarios.DataSource = funcionarios;
                gridFuncionarios.DataBind();
                litVazio.Visible = funcionarios.Count == 0;
                gridFuncionarios.Visible = funcionarios.Count > 0;
            }
            catch (Exception ex)
            {
                MostrarErro(ex is RhApiException ? ex.Message : "Não foi possível carregar os funcionários.");
            }
        }

        private async Task DesligarAsync(long id)
        {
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

                MostrarMensagem($"{System.Web.HttpUtility.HtmlEncode(detalhes.Nome)} foi desligado(a).");
                await CarregarListaAsync();
            }
            catch (Exception ex)
            {
                MostrarErro(ex is RhApiException ? ex.Message : "Não foi possível desligar o funcionário.");
            }
        }

        protected string ConfirmarDesligamento(object nome)
        {
            var nomeTexto = (nome ?? "").ToString().Replace("'", "\\'");
            return $"return confirm('Confirma o desligamento de {nomeTexto}?');";
        }

        private void MostrarErro(string mensagem)
        {
            litErro.Text = $"<div class='mensagem-erro'>{System.Web.HttpUtility.HtmlEncode(mensagem)}</div>";
            litErro.Visible = true;
        }

        private void MostrarMensagem(string mensagemHtml)
        {
            litMensagem.Text = $"<div class='mensagem-sucesso'>{mensagemHtml}</div>";
            litMensagem.Visible = true;
        }
    }
}
