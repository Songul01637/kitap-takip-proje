using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace KitapTakipTasarımSistemi
{
	public partial class Kullanici : System.Web.UI.Page
	{
		string baglantiCumlesi = ConfigurationManager.ConnectionStrings["KitapTakipBaglanti"].ConnectionString;
		protected void Page_Load(object sender, EventArgs e)
		{
			if (Session["KullaniciID"] == null)
			{
				Response.Redirect("Giris.aspx");
				return;
			}

			if (!IsPostBack)
			{
				lblAktifKullanici.Text = Session["KullaniciAdi"].ToString();
				txtKullaniciAdi.Text = Session["KullaniciAdi"].ToString();
				txtHedef.Text = Session["YillikHedef"] != null ? Session["YillikHedef"].ToString() : "12";
			}

		}

        protected void btnGuncelle_Click(object sender, EventArgs e)
        {
			if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || string.IsNullOrWhiteSpace(txtHedef.Text))
			{
				lblBilgi.Text = "Kullanıcı adı ve yıllık hedef boş bırakılamaz.";
				lblBilgi.ForeColor = System.Drawing.Color.Red;
				return;
			}

			int kullaniciID = Convert.ToInt32(Session["KullaniciID"]);
			int yeniHedef = Convert.ToInt32(txtHedef.Text);

			if (yeniHedef <= 0)
			{
				lblBilgi.Text = "Yıllık hedef 0'dan büyük olmalıdır.";
				lblBilgi.ForeColor = System.Drawing.Color.Red;
				return;
			}

			try
			{
				using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
				{
					SqlCommand cmd = new SqlCommand("sp_KullaniciGuncelle", conn);
					cmd.CommandType = CommandType.StoredProcedure;

					cmd.Parameters.AddWithValue("@KullaniciID", kullaniciID);
					cmd.Parameters.AddWithValue("@KullaniciAdi", txtKullaniciAdi.Text.Trim());
					cmd.Parameters.AddWithValue("@YeniSifre", txtSifre.Text.Trim());
					cmd.Parameters.AddWithValue("@YillikHedef", yeniHedef);

					conn.Open();
					cmd.ExecuteNonQuery();
				}

				Session["KullaniciAdi"] = txtKullaniciAdi.Text.Trim();
				Session["YillikHedef"] = yeniHedef.ToString();
				lblAktifKullanici.Text = Session["KullaniciAdi"].ToString();
				txtSifre.Text = "";

				lblBilgi.Text = "Bilgileriniz başarıyla güncellendi!";
				lblBilgi.ForeColor = System.Drawing.Color.Green;
			}
			catch (SqlException ex)
			{
				if (ex.Number == 2627 || ex.Number == 2601)
					lblBilgi.Text = "Bu kullanıcı adı başka bir kullanıcı tarafından kullanılıyor.";
				else
					lblBilgi.Text = "Hata: " + ex.Message;

				lblBilgi.ForeColor = System.Drawing.Color.Red;
			}

		}

		protected void btnHesapSil_Click(object sender, EventArgs e)
		{
			int kullaniciID = Convert.ToInt32(Session["KullaniciID"]);

			using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
			{
				SqlCommand cmd = new SqlCommand("sp_KullaniciSil", conn);
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.AddWithValue("@KullaniciID", kullaniciID);

				conn.Open();
				cmd.ExecuteNonQuery();
			}

			Session.Clear();
			Session.Abandon();
			Response.Redirect("Giris.aspx");

		}

		protected void lnkCikis_Click(object sender, EventArgs e)
		{
			Session.Clear();
			Session.Abandon();
			Response.Redirect("Giris.aspx");

		}
	}
}