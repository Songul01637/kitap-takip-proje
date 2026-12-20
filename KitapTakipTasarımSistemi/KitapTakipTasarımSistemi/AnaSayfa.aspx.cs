using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace KitapTakipTasarımSistemi
{
	public partial class AnaSayfa : System.Web.UI.Page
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
				if (Session["YillikHedef"] != null)
				{
					txtYillikHedef.Text = Session["YillikHedef"].ToString();
				}
				VerileriYukle();
			}
		}

		private void VerileriYukle()
		{
			int kullaniciID = Convert.ToInt32(Session["KullaniciID"]);

			using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
			{
				conn.Open();

				// 1. Kullanıcının kitaplarını çek ve GridView'e bağla
				SqlCommand cmd = new SqlCommand("SELECT KitapID, KitapAdi, Yazar, ToplamSayfa, OkunanSayfa, CASE WHEN OkunanSayfa >= ToplamSayfa THEN N'Tamamlandı' ELSE N'Okunuyor' END AS Durum, CAST(ROUND((CAST(OkunanSayfa AS FLOAT) / NULLIF(ToplamSayfa, 0)) * 100, 0) AS INT) AS OkumaYuzdesi FROM Kitaplar WHERE KullaniciID = @KullaniciID ORDER BY KitapID DESC", conn);
				cmd.Parameters.AddWithValue("@KullaniciID", kullaniciID);

				SqlDataAdapter da = new SqlDataAdapter(cmd);
				DataTable dt = new DataTable();
				da.Fill(dt);

				gvKitaplar.DataSource = dt;
				gvKitaplar.DataBind();

				// 2. Tamamlanan kitap sayısını ve Yıllık Hedefi hesapla
				int tamamlanan = 0;
				foreach (DataRow row in dt.Rows)
				{
					if (row["Durum"].ToString() == "Tamamlandı")
					{
						tamamlanan++;
					}
				}

				SqlCommand cmdHedef = new SqlCommand("SELECT YillikHedef FROM Kullanicilar WHERE KullaniciID = @KullaniciID", conn);
				cmdHedef.Parameters.AddWithValue("@KullaniciID", kullaniciID);
				object hedefObj = cmdHedef.ExecuteScalar();
				int hedef = hedefObj != null && hedefObj != DBNull.Value ? Convert.ToInt32(hedefObj) : 12;

				Session["YillikHedef"] = hedef;
				lblOzet.Text = $"Yıllık Hedef: {hedef} Kitap | Tamamlanan: {tamamlanan} Kitap";
			}
		}

		protected void btnKaydet_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtKitapAdi.Text) || string.IsNullOrWhiteSpace(txtYazar.Text) ||
				string.IsNullOrWhiteSpace(txtToplamSayfa.Text) || string.IsNullOrWhiteSpace(txtOkunanSayfa.Text))
			{
				lblMesaj.Text = "Lütfen tüm kitap bilgilerini eksiksiz doldurun.";
				lblMesaj.ForeColor = System.Drawing.Color.Red;
				return;
			}

			int kullaniciID = Convert.ToInt32(Session["KullaniciID"]);
			int toplamSayfa = Convert.ToInt32(txtToplamSayfa.Text);
			int okunanSayfa = Convert.ToInt32(txtOkunanSayfa.Text);

			if (toplamSayfa <= 0 || okunanSayfa < 0 || okunanSayfa > toplamSayfa)
			{
				lblMesaj.Text = "Okunan sayfa 0'dan küçük ve toplam sayfadan büyük olamaz.";
				lblMesaj.ForeColor = System.Drawing.Color.Red;
				return;
			}

			using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
			{
				conn.Open();

				// Eğer Yıllık Kitap Hedefi kutusuna yeni değer girildiyse onu da güncelle
				if (!string.IsNullOrWhiteSpace(txtYillikHedef.Text))
				{
					int yeniHedef = Convert.ToInt32(txtYillikHedef.Text);
					if (yeniHedef > 0)
					{
						SqlCommand cmdHedef = new SqlCommand("UPDATE Kullanicilar SET YillikHedef = @Hedef WHERE KullaniciID = @KullaniciID", conn);
						cmdHedef.Parameters.AddWithValue("@Hedef", yeniHedef);
						cmdHedef.Parameters.AddWithValue("@KullaniciID", kullaniciID);
						cmdHedef.ExecuteNonQuery();
						Session["YillikHedef"] = yeniHedef;
					}
				}

				string durum = (okunanSayfa >= toplamSayfa) ? "Tamamlandı" : "Okunuyor";

				SqlCommand cmd = new SqlCommand("sp_KitapEkle", conn);
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.AddWithValue("@KullaniciID", kullaniciID);
				cmd.Parameters.AddWithValue("@KitapAdi", txtKitapAdi.Text.Trim());
				cmd.Parameters.AddWithValue("@Yazar", txtYazar.Text.Trim());
				cmd.Parameters.AddWithValue("@ToplamSayfa", toplamSayfa);
				cmd.Parameters.AddWithValue("@OkunanSayfa", okunanSayfa);
				cmd.Parameters.AddWithValue("@Durum", durum);
				cmd.ExecuteNonQuery();
			}

			txtKitapAdi.Text = "";
			txtYazar.Text = "";
			txtToplamSayfa.Text = "";
			txtOkunanSayfa.Text = "";

			lblMesaj.Text = "Kitap başarıyla kaydedildi!";
			lblMesaj.ForeColor = System.Drawing.Color.Green;

			VerileriYukle();
		}

		protected void gvKitaplar_RowEditing(object sender, GridViewEditEventArgs e)
		{
			gvKitaplar.EditIndex = e.NewEditIndex;
			VerileriYukle();
		}

		protected void gvKitaplar_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
		{
			gvKitaplar.EditIndex = -1;
			VerileriYukle();
		}

		protected void GvKitaplar_RowUpdating(object sender, GridViewUpdateEventArgs e)
		{

		}


			protected void gvKitaplar_RowUpdating(object sender, GridViewUpdateEventArgs e)
		{
			int kitapID = Convert.ToInt32(gvKitaplar.DataKeys[e.RowIndex].Value);
			GridViewRow row = gvKitaplar.Rows[e.RowIndex];

			string kitapAdi = ((TextBox)row.Cells[0].Controls[0]).Text.Trim();
			string yazar = ((TextBox)row.Cells[1].Controls[0]).Text.Trim();
			int toplamSayfa = Convert.ToInt32(((TextBox)row.Cells[2].Controls[0]).Text);
			int okunanSayfa = Convert.ToInt32(((TextBox)row.Cells[3].Controls[0]).Text);

			if (toplamSayfa <= 0 || okunanSayfa < 0 || okunanSayfa > toplamSayfa)
			{
				lblMesaj.Text = "Okunan sayfa 0'dan küçük ve toplam sayfadan büyük olamaz.";
				lblMesaj.ForeColor = System.Drawing.Color.Red;
				return;
			}

			string durum = (okunanSayfa >= toplamSayfa) ? "Tamamlandı" : "Okunuyor";

			using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
			{
				string sorgu = "UPDATE Kitaplar SET KitapAdi = @KitapAdi, Yazar = @Yazar, ToplamSayfa = @ToplamSayfa, OkunanSayfa = @OkunanSayfa, Durum = @Durum WHERE KitapID = @KitapID";
				SqlCommand cmd = new SqlCommand(sorgu, conn);
				cmd.Parameters.AddWithValue("@KitapID", kitapID);
				cmd.Parameters.AddWithValue("@KitapAdi", kitapAdi);
				cmd.Parameters.AddWithValue("@Yazar", yazar);
				cmd.Parameters.AddWithValue("@ToplamSayfa", toplamSayfa);
				cmd.Parameters.AddWithValue("@OkunanSayfa", okunanSayfa);
				cmd.Parameters.AddWithValue("@Durum", durum);

				conn.Open();
				cmd.ExecuteNonQuery();
			}

			gvKitaplar.EditIndex = -1;
			lblMesaj.Text = "Kitap güncellendi!";
			lblMesaj.ForeColor = System.Drawing.Color.Green;
			VerileriYukle();
		
		}

		protected void gvKitaplar_RowDeleting(object sender, GridViewDeleteEventArgs e)
		{
			int kitapID = Convert.ToInt32(gvKitaplar.DataKeys[e.RowIndex].Value);

			using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
			{
				SqlCommand cmd = new SqlCommand("sp_KitapSil", conn);
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.AddWithValue("@KitapID", kitapID);

				conn.Open();
				cmd.ExecuteNonQuery();
			}

			lblMesaj.Text = "Kitap silindi!";
			lblMesaj.ForeColor = System.Drawing.Color.Green;
			VerileriYukle();
		}

		protected void lnkCikis_Click(object sender, EventArgs e)
		{
			Session.Clear();
			Session.Abandon();
			Response.Redirect("Giris.aspx");
		}
	}
}