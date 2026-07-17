using System.Threading.Tasks;
using System.Web;
using RhFrontendWebForms.Services;

namespace RhFrontendWebForms
{
    /// <summary>
    /// Serve o PDF do relatório de funcionários gerado pela API. É um handler dedicado
    /// (em vez de escrever bytes diretamente numa Page) para não interferir no ciclo de
    /// vida da página e permitir uso direto como src de &lt;iframe&gt;/&lt;a download&gt;.
    /// </summary>
    public class RelatorioHandler : HttpTaskAsyncHandler
    {
        public override async Task ProcessRequestAsync(HttpContext context)
        {
            try
            {
                var pdf = await RhApiClient.GerarRelatorioFuncionariosPdfAsync();
                context.Response.ContentType = "application/pdf";
                context.Response.AddHeader("Content-Disposition", "inline; filename=relatorio-funcionarios.pdf");
                context.Response.BinaryWrite(pdf);
            }
            catch (RhApiException ex)
            {
                context.Response.StatusCode = 400;
                context.Response.ContentType = "text/plain; charset=utf-8";
                context.Response.Write(ex.Message);
            }
            catch
            {
                context.Response.StatusCode = 500;
                context.Response.ContentType = "text/plain; charset=utf-8";
                context.Response.Write("Não foi possível gerar o relatório.");
            }
        }
    }
}
