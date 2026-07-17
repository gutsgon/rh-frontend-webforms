<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FuncionarioForm.aspx.cs" Inherits="RhFrontendWebForms.FuncionarioForm" Async="true" %>
<asp:Content ID="ContentTitle" ContentPlaceHolderID="TitleContent" runat="server">Funcionário</asp:Content>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">
    <div class="header-row">
        <h1><asp:Literal ID="litTitulo" runat="server" Text="Novo funcionário" /></h1>
    </div>

    <asp:Literal ID="litErro" runat="server" Visible="false" />

    <asp:HiddenField ID="hidCargoOriginal" runat="server" />

    <div class="form-field">
        <label for="<%= txtNome.ClientID %>">Nome</label>
        <asp:TextBox ID="txtNome" runat="server" TextMode="SingleLine" MaxLength="150" />
        <asp:RequiredFieldValidator ID="valNome" runat="server" ControlToValidate="txtNome" ErrorMessage="Nome é obrigatório." Display="Dynamic" CssClass="mensagem-erro" />
    </div>

    <div class="form-field">
        <label for="<%= txtDataAdmissao.ClientID %>">Data de Admissão</label>
        <asp:TextBox ID="txtDataAdmissao" runat="server" TextMode="Date" />
        <asp:RequiredFieldValidator ID="valData" runat="server" ControlToValidate="txtDataAdmissao" ErrorMessage="Data de admissão é obrigatória." Display="Dynamic" CssClass="mensagem-erro" />
    </div>

    <div class="form-field">
        <label for="<%= txtSalario.ClientID %>">Salário</label>
        <asp:TextBox ID="txtSalario" runat="server" TextMode="Number" step="0.01" />
        <asp:RequiredFieldValidator ID="valSalario" runat="server" ControlToValidate="txtSalario" ErrorMessage="Salário é obrigatório." Display="Dynamic" CssClass="mensagem-erro" />
        <asp:CompareValidator ID="cmpSalario" runat="server" ControlToValidate="txtSalario" Operator="GreaterThanEqual" ValueToCompare="0" Type="Currency" ErrorMessage="Salário não pode ser negativo." Display="Dynamic" CssClass="mensagem-erro" />
    </div>

    <div class="form-field">
        <label for="<%= ddlCargo.ClientID %>">Cargo</label>
        <asp:DropDownList ID="ddlCargo" runat="server" />
        <asp:RequiredFieldValidator ID="valCargo" runat="server" ControlToValidate="ddlCargo" InitialValue="" ErrorMessage="Selecione um cargo." Display="Dynamic" CssClass="mensagem-erro" />
    </div>

    <div class="form-field">
        <label for="<%= txtNovoCargo.ClientID %>">Ou cadastre um novo cargo</label>
        <asp:TextBox ID="txtNovoCargo" runat="server" MaxLength="50" />
        <asp:Button ID="btnNovoCargo" runat="server" Text="Adicionar cargo" CssClass="btn btn-secondary" OnClick="btnNovoCargo_Click" CausesValidation="false" />
    </div>

    <div class="form-field">
        <label>
            <asp:CheckBox ID="chkStatus" runat="server" Checked="true" /> Funcionário ativo
        </label>
    </div>

    <div class="form-actions">
        <a class="btn btn-secondary" href="Funcionarios.aspx">Cancelar</a>
        <asp:Button ID="btnSalvar" runat="server" Text="Salvar" CssClass="btn" OnClick="btnSalvar_Click" />
    </div>
</asp:Content>
