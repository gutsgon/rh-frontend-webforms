using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;
using RhFrontendWebForms.Services;

namespace RhFrontendWebForms
{
    public partial class Ferias : Page
    {
        protected Literal litErro;
        protected Literal litMensagem;
        protected Literal litVazio;
        protected GridView gridFerias;

        private Dictionary<long, string> _nomesPorFuncionario = new Dictionary<long, string>();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                RegisterAsyncTask(new PageAsyncTask(CarregarAsync));
            }
        }

        private async Task CarregarAsync()
        {
            try
            {
                var funcionarios = await RhApiClient.ListarFuncionariosAsync();
                _nomesPorFuncionario = funcionarios.ToDictionary(f => f.Id, f => f.Nome);
            }
            catch
            {
                _nomesPorFuncionario = new Dictionary<long, string>();
            }

            try
            {
                var ferias = await RhApiClient.ListarFeriasAsync();
                gridFerias.DataSource = ferias;
                gridFerias.DataBind();
                litVazio.Visible = ferias.Count == 0;
                gridFerias.Visible = ferias.Count > 0;
            }
            catch (Exception ex)
            {
                MostrarErro(ex is RhApiException ? ex.Message : "Não foi possível carregar as férias.");
            }
        }

        protected string ObterNomeFuncionario(long idFuncionario)
        {
            return _nomesPorFuncionario.TryGetValue(idFuncionario, out var nome)
                ? System.Web.HttpUtility.HtmlEncode(nome)
                : $"#{idFuncionario}";
        }

        protected void gridFerias_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Excluir")
            {
                var id = Convert.ToInt64(e.CommandArgument);
                RegisterAsyncTask(new PageAsyncTask(() => ExcluirAsync(id)));
            }
        }

        private async Task ExcluirAsync(long id)
        {
            try
            {
                await RhApiClient.ExcluirFeriasAsync(id);
                litMensagem.Text = "<div class='mensagem-sucesso'>Registro de férias excluído.</div>";
                litMensagem.Visible = true;
                await CarregarAsync();
            }
            catch (Exception ex)
            {
                MostrarErro(ex is RhApiException ? ex.Message : "Não foi possível excluir o registro de férias.");
            }
        }

        private void MostrarErro(string mensagem)
        {
            litErro.Text = $"<div class='mensagem-erro'>{System.Web.HttpUtility.HtmlEncode(mensagem)}</div>";
            litErro.Visible = true;
        }
    }
}
