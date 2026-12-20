<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Rapor.aspx.cs" Inherits="KitapTakipTasarımSistemi.Rapor" %>

<%@ Register assembly="Microsoft.ReportViewer.WebForms" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
        	<asp:Panel ID="Panel1" runat="server" BackColor="#2B579A" Font-Names="Arial" ForeColor="White" Height="40px" Width="100%">
				<asp:HyperLink ID="HyperLink1" runat="server" Font-Bold="True" ForeColor="White" NavigateUrl="AnaSayfa.aspx">AnaSayfa</asp:HyperLink>
				&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
				<asp:HyperLink ID="HyperLink2" runat="server" Font-Bold="True" ForeColor="White" NavigateUrl="Kullanici.aspx">Kullanıcı</asp:HyperLink>
				&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
				<asp:HyperLink ID="HyperLink3" runat="server" Font-Bold="True" ForeColor="White" NavigateUrl="Rapor.aspx">Raporlar</asp:HyperLink>
				&nbsp;&nbsp;&nbsp;
				<asp:LinkButton ID="lnkCikis" runat="server" Font-Bold="True" ForeColor="White" OnClick="lnkCikis_Click">Çıkış Yap</asp:LinkButton>
			</asp:Panel>
        </div>
    	<br />
		<asp:ScriptManager ID="ScriptManager1" runat="server">
		</asp:ScriptManager>
		<br />
		<rsweb:ReportViewer ID="ReportViewer1" runat="server" BackColor="" ClientIDMode="AutoID" Height="650px" HighlightBackgroundColor="" InternalBorderColor="204, 204, 204" InternalBorderStyle="Solid" InternalBorderWidth="1px" LinkActiveColor="" LinkActiveHoverColor="" LinkDisabledColor="" PrimaryButtonBackgroundColor="" PrimaryButtonForegroundColor="" PrimaryButtonHoverBackgroundColor="" PrimaryButtonHoverForegroundColor="" SecondaryButtonBackgroundColor="" SecondaryButtonForegroundColor="" SecondaryButtonHoverBackgroundColor="" SecondaryButtonHoverForegroundColor="" SplitterBackColor="" ToolbarDividerColor="" ToolbarForegroundColor="" ToolbarForegroundDisabledColor="" ToolbarHoverBackgroundColor="" ToolbarHoverForegroundColor="" ToolBarItemBorderColor="" ToolBarItemBorderStyle="Solid" ToolBarItemBorderWidth="1px" ToolBarItemHoverBackColor="" ToolBarItemPressedBorderColor="51, 102, 153" ToolBarItemPressedBorderStyle="Solid" ToolBarItemPressedBorderWidth="1px" ToolBarItemPressedHoverBackColor="153, 187, 226" Width="100%">
			<LocalReport ReportPath="KitapRapor.rdlc">
			</LocalReport>
		</rsweb:ReportViewer>
    </form>
</body>
</html>
