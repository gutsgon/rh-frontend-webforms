<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Funcionarios.aspx.cs" Inherits="RhFrontendWebForms.Funcionarios" Async="true" %>
<asp:Content ID="ContentTitle" ContentPlaceHolderID="TitleContent" runat="server">Funcionários</asp:Content>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">
    <div class="header-row">
        <h1>Funcionários</h1>
        <a class="btn" href="FuncionarioForm.aspx">+ Novo funcionário</a>
    </div>

    <asp:Literal ID="litErro" runat="server" Visible="false" />
    <asp:Literal ID="litMensagem" runat="server" Visible="false" />

    <div class="form-field">
        <label for="<%= ddlCargo.ClientID %>">Filtrar por cargo</label>
        <asp:DropDownList ID="ddlCargo" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlCargo_SelectedIndexChanged">
            <asp:ListItem Text="Todos os cargos" Value="" />
        </asp:DropDownList>
    </div>

    <asp:Literal ID="litVazio" runat="server" Visible="false" Text="<p class='vazio'>Nenhum funcionário encontrado.</p>" />

    <asp:GridView ID="gridFuncionarios" runat="server" AutoGenerateColumns="false" CssClass="grid" GridLines="None"
        OnRowCommand="gridFuncionarios_RowCommand">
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
                    &nbsp;|&nbsp;
                    <a href='<%# "FuncionarioForm.aspx?id=" + Eval("Id") %>'>Editar</a>
                    <asp:PlaceHolder runat="server" Visible='<%# (bool)Eval("Status") %>'>
                        &nbsp;|&nbsp;
                        <asp:LinkButton runat="server" CommandName="Desligar" CommandArgument='<%# Eval("Id") %>'
                            OnClientClick='<%# ConfirmarDesligamento(Eval("Nome")) %>'>Desligar</asp:LinkButton>
                    </asp:PlaceHolder>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
