<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Ferias.aspx.cs" Inherits="RhFrontendWebForms.Ferias" Async="true" %>
<asp:Content ID="ContentTitle" ContentPlaceHolderID="TitleContent" runat="server">Férias</asp:Content>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">
    <div class="header-row">
        <h1>Férias</h1>
        <a class="btn" href="FeriasForm.aspx">+ Cadastrar férias</a>
    </div>

    <asp:Literal ID="litErro" runat="server" Visible="false" />
    <asp:Literal ID="litMensagem" runat="server" Visible="false" />

    <asp:Literal ID="litVazio" runat="server" Visible="false" Text="<p class='vazio'>Nenhum registro de férias cadastrado.</p>" />

    <asp:GridView ID="gridFerias" runat="server" AutoGenerateColumns="false" CssClass="grid" GridLines="None"
        OnRowCommand="gridFerias_RowCommand">
        <Columns>
            <asp:TemplateField HeaderText="Funcionário">
                <ItemTemplate><%# ObterNomeFuncionario((long)Eval("IdFuncionario")) %></ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="DataInicio" HeaderText="Início" DataFormatString="{0:dd/MM/yyyy}" />
            <asp:BoundField DataField="DataFim" HeaderText="Fim" DataFormatString="{0:dd/MM/yyyy}" />
            <asp:BoundField DataField="Status" HeaderText="Status" />
            <asp:TemplateField>
                <ItemTemplate>
                    <a href='<%# "FeriasForm.aspx?id=" + Eval("Id") %>'>Editar</a>
                    &nbsp;|&nbsp;
                    <asp:LinkButton runat="server" CommandName="Excluir" CommandArgument='<%# Eval("Id") %>' OnClientClick="return confirm('Excluir este registro de férias?');">Excluir</asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
