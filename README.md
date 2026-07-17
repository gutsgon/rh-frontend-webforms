# RH Frontend (WebForms)

Front-end em ASP.NET Web Forms para o sistema de gestão de pessoal do RH —
Prova Técnica Prática (Zdoc — Desenvolvedor Júnior). Consome a API
[`rh-backend`](https://github.com/gutsgon/rh-backend) (.NET 9) e cobre as
quatro telas exigidas pelo enunciado:

- **Principal** (`Default.aspx`) — listagem de todos os funcionários cadastrados e salário médio.
- **Funcionários** (`Funcionarios.aspx`, `FuncionarioForm.aspx`, `FuncionarioDetalhes.aspx`) —
  cadastro, edição, consulta detalhada (cargo, férias, histórico de alterações) e desligamento.
- **Férias** (`Ferias.aspx`, `FeriasForm.aspx`) — listagem de todas as férias, cadastro, edição e exclusão.
- **Relatório** (`Relatorio.aspx`) — geração e visualização do PDF de funcionários.

O enunciado também prevê um front-end em Angular 16+; ele vive no repositório
[`rh-frontend-angular`](https://github.com/gutsgon/rh-frontend-angular) e não
faz parte deste projeto.

---

## ⚠️ Aviso importante sobre como este projeto foi desenvolvido

Este código foi escrito num ambiente **Linux**, sem acesso a Windows/IIS. O
ASP.NET Web Forms depende de `System.Web`, que só existe no .NET Framework
completo (Windows) — **não roda, e não compila, fora do Windows** (isso foi
confirmado tentando compilar neste ambiente antes de começar; ao contrário do
`rh-backend` e do `rh-frontend-angular`, que rodaram e foram testados de
ponta a ponta nesta sessão, **este projeto não pôde ser compilado nem
executado durante o desenvolvimento**.

O que isso significa na prática:

- Os arquivos `.cs` que não dependem de `System.Web` (os DTOs em `Models/` e
  o cliente HTTP em `Services/RhApiClient.cs`) foram verificados compilando
  isoladamente contra os assemblies de referência do .NET Framework — essa
  parte tem uma verificação real.
- As páginas `.aspx`/`.aspx.cs` (que dependem de `System.Web.UI`) foram
  escritas com cuidado e revisadas manualmente (nomes de controles batendo
  entre marcação e code-behind, tipos corretos, etc.), mas **não foram
  compiladas nem abertas num navegador**. É esperado que funcionem, seguindo
  os padrões documentados do ASP.NET Web Forms, mas o primeiro teste real
  precisa ser feito em Windows.
- Ao abrir este projeto no Visual Studio, faça um build limpo e teste as
  telas antes de considerar qualquer coisa aqui como definitivamente pronta.

Se encontrar algum erro de compilação ou de execução, é esperado que seja
algo pequeno (um nome de controle, um using faltando) — o volume de código
é grande o suficiente para que algum detalhe possa ter escapado da revisão
manual.

---

## Pré-Requisitos

- Windows com **.NET Framework 4.8** (Developer Pack) instalado.
- **Visual Studio 2019 ou 2022** com a carga de trabalho "Desenvolvimento
  Web ASP.NET e web" (inclui IIS Express).
- A API [`rh-backend`](https://github.com/gutsgon/rh-backend) rodando e
  acessível — por padrão em `http://localhost:5234`.

---

## Instruções Para Rodar O Sistema Localmente

1. Suba a API primeiro (no repositório `rh-backend`):
   ```bash
   docker-compose up --build
   ```
   A API deve responder em `http://localhost:5234`.

2. Abra `RhFrontendWebForms.sln` no Visual Studio.

3. Confirme a URL da API em `RhFrontendWebForms/Web.config`
   (chave `ApiBaseUrl` em `<appSettings>`, já configurada para
   `http://localhost:5234`).

4. Restaure os pacotes NuGet (Visual Studio faz isso automaticamente ao
   abrir a solução; se precisar manualmente: botão direito na solução →
   "Restaurar Pacotes NuGet").

5. Pressione **F5** (ou Ctrl+F5) para rodar com IIS Express. A página
   inicial (`Default.aspx`) deve abrir no navegador padrão.

**Importante:** o banco de dados do `rh-backend` não vem com nenhum cargo
pré-cadastrado. Ao cadastrar o primeiro funcionário, use o campo
"Ou cadastre um novo cargo" para criar pelo menos um cargo antes de salvar.

---

## Considerações Sobre O Banco De Dados

Este projeto não acessa banco de dados diretamente — toda persistência
acontece através da API `rh-backend`, que é quem se conecta ao SQL Server.
Para rodar este front-end basta que a API esteja no ar; veja o README do
`rh-backend` para instruções de banco de dados.

---

## Tecnologias Utilizadas

- ASP.NET Web Forms (.NET Framework 4.8), Web Application Project.
- `HttpClient` (`System.Net.Http`) + Newtonsoft.Json para consumir a API.
- Páginas assíncronas (`Async="true"` + `RegisterAsyncTask`/`PageAsyncTask`),
  padrão recomendado desde o .NET 4.5 para não bloquear threads do pool de
  IIS em chamadas de I/O.
- Um `HttpTaskAsyncHandler` (`Relatorio.ashx`) dedicado para servir o PDF do
  relatório — evita conflitar com o ciclo de vida de uma `Page` normal ao
  escrever bytes binários na resposta.
- CSS próprio, sem dependência de CDN externo (nenhuma fonte/ícone de
  terceiros é carregada em runtime).

---

## Estrutura do Projeto

```
RhFrontendWebForms/
  Models/                     # DTOs espelhando os contratos JSON da API
  Services/
    RhApiClient.cs             # cliente HTTP central (todas as chamadas à API)
  Site.Master(.cs)             # layout compartilhado (topo com navegação)
  Default.aspx(.cs)             # Principal
  Funcionarios.aspx(.cs)         # listagem + filtro por cargo + desligamento
  FuncionarioForm.aspx(.cs)      # cadastro/edição (?id= para editar)
  FuncionarioDetalhes.aspx(.cs)  # consulta completa (?id=)
  Ferias.aspx(.cs)               # listagem de férias
  FeriasForm.aspx(.cs)            # cadastro/edição de férias (?id= para editar)
  Relatorio.aspx(.cs)             # tela do relatório
  Relatorio.ashx(.cs)             # handler que serve o PDF gerado pela API
  Content/site.css
  Web.config                     # ApiBaseUrl em <appSettings>
```

## Nota sobre as rotas da API

O `rh-backend` mistura rotas relativas (`api/funcionario`) com overrides
absolutos por action (`/funcionario/{id}`) — isso é assim no backend em si
(ver `CLAUDE.md` daquele repositório), não uma inconsistência introduzida
aqui. `RhApiClient` reflete essas duas formas exatamente como a API espera.

## Desligamento de funcionário

A API não expõe um endpoint dedicado de "desligamento" — o `DELETE` de
funcionário exige que não exista mais nenhum contrato associado, o que não é
o fluxo normal. Por isso, assim como no `rh-frontend-angular`, "Desligar"
aqui significa enviar um `PUT` de atualização com `status = false`, mantendo
os demais dados do funcionário inalterados.
