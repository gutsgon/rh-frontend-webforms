using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using RhFrontendWebForms.Models;

namespace RhFrontendWebForms.Services
{
    /// <summary>Erro de negócio devolvido pela API (traduzido de {"error": "..."} pelo ExceptionMiddleware do rh-backend).</summary>
    public class RhApiException : Exception
    {
        public RhApiException(string message) : base(message) { }
    }

    /// <summary>
    /// Cliente HTTP para a API rh-backend. As rotas misturam "api/&lt;controller&gt;" com
    /// overrides absolutos por action (ex.: "/funcionario/{id}") — isso é assim no backend
    /// em si, não uma inconsistência introduzida aqui; ver CLAUDE.md do rh-backend.
    /// </summary>
    public static class RhApiClient
    {
        private static readonly HttpClient Http;
        private static readonly JsonSerializerSettings JsonSettings = new JsonSerializerSettings
        {
            ContractResolver = new CamelCasePropertyNamesContractResolver()
        };

        static RhApiClient()
        {
            var baseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"];
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                baseUrl = "http://localhost:5234";
            }

            Http = new HttpClient { BaseAddress = new Uri(baseUrl) };
        }

        // ----- Funcionário -----

        public static Task<List<FuncionarioRead>> ListarFuncionariosAsync() =>
            GetAsync<List<FuncionarioRead>>("/api/funcionario");

        public static Task<List<FuncionarioRead>> ListarFuncionariosPorCargoAsync(string cargo) =>
            GetAsync<List<FuncionarioRead>>($"/funcionario/cargo/{Uri.EscapeDataString(cargo)}");

        public static Task<FuncionarioDetalhes> ObterDetalhesFuncionarioAsync(long id) =>
            GetAsync<FuncionarioDetalhes>($"/funcionario/detalhes?id={id}");

        public static Task<FuncionarioMediaSalario> CalcularMediaSalarioAsync() =>
            GetAsync<FuncionarioMediaSalario>("/funcionario/salario");

        public static Task<FuncionarioComCargo> CriarFuncionarioAsync(FuncionarioComCargoCreate dto) =>
            PostAsync<FuncionarioComCargo>("/api/funcionario", dto);

        public static Task<FuncionarioComCargo> AtualizarFuncionarioAsync(FuncionarioComCargoUpdate dto) =>
            PutAsync<FuncionarioComCargo>("/api/funcionario", dto);

        // ----- Cargo -----

        public static Task<List<CargoRead>> ListarCargosAsync() =>
            GetAsync<List<CargoRead>>("/api/cargo");

        public static Task<CargoRead> CriarCargoAsync(string nome) =>
            PostAsync<CargoRead>("/api/cargo", new Cargo { Nome = nome });

        // ----- Férias -----

        public static Task<List<Ferias>> ListarFeriasAsync() =>
            GetAsync<List<Ferias>>("/api/ferias");

        public static Task<List<Ferias>> ListarFeriasPorFuncionarioAsync(long idFuncionario) =>
            GetAsync<List<Ferias>>($"/ferias/idFuncionario/{idFuncionario}");

        public static Task<Ferias> CriarFeriasAsync(FeriasCreate dto) =>
            PostAsync<Ferias>("/api/ferias", dto);

        public static Task<Ferias> AtualizarFeriasAsync(FeriasUpdate dto) =>
            PutAsync<Ferias>("/api/ferias", dto);

        public static Task ExcluirFeriasAsync(long id) =>
            DeleteAsync($"/ferias/{id}");

        // ----- Histórico -----

        public static Task<List<HistoricoAlteracao>> ListarHistoricoPorFuncionarioAsync(long idFuncionario) =>
            GetAsync<List<HistoricoAlteracao>>($"/historico/filtrar/{idFuncionario}");

        // ----- Relatório -----

        public static async Task<byte[]> GerarRelatorioFuncionariosPdfAsync()
        {
            using (var response = await Http.GetAsync("/api/relatorio/funcionarios/pdf"))
            {
                await EnsureSuccessAsync(response);
                return await response.Content.ReadAsByteArrayAsync();
            }
        }

        // ----- Infraestrutura -----

        private static async Task<T> GetAsync<T>(string url)
        {
            using (var response = await Http.GetAsync(url))
            {
                await EnsureSuccessAsync(response);
                return await ReadAsAsync<T>(response);
            }
        }

        private static async Task<T> PostAsync<T>(string url, object body)
        {
            using (var response = await Http.PostAsync(url, JsonContent(body)))
            {
                await EnsureSuccessAsync(response);
                return await ReadAsAsync<T>(response);
            }
        }

        private static async Task<T> PutAsync<T>(string url, object body)
        {
            using (var response = await Http.PutAsync(url, JsonContent(body)))
            {
                await EnsureSuccessAsync(response);
                return await ReadAsAsync<T>(response);
            }
        }

        private static async Task DeleteAsync(string url)
        {
            using (var response = await Http.DeleteAsync(url))
            {
                await EnsureSuccessAsync(response);
            }
        }

        private static StringContent JsonContent(object body)
        {
            var json = JsonConvert.SerializeObject(body, JsonSettings);
            return new StringContent(json, Encoding.UTF8, "application/json");
        }

        private static async Task<T> ReadAsAsync<T>(HttpResponseMessage response)
        {
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<T>(json, JsonSettings);
        }

        private static async Task EnsureSuccessAsync(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                return;
            }

            var mensagem = $"Erro ao comunicar com a API ({(int)response.StatusCode}).";
            try
            {
                var json = await response.Content.ReadAsStringAsync();
                var erro = JsonConvert.DeserializeObject<ErroApiDto>(json, JsonSettings);
                if (!string.IsNullOrWhiteSpace(erro?.Error))
                {
                    mensagem = erro.Error;
                }
            }
            catch
            {
                // Corpo da resposta não era o JSON de erro esperado; mantém a mensagem genérica.
            }

            throw new RhApiException(mensagem);
        }

        private class ErroApiDto
        {
            public string Error { get; set; }
        }
    }
}
