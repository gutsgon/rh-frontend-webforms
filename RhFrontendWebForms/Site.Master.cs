using System;
using System.Web.UI.WebControls;

namespace RhFrontendWebForms
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        protected HyperLink linkPrincipal;
        protected HyperLink linkFuncionarios;
        protected HyperLink linkFerias;
        protected HyperLink linkRelatorio;

        protected void Page_Load(object sender, EventArgs e)
        {
            var pagina = System.IO.Path.GetFileName(Request.Path);

            linkPrincipal.CssClass = EhPaginaAtual(pagina, "Default.aspx") ? "active" : "";
            linkFuncionarios.CssClass = pagina.StartsWith("Funcionario", StringComparison.OrdinalIgnoreCase) ? "active" : "";
            linkFerias.CssClass = pagina.StartsWith("Ferias", StringComparison.OrdinalIgnoreCase) ? "active" : "";
            linkRelatorio.CssClass = EhPaginaAtual(pagina, "Relatorio.aspx") ? "active" : "";
        }

        private static bool EhPaginaAtual(string paginaAtual, string nomePagina)
        {
            return string.Equals(paginaAtual, nomePagina, StringComparison.OrdinalIgnoreCase);
        }
    }
}
