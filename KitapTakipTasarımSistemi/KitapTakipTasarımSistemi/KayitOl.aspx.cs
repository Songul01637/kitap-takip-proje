using System;
using System.Data.SqlClient;

namespace KitapTakipTasarımSistemi
{
	public partial class KayitOl : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
		}

		protected void btnKayit_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
			{
				lblMesaj.ForeColor = System.Drawing.Color.Red;
				lblMesaj.Text = "Kullanıcı adı ve şifre zorunludur!";
				return;
			}

			using (SqlConnection baglanti = new SqlConnection(@"Data Source=localhost;Initial Catalog=KitapTakipTasarimDB;Integrated Security=True"))
			{
				baglanti.Open();

				SqlCommand kontrol = new SqlCommand("SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi=@kadi AND Sifre=@sifre", baglanti);
				kontrol.Parameters.AddWithValue("@kadi", txtKullaniciAdi.Text.Trim());
				kontrol.Parameters.AddWithValue("@sifre", txtSifre.Text.Trim());

				int ayniKayit = (int)kontrol.ExecuteScalar();
				if (ayniKayit > 0)
				{
					lblMesaj.ForeColor = System.Drawing.Color.Red;
					lblMesaj.Text = "Bu kullanıcı adı ve şifre kombinasyonu zaten kayıtlı!";
					return;
				}
				SqlCommand ekle = new SqlCommand("INSERT INTO Kullanicilar (AdSoyad, KullaniciAdi, Sifre, YillikHedef) VALUES (@adsoyad, @kadi, @sifre, 12)", baglanti);
				ekle.Parameters.AddWithValue("@adsoyad", txtKullaniciAdi.Text.Trim());
				ekle.Parameters.AddWithValue("@kadi", txtKullaniciAdi.Text.Trim());
				ekle.Parameters.AddWithValue("@sifre", txtSifre.Text.Trim());
				ekle.ExecuteNonQuery();

				Response.Redirect("Giris.aspx");
			}
		}
	}
}