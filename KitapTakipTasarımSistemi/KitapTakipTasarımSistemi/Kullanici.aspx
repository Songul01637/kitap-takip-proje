<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Kullanici.aspx.cs" Inherits="KitapTakipTasarımSistemi.Kullanici" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
	<style type="text/css">
		.auto-style1 {
			width: 100%;
			height: 148px;
		}
		.auto-style4 {
			width: 177px;
			height: 30px;
		}
		.auto-style5 {
			height: 30px;
		}
		.auto-style7 {
			width: 193px;
		}
		.auto-style8 {
			width: 177px;
		}
	</style>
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
    	<p>
			&nbsp;</p>
		<asp:Panel ID="Panel2" runat="server" BackColor="White" BorderColor="#DDDDDD" BorderStyle="Solid" BorderWidth="1px" Font-Names="Arial" Width="600px">
			<asp:Label ID="Label1" runat="server" Text="Kullanıcı Bilgileri ve Hedef Güncelleme" Font-Bold="True" Font-Size="Large" ForeColor="#2B579A"></asp:Label>
			<br />
			<br />
			<table class="auto-style1">
				<tr>
					<td class="auto-style4">
						<asp:Label ID="Label5" runat="server" Font-Bold="True" Text="Aktif Kullanıcı:"></asp:Label>
					</td>
					<td class="auto-style5">
						<asp:Label ID="lblAktifKullanici" runat="server" Font-Bold="True"></asp:Label>
					</td>
				</tr>
				<tr>
					<td class="auto-style8">
						<asp:Label ID="Label2" runat="server" Font-Bold="True" Text="Yeni Kullanıcı Adı:"></asp:Label>
					</td>
					<td>
						<asp:TextBox ID="txtKullaniciAdi" runat="server" Height="24px" Width="220px"></asp:TextBox>
					</td>
				</tr>
				<tr>
					<td class="auto-style8">
						<asp:Label ID="Label3" runat="server" Font-Bold="True" Text="Yeni Şifre:"></asp:Label>
					</td>
					<td>
						<asp:TextBox ID="txtSifre" runat="server" Height="24px" Width="220px" placeholder="Değişmeyecekse boş bırakın"></asp:TextBox>
					</td>
				</tr>
				<tr>
					<td class="auto-style8">
						<asp:Label ID="Label4" runat="server" Font-Bold="True" Text="Yıllık Kitap Hedefi:"></asp:Label>
					</td>
					<td>
						<asp:TextBox ID="txtHedef" runat="server" Height="24px" TextMode="Number" Width="220px"></asp:TextBox>
					</td>
				</tr>
			</table>
			<br />
			<asp:Button ID="btnGuncelle" runat="server" BackColor="#2B579A" ForeColor="White" Height="36px" Text="Bilgileri Güncelle" OnClick="btnGuncelle_Click" Width="200px" />
			&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;
			<asp:Button ID="btnHesapSil" runat="server" BackColor="#C0392B" ForeColor="White" Height="36px" OnClick="btnHesapSil_Click" Text="Hesabımı Sil" Width="200px" />
			<br />
			<br />
			<asp:Label ID="lblBilgi" runat="server" Font-Bold="True"></asp:Label>
			<br />
		</asp:Panel>
    </form>
</body>
</html>
