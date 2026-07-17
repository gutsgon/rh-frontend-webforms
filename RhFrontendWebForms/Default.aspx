<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="RhFrontendWebForms.Default" Async="true" %>
<asp:Content ID="ContentTitle" ContentPlaceHolderID="TitleContent" runat="server">Principal</asp:Content>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">
    <div class="header-row">
        <h1>Funcionários cadastrados</h1>
        <a class="btn" href="FuncionarioForm.aspx">+ Novo funcionário</a>
    </div>

    <asp:Literal ID="litErro" runat="server" Visible="false" />

    <div class="stat-card">
        <span class="stat-label">Salário médio</span>
        <span class="stat-value"><asp:Literal ID="litSalarioMedio" runat="server" Text="—" /></span>
    </div>

    <asp:Literal ID="litVazio" runat="server" Visible="false" Text="<p class='vazio'>Nenhum funcionário cadastrado ainda.</p>" />

    <asp:GridView ID="gridFuncionarios" runat="server" AutoGenerateColumns="false" CssClass="grid" GridLines="None">
        <Columns>
            <asp:BoundField DataField="Nome" HeaderText="Nome" />
            <asp:BoundField DataField="DataAdmissao" HeaderText="Data de Admissão" DataFormatString="{0:dd/MM/yyyy}" />
            <asp:BoundField DataField="Salario" HeaderText="Salário" DataFormatString="{0:N2}" />
            <asp:TemplateField HeaderText="Status">
                <ItemTemplate>
                    <span class='<%# (bool)Eval("Status") ? "status-pill status-ativo" : "status-pill status-inativo" %>'><%# (bool)Eval("Status") ? "Ativo" : "Inativo" %></span>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
                <ItemTemplate>
                    <a href='<%# "FuncionarioDetalhes.aspx?id=" + Eval("Id") %>'>Ver detalhes</a>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
