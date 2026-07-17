<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Relatorio.aspx.cs" Inherits="RhFrontendWebForms.Relatorio" %>
<asp:Content ID="ContentTitle" ContentPlaceHolderID="TitleContent" runat="server">Relatório</asp:Content>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">
    <div class="header-row">
        <h1>Relatório de Funcionários</h1>
        <button type="button" class="btn" onclick="rhGerarRelatorio(); return false;">Gerar relatório</button>
    </div>

    <p>Gera um PDF com Nome, Cargo, Data de Admissão, Salário e Status de todos os funcionários cadastrados.</p>

    <div id="divRelatorio" style="display:none;">
        <p><a class="btn btn-secondary" href="Relatorio.ashx" download="relatorio-funcionarios.pdf">Baixar PDF</a></p>
        <iframe id="framePdf" title="Relatório de funcionários" style="width:100%;height:75vh;border:1px solid #e3e3e8;border-radius:4px;"></iframe>
    </div>

    <script type="text/javascript">
        function rhGerarRelatorio() {
            var frame = document.getElementById('framePdf');
            frame.src = 'Relatorio.ashx?_=' + new Date().getTime();
            document.getElementById('divRelatorio').style.display = 'block';
        }
    </script>
</asp:Content>
