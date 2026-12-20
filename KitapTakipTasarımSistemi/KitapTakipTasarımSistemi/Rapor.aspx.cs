using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Reporting.WebForms;

namespace KitapTakipTasarımSistemi
{
	public partial class Rapor : System.Web.UI.Page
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
				RaporuYukle();
			}
		}

		private void RaporuYukle()
		{
			int kullaniciID = Convert.ToInt32(Session["KullaniciID"]);

			using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
			{
				conn.Open();

				// 1. Kitapları ve OkumaYuzdesi sütununu çek
				string kitapSorgu = @"
					SELECT 
						KitapID, 
						KitapAdi, 
						Yazar, 
						ToplamSayfa, 
						OkunanSayfa, 
						CASE WHEN OkunanSayfa >= ToplamSayfa THEN N'Tamamlandı' ELSE N'Okunuyor' END AS Durum,
						CAST(ROUND((CAST(OkunanSayfa AS FLOAT) / NULLIF(ToplamSayfa, 0)) * 100, 0) AS INT) AS OkumaYuzdesi
					FROM Kitaplar 
					WHERE KullaniciID = @KullaniciID 
					ORDER BY KitapID DESC";

				SqlCommand cmd = new SqlCommand(kitapSorgu, conn);
				cmd.Parameters.AddWithValue("@KullaniciID", kullaniciID);

				SqlDataAdapter da = new SqlDataAdapter(cmd);
				DataTable dt = new DataTable();
				da.Fill(dt);

				// 2. Kullanıcının yıllık hedefini çek
				int yillikHedef = 0;
				SqlCommand cmdHedef = new SqlCommand("SELECT ISNULL(YillikHedef, 0) FROM Kullanicilar WHERE KullaniciID = @KullaniciID", conn);
				cmdHedef.Parameters.AddWithValue("@KullaniciID", kullaniciID);
				object hedefObj = cmdHedef.ExecuteScalar();
				if (hedefObj != null)
					yillikHedef = Convert.ToInt32(hedefObj);

				// 3. İstatistikleri hesapla
				int toplamKitap = dt.Rows.Count;
				int tamamlanan = 0;
				int devamEden = 0;
				int toplamSayfa = 0;
				int okunanSayfa = 0;

				foreach (DataRow row in dt.Rows)
				{
					int tSayfa = Convert.ToInt32(row["ToplamSayfa"]);
					int oSayfa = Convert.ToInt32(row["OkunanSayfa"]);
					toplamSayfa += tSayfa;
					okunanSayfa += oSayfa;

					if (oSayfa >= tSayfa && tSayfa > 0)
						tamamlanan++;
					else
						devamEden++;
				}

				double sayfaYuzde = (toplamSayfa > 0) ? ((double)okunanSayfa / toplamSayfa) * 100.0 : 0;
				double hedefYuzde = (yillikHedef > 0) ? ((double)tamamlanan / yillikHedef) * 100.0 : 0;

				string sayfaOzeti = $"Toplam Sayfa: {toplamSayfa} | Okunan Sayfa: {okunanSayfa} (%{sayfaYuzde:F1})";
				string hedefOzeti = $"Yıllık Hedef: {yillikHedef} | Hedef Gerçekleşme: %{hedefYuzde:F1}";

				// 4. ReportViewer ayarları, DataSource ve 5 Parametre
				ReportViewer1.ProcessingMode = ProcessingMode.Local;
				ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/KitapRapor.rdlc");
				ReportViewer1.LocalReport.DataSources.Clear();
				ReportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSetKitaplar", dt));

				ReportParameter[] parametreler = new ReportParameter[]
				{
					new ReportParameter("pToplamKitap", toplamKitap.ToString()),
					new ReportParameter("pTamamlanan", tamamlanan.ToString()),
					new ReportParameter("pDevamEden", devamEden.ToString()),
					new ReportParameter("pSayfaOzeti", sayfaOzeti),
					new ReportParameter("pHedefOzeti", hedefOzeti)
				};

				ReportViewer1.LocalReport.SetParameters(parametreler);
				ReportViewer1.LocalReport.Refresh();
			}
		}

		protected void lnkCikis_Click(object sender, EventArgs e)
		{
			Session.Clear();
			Session.Abandon();
			Response.Redirect("Giris.aspx");
		}
	}
}