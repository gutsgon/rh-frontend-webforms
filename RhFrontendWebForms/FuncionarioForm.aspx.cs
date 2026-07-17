using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;
using RhFrontendWebForms.Models;
using RhFrontendWebForms.Services;

namespace RhFrontendWebForms
{
    public partial class FuncionarioForm : Page
    {
        protected Literal litTitulo;
        protected Literal litErro;
        protected HiddenField hidCargoOriginal;
        protected TextBox txtNome;
        protected TextBox txtDataAdmissao;
        protected TextBox txtSalario;
        protected DropDownList ddlCargo;
        protected TextBox txtNovoCargo;
        protected CheckBox chkStatus;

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
                litTitulo.Text = FuncionarioId.HasValue ? "Editar funcionário" : "Novo funcionário";
                RegisterAsyncTask(new PageAsyncTask(CarregarDadosIniciaisAsync));
            }
        }

        private async Task CarregarDadosIniciaisAsync()
        {
            await CarregarCargosAsync();

            if (!FuncionarioId.HasValue)
            {
                return;
            }

            try
            {
                var detalhes = await RhApiClient.ObterDetalhesFuncionarioAsync(FuncionarioId.Value);
                var cargoAtual = detalhes.Cargos.FirstOrDefault()?.Nome ?? "";

                txtNome.Text = detalhes.Nome;
                txtDataAdmissao.Text = detalhes.DataAdmissao.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                txtSalario.Text = detalhes.Salario.ToString(CultureInfo.InvariantCulture);
                chkStatus.Checked = detalhes.Status;
                hidCargoOriginal.Value = cargoAtual;

                if (ddlCargo.Items.FindByValue(cargoAtual) != null)
                {
                    ddlCargo.SelectedValue = cargoAtual;
                }
            }
            catch (Exception ex)
            {
                MostrarErro(ex is RhApiException ? ex.Message : "Não foi possível carregar os dados do funcionário.");
            }
        }

        private async Task CarregarCargosAsync()
        {
            try
            {
                var cargos = await RhApiClient.ListarCargosAsync();
                ddlCargo.Items.Clear();
                ddlCargo.Items.Add(new ListItem("Selecione...", ""));
                foreach (var cargo in cargos)
                {
                    ddlCargo.Items.Add(new ListItem(cargo.Nome, cargo.Nome));
                }
            }
            catch (Exception ex)
            {
                MostrarErro(ex is RhApiException ? ex.Message : "Não foi possível carregar a lista de cargos.");
            }
        }

        protected void btnNovoCargo_Click(object sender, EventArgs e)
        {
            var nome = (txtNovoCargo.Text ?? "").Trim();
            if (string.IsNullOrEmpty(nome))
            {
                return;
            }

            RegisterAsyncTask(new PageAsyncTask(() => CriarCargoAsync(nome)));
        }

        private async Task CriarCargoAsync(string nome)
        {
            await CarregarCargosAsync();

            try
            {
                var cargo = await RhApiClient.CriarCargoAsync(nome);
                if (ddlCargo.Items.FindByValue(cargo.Nome) == null)
                {
                    ddlCargo.Items.Add(new ListItem(cargo.Nome, cargo.Nome));
                }
                ddlCargo.SelectedValue = cargo.Nome;
                txtNovoCargo.Text = "";
            }
            catch (Exception ex)
            {
                MostrarErro(ex is RhApiException ? ex.Message : "Não foi possível criar o cargo (talvez ele já exista).");
            }
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            RegisterAsyncTask(new PageAsyncTask(SalvarAsync));
        }

        private async Task SalvarAsync()
        {
            DateTime dataAdmissao;
            decimal salario;

            if (!DateTime.TryParseExact(txtDataAdmissao.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dataAdmissao))
            {
                MostrarErro("Data de admissão inválida.");
                return;
            }

            if (!decimal.TryParse(txtSalario.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out salario))
            {
                MostrarErro("Salário inválido.");
                return;
            }

            var nome = txtNome.Text.Trim();
            var cargoSelecionado = ddlCargo.SelectedValue;

            try
            {
                if (FuncionarioId.HasValue)
                {
                    await RhApiClient.AtualizarFuncionarioAsync(new FuncionarioComCargoUpdate
                    {
                        Id = FuncionarioId.Value,
                        Nome = nome,
                        DataAdmissao = dataAdmissao,
                        Salario = salario,
                        Status = chkStatus.Checked,
                        CargoAntigo = new Cargo { Nome = hidCargoOriginal.Value },
                        CargoNovo = new Cargo { Nome = cargoSelecionado }
                    });

                    Response.Redirect($"FuncionarioDetalhes.aspx?id={FuncionarioId.Value}", false);
                }
                else
                {
                    var novo = await RhApiClient.CriarFuncionarioAsync(new FuncionarioComCargoCreate
                    {
                        Nome = nome,
                        DataAdmissao = dataAdmissao,
                        Salario = salario,
                        Status = chkStatus.Checked,
                        Cargo = new Cargo { Nome = cargoSelecionado }
                    });

                    Response.Redirect($"FuncionarioDetalhes.aspx?id={novo.Id}", false);
                }

                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                MostrarErro(ex is RhApiException ? ex.Message : "Não foi possível salvar o funcionário.");
            }
        }

        private void MostrarErro(string mensagem)
        {
            litErro.Text = $"<div class='mensagem-erro'>{System.Web.HttpUtility.HtmlEncode(mensagem)}</div>";
            litErro.Visible = true;
        }
    }
}
