using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;
using RhFrontendWebForms.Models;
using RhFrontendWebForms.Services;

namespace RhFrontendWebForms
{
    public partial class FeriasForm : Page
    {
        protected Literal litTitulo;
        protected Literal litErro;
        protected HiddenField hidIdFuncionario;
        protected DropDownList ddlFuncionario;
        protected TextBox txtDataInicio;
        protected TextBox txtDataFim;

        private long? FeriasId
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
                litTitulo.Text = FeriasId.HasValue ? "Editar férias" : "Cadastrar férias";
                RegisterAsyncTask(new PageAsyncTask(CarregarDadosIniciaisAsync));
            }
        }

        private async Task CarregarDadosIniciaisAsync()
        {
            await CarregarFuncionariosAsync();

            if (!FeriasId.HasValue)
            {
                return;
            }

            try
            {
                // Não existe endpoint de "buscar férias por id" no front; localizamos o
                // registro na listagem geral (a API não expõe outra forma mais direta).
                var todasFerias = await RhApiClient.ListarFeriasAsync();
                var feriasAtual = todasFerias.Find(f => f.Id == FeriasId.Value);
                if (feriasAtual == null)
                {
                    MostrarErro("Registro de férias não encontrado.");
                    return;
                }

                hidIdFuncionario.Value = feriasAtual.IdFuncionario.ToString(CultureInfo.InvariantCulture);
                if (ddlFuncionario.Items.FindByValue(hidIdFuncionario.Value) != null)
                {
                    ddlFuncionario.SelectedValue = hidIdFuncionario.Value;
                }
                ddlFuncionario.Enabled = false;

                txtDataInicio.Text = feriasAtual.DataInicio.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                txtDataFim.Text = feriasAtual.DataFim.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                MostrarErro(ex is RhApiException ? ex.Message : "Não foi possível carregar os dados das férias.");
            }
        }

        private async Task CarregarFuncionariosAsync()
        {
            try
            {
                var funcionarios = await RhApiClient.ListarFuncionariosAsync();
                ddlFuncionario.Items.Clear();
                ddlFuncionario.Items.Add(new ListItem("Selecione...", ""));
                foreach (var funcionario in funcionarios)
                {
                    ddlFuncionario.Items.Add(new ListItem(funcionario.Nome, funcionario.Id.ToString(CultureInfo.InvariantCulture)));
                }
            }
            catch (Exception ex)
            {
                MostrarErro(ex is RhApiException ? ex.Message : "Não foi possível carregar a lista de funcionários.");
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
            DateTime dataInicio;
            DateTime dataFim;

            if (!DateTime.TryParseExact(txtDataInicio.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dataInicio) ||
                !DateTime.TryParseExact(txtDataFim.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dataFim))
            {
                MostrarErro("Datas inválidas.");
                return;
            }

            var idFuncionarioTexto = FeriasId.HasValue ? hidIdFuncionario.Value : ddlFuncionario.SelectedValue;
            if (!long.TryParse(idFuncionarioTexto, out var idFuncionario))
            {
                MostrarErro("Selecione um funcionário.");
                return;
            }

            try
            {
                if (FeriasId.HasValue)
                {
                    await RhApiClient.AtualizarFeriasAsync(new FeriasUpdate
                    {
                        Id = FeriasId.Value,
                        IdFuncionario = idFuncionario,
                        DataInicio = dataInicio,
                        DataFim = dataFim
                    });
                }
                else
                {
                    await RhApiClient.CriarFeriasAsync(new FeriasCreate
                    {
                        IdFuncionario = idFuncionario,
                        DataInicio = dataInicio,
                        DataFim = dataFim
                    });
                }

                Response.Redirect("Ferias.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                MostrarErro(ex is RhApiException ? ex.Message : "Não foi possível salvar as férias.");
            }
        }

        private void MostrarErro(string mensagem)
        {
            litErro.Text = $"<div class='mensagem-erro'>{System.Web.HttpUtility.HtmlEncode(mensagem)}</div>";
            litErro.Visible = true;
        }
    }
}
