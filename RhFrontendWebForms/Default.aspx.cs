using System;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;
using RhFrontendWebForms.Services;

namespace RhFrontendWebForms
{
    public partial class Default : Page
    {
        protected GridView gridFuncionarios;
        protected Literal litSalarioMedio;
        protected Literal litVazio;
        protected Literal litErro;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                RegisterAsyncTask(new PageAsyncTask(CarregarDadosAsync));
            }
        }

        private async Task CarregarDadosAsync()
        {
            try
            {
                var funcionarios = await RhApiClient.ListarFuncionariosAsync();
                gridFuncionarios.DataSource = funcionarios;
                gridFuncionarios.DataBind();
                litVazio.Visible = funcionarios.Count == 0;
                gridFuncionarios.Visible = funcionarios.Count > 0;
            }
            catch (Exception ex)
            {
                MostrarErro(ex is RhApiException
                    ? ex.Message
                    : "Não foi possível carregar os funcionários. Verifique se a API está no ar.");
                gridFuncionarios.Visible = false;
            }

            try
            {
                var media = await RhApiClient.CalcularMediaSalarioAsync();
                litSalarioMedio.Text = media.SalarioMedio.ToString("N2");
            }
            catch
            {
                litSalarioMedio.Text = "—";
            }
        }

        private void MostrarErro(string mensagem)
        {
            litErro.Text = $"<div class='mensagem-erro'>{System.Web.HttpUtility.HtmlEncode(mensagem)}</div>";
            litErro.Visible = true;
        }
    }
}
