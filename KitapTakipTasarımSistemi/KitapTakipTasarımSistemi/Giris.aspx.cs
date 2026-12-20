using System;
using System.Data.SqlClient;

namespace KitapTakipTasarımSistemi
{
	public partial class Giris : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
		}

		protected void btnGiris_Click1(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
			{
				lblHata.Text = "Kullanıcı adı ve şifre boş bırakılamaz!";
				return;
			}

			using (SqlConnection baglanti = new SqlConnection(@"Data Source=localhost;Initial Catalog=KitapTakipTasarimDB;Integrated Security=True"))
			{
				baglanti.Open();
				SqlCommand komut = new SqlCommand("SELECT KullaniciID, KullaniciAdi, YillikHedef FROM Kullanicilar WHERE KullaniciAdi=@kadi AND Sifre=@sifre", baglanti);
				komut.Parameters.AddWithValue("@kadi", txtKullaniciAdi.Text.Trim());
				komut.Parameters.AddWithValue("@sifre", txtSifre.Text.Trim());

				SqlDataReader dr = komut.ExecuteReader();
				if (dr.Read())
				{
					Session["KullaniciID"] = dr["KullaniciID"];
					Session["KullaniciAdi"] = dr["KullaniciAdi"];
					Session["YillikHedef"] = dr["YillikHedef"];
					Response.Redirect("AnaSayfa.aspx");
				}
				else
				{
					lblHata.Text = "Kullanıcı adı veya şifre hatalı!";
				}
			}
		}

		protected void TextSifre_TextChanged(object sender, EventArgs e)
		{

		}
	}
}