<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AnaSayfa.aspx.cs" Inherits="KitapTakipTasarımSistemi.AnaSayfa" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
	<style type="text/css">
		.auto-style1 {
			width: 100%;
		}
		.auto-style2 {
			width: 308px;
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
		<asp:Panel ID="Panel2" runat="server" BackColor="White" BorderColor="#DDDDDD" BorderStyle="Solid" BorderWidth="1px" Font-Bold="False" Font-Names="Arial" Width="100%">
			<asp:Label ID="Label1" runat="server" Text="Okuma Hedefi ve Kitap Takip Sistemi" Font-Bold="True" Font-Size="X-Large"></asp:Label>
			<br />
			<br />
			<asp:Label ID="Label2" runat="server" Font-Bold="True" Font-Size="Large" Text="Kitap Ekle"></asp:Label>
			<br />
			<br />
			<table class="auto-style1">
				<tr>
					<td class="auto-style2">
						<asp:Label ID="Label3" runat="server" Font-Bold="True" Text="Kitap Adı:"></asp:Label>
					</td>
					<td>
						<asp:TextBox ID="txtKitapAdi" runat="server" Height="24px" Width="240px"></asp:TextBox>
					</td>
				</tr>
				<tr>
					<td class="auto-style2">
						<asp:Label ID="Label4" runat="server" Font-Bold="True" Text="Yazar:"></asp:Label>
					</td>
					<td>
						<asp:TextBox ID="txtYazar" runat="server" Height="24px" Width="240px"></asp:TextBox>
					</td>
				</tr>
				<tr>
					<td class="auto-style2">
						<asp:Label ID="Label5" runat="server" Font-Bold="True" Text="Toplam Sayfa:"></asp:Label>
					</td>
					<td>
						<asp:TextBox ID="txtToplamSayfa" runat="server" Height="24px" TextMode="Number" Width="240px"></asp:TextBox>
					</td>
				</tr>
				<tr>
					<td class="auto-style2">
						<asp:Label ID="Label6" runat="server" Font-Bold="True" Text="Okunan Sayfa:"></asp:Label>
					</td>
					<td>
						<asp:TextBox ID="txtOkunanSayfa" runat="server" Height="24px" TextMode="Number" Width="240px"></asp:TextBox>
					</td>
				</tr>
				<tr>
					<td class="auto-style2">
						<asp:Label ID="Label7" runat="server" Font-Bold="True" Text="Yıllık Kitap Hedefi:"></asp:Label>
					</td>
					<td>
						<asp:TextBox ID="txtYillikHedef" runat="server" Height="24px" TextMode="Number" Width="240px"></asp:TextBox>
					</td>
				</tr>
			</table>
			<br />
			<asp:Button ID="btnKaydet" runat="server" BackColor="#2B579A" ForeColor="White" Height="32px" OnClick="btnKaydet_Click" Text="Kitabı Kaydet" />
			&nbsp;&nbsp;
			<br />
			&nbsp;&nbsp;&nbsp;
			<br />
			<asp:Label ID="lblMesaj" runat="server" Font-Bold="True"></asp:Label>
			<br />
			<br />
			<asp:Panel ID="Panel3" runat="server" BackColor="#EEF3FA" Height="34px" Width="100%">
				<asp:Label ID="lblOzet" runat="server" ForeColor="#2B579A" Text="Yıllık Hedef:1 Kitap | Tamamlanan: 0 Kitap"></asp:Label>
			</asp:Panel>
			<br />
			<asp:Label ID="Label8" runat="server" Font-Bold="True" Font-Size="Large" Text="Kitaplarım"></asp:Label>
			<br />
			<br />
			<asp:GridView ID="gvKitaplar" runat="server" AutoGenerateColumns="False" DataKeyNames="KitapID" OnRowCancelingEdit="gvKitaplar_RowCancelingEdit" OnRowDeleting="gvKitaplar_RowDeleting" OnRowEditing="gvKitaplar_RowEditing" OnRowUpdating="gvKitaplar_RowUpdating" Width="100%">
				<Columns>
					<asp:BoundField DataField="KitapAdi" HeaderText="Kitap Adı" />
					<asp:BoundField DataField="Yazar" HeaderText="Yazar" />
					<asp:BoundField DataField="ToplamSayfa" HeaderText="Toplam Sayfa" />
					<asp:BoundField DataField="OkunanSayfa" HeaderText="Okunan Sayfa" />
					<asp:BoundField DataField="Durum" HeaderText="Durum" ReadOnly="True" />
					<asp:BoundField DataField="OkumaYuzdesi" HeaderText="Okuma (%)" ReadOnly="True" />
					<asp:CommandField ShowEditButton="True" CancelText="iptal " EditText="Düzenle " UpdateText="Güncelle" />
					<asp:CommandField DeleteText="Sil " ShowDeleteButton="True" />
				</Columns>
			</asp:GridView>
		</asp:Panel>
    </form>
</body>
</html>
