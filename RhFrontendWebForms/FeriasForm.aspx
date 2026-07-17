<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FeriasForm.aspx.cs" Inherits="RhFrontendWebForms.FeriasForm" Async="true" %>
<asp:Content ID="ContentTitle" ContentPlaceHolderID="TitleContent" runat="server">Férias</asp:Content>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">
    <div class="header-row">
        <h1><asp:Literal ID="litTitulo" runat="server" Text="Cadastrar férias" /></h1>
    </div>

    <asp:Literal ID="litErro" runat="server" Visible="false" />

    <asp:HiddenField ID="hidIdFuncionario" runat="server" />

    <div class="form-field">
        <label for="<%= ddlFuncionario.ClientID %>">Funcionário</label>
        <asp:DropDownList ID="ddlFuncionario" runat="server" />
        <asp:RequiredFieldValidator ID="valFuncionario" runat="server" ControlToValidate="ddlFuncionario" InitialValue="" ErrorMessage="Selecione um funcionário." Display="Dynamic" CssClass="mensagem-erro" />
    </div>

    <div class="form-field">
        <label for="<%= txtDataInicio.ClientID %>">Data de início</label>
        <asp:TextBox ID="txtDataInicio" runat="server" TextMode="Date" />
        <asp:RequiredFieldValidator ID="valDataInicio" runat="server" ControlToValidate="txtDataInicio" ErrorMessage="Data de início é obrigatória." Display="Dynamic" CssClass="mensagem-erro" />
    </div>

    <div class="form-field">
        <label for="<%= txtDataFim.ClientID %>">Data de término</label>
        <asp:TextBox ID="txtDataFim" runat="server" TextMode="Date" />
        <asp:RequiredFieldValidator ID="valDataFim" runat="server" ControlToValidate="txtDataFim" ErrorMessage="Data de término é obrigatória." Display="Dynamic" CssClass="mensagem-erro" />
    </div>

    <div class="form-actions">
        <a class="btn btn-secondary" href="Ferias.aspx">Cancelar</a>
        <asp:Button ID="btnSalvar" runat="server" Text="Salvar" CssClass="btn" OnClick="btnSalvar_Click" />
    </div>
</asp:Content>
