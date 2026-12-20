<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Giris.aspx.cs" Inherits="KitapTakipTasarımSistemi.Giris" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
		<asp:Panel ID="tool" runat="server" BackColor="White" BorderColor="#DDDDDD" BorderStyle="Solid" BorderWidth="1px" Font-Names="Arial" Width="350px">
			<br />
			&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="Label5" runat="server" Font-Bold="True" Font-Size="X-Large" ForeColor="#2B579A" Text="Kullanıcı Girişi"></asp:Label>
			<br />
			<br />
			<asp:Label ID="Label2" runat="server" Font-Bold="True" Text="Kullanıcı Adı:"></asp:Label>
&nbsp;<br />
			<asp:TextBox ID="txtKullaniciAdi" runat="server" Height="36px" Width="280px"></asp:TextBox>
			&nbsp;<br />
			<br />
			<asp:Label ID="Label3" runat="server" Font-Bold="True" Text="Şifre:"></asp:Label>
			<br />
			<asp:TextBox ID="txtSifre" runat="server" Height="36px" OnTextChanged="TextSifre_TextChanged" TextMode="Password" Width="280px"></asp:TextBox>
			<br />
			<br />
			<asp:Button ID="btnGiris" runat="server" BackColor="#2B579A" ForeColor="White" Height="36px" Text="Giriş Yap" Width="288px" OnClick="btnGiris_Click1" />
			<br />
			<br />
			<asp:Label ID="lblHata" runat="server" ForeColor="Red"></asp:Label>
			&nbsp;<br /> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Hesabın yok mu?
			<asp:HyperLink ID="HyperLink1" runat="server" ForeColor="MidnightBlue" NavigateUrl="KayitOl.aspx">Kayıt Ol</asp:HyperLink>
		</asp:Panel>
	</form>
</body>
</html>
