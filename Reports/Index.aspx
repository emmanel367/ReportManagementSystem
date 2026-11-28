<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="iSource_Editor.Report" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.4000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>            
            <CR:CrystalReportViewer ID="CrystalReportViewer_General" runat="server" AutoDataBind="true" HasCrystalLogo="False" ReuseParameterValuesOnRefresh="True" EnableDatabaseLogonPrompt="False" EnableParameterPrompt="False" />            
        </div>
    </form>
</body>
</html>
