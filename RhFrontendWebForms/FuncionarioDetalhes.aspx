<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FuncionarioDetalhes.aspx.cs" Inherits="RhFrontendWebForms.FuncionarioDetalhes" Async="true" %>
<asp:Content ID="ContentTitle" ContentPlaceHolderID="TitleContent" runat="server">Detalhes do funcionário</asp:Content>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">
    <div class="header-row">
        <h1>Detalhes do funcionário</h1>
        <a class="btn btn-secondary" href="Funcionarios.aspx">&larr; Voltar</a>
    </div>

    <asp:Literal ID="litErro" runat="server" Visible="false" />
    <asp:Literal ID="litMensagem" runat="server" Visible="false" />

    <asp:Panel ID="pnlConteudo" runat="server" Visible="false">
        <div class="info-card">
            <div class="linha">
                <span class="rotulo">Nome</span>
                <span class="valor"><asp:Literal ID="litNome" runat="server" /></span>
            </div>
            <div class="linha">
                <span class="rotulo">Cargo</span>
                <span class="valor"><asp:Literal ID="litCargo" runat="server" /></span>
            </div>
            <div class="linha">
                <span class="rotulo">Data de Admissão</span>
                <span class="valor"><asp:Literal ID="litDataAdmissao" runat="server" /></span>
            </div>
            <div class="linha">
                <span class="rotulo">Salário</span>
                <span class="valor"><asp:Literal ID="litSalario" runat="server" /></span>
            </div>
            <div class="linha">
                <span class="rotulo">Status</span>
                <span class="valor"><asp:Literal ID="litStatus" runat="server" /></span>
            </div>
        </div>

        <div class="form-actions">
            <asp:HyperLink ID="linkEditar" runat="server" CssClass="btn">Editar</asp:HyperLink>
            <asp:Button ID="btnDesligar" runat="server" Text="Desligar" CssClass="btn btn-danger" OnClick="btnDesligar_Click" OnClientClick="return confirm('Confirma o desligamento deste funcionário?');" />
        </div>

        <h2>Férias</h2>
        <asp:Literal ID="litFeriasVazio" runat="server" Visible="false" Text="<p class='vazio'>Nenhum registro de férias para este funcionário.</p>" />
        <asp:GridView ID="gridFerias" runat="server" AutoGenerateColumns="false" CssClass="grid" GridLines="None">
            <Columns>
                <asp:BoundField DataField="DataInicio" HeaderText="Início" DataFormatString="{0:dd/MM/yyyy}" />
                <asp:BoundField DataField="DataFim" HeaderText="Fim" DataFormatString="{0:dd/MM/yyyy}" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
            </Columns>
        </asp:GridView>

        <h2>Histórico de alterações</h2>
        <asp:Literal ID="litHistoricoVazio" runat="server" Visible="false" Text="<p class='vazio'>Nenhuma alteração registrada para este funcionário.</p>" />
        <asp:GridView ID="gridHistorico" runat="server" AutoGenerateColumns="false" CssClass="grid" GridLines="None">
            <Columns>
                <asp:BoundField DataField="DataAlteracao" HeaderText="Data/Hora" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                <asp:BoundField DataField="CampoAlterado" HeaderText="Campo" />
                <asp:BoundField DataField="ValorAntigo" HeaderText="Valor antigo" />
                <asp:BoundField DataField="ValorNovo" HeaderText="Valor novo" />
            </Columns>
        </asp:GridView>
    </asp:Panel>
</asp:Content>
