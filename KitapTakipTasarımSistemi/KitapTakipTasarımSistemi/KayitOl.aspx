<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="KayitOl.aspx.cs" Inherits="KitapTakipTasarımSistemi.KayitOl" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
        	<asp:Panel ID="tool" runat="server" BackColor="White" BorderColor="#DDDDDD" BorderStyle="Solid" BorderWidth="1px" Font-Names="Arial" Width="350px">
				<br />
				&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="Label5" runat="server" Font-Bold="True" Font-Size="X-Large" ForeColor="#2B579A" Text="Yeni Hesap Oluştur"></asp:Label>
				<br />
				<br />
				<asp:Label ID="Label2" runat="server" Font-Bold="True" Text="Kullanıcı Adı:"></asp:Label>
&nbsp;<br />
				<asp:TextBox ID="txtKullaniciAdi" runat="server" Height="36px" Width="280px"></asp:TextBox>
				&nbsp;<br />
				<br />
				<asp:Label ID="Label3" runat="server" Font-Bold="True" Text="Şifre:"></asp:Label>
				<br />
				<asp:TextBox ID="txtSifre" runat="server" Height="36px" TextMode="Password" Width="280px"></asp:TextBox>
				<br />
				<br />
				<asp:Button ID="btnKayit" runat="server" BackColor="SeaGreen" ForeColor="White" Height="36px" OnClick="btnKayit_Click" Text="Kayıt Ol" Width="288px" />
				<br />
				<asp:Label ID="lblMesaj" runat="server" ForeColor="Red"></asp:Label>
				&nbsp;<br /> &nbsp;&nbsp;&nbsp;Zaten hesabın var mı?
				<asp:HyperLink ID="HyperLink1" runat="server" ForeColor="MidnightBlue" NavigateUrl="Giris.aspx">Giriş Yap</asp:HyperLink>
			</asp:Panel>
        </div>
    </form>
</body>
</html>
