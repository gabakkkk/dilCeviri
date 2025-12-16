using System;
using System.Collections.Generic;
using System.Net; // Web istekleri için gerekli
using System.Text; // Encoding işlemleri için
using System.Windows.Forms;

namespace CeviriAsistanii
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Form Yüklendiğinde Dilleri Ekleyelim
        private void Form1_Load(object sender, EventArgs e)
        {
            // Diller ve Kodları (Google API kodları)
            Dictionary<string, string> diller = new Dictionary<string, string>();
            diller.Add("İngilizce", "en");
            diller.Add("Türkçe", "tr");
            diller.Add("Almanca", "de");
            diller.Add("Fransızca", "fr");
            diller.Add("İspanyolca", "es");
            diller.Add("Rusça", "ru");
            diller.Add("Japonca", "ja");

            // ComboBox'a Bağlama
            cmbDiller.DataSource = new BindingSource(diller, null);
            cmbDiller.DisplayMember = "Key";   // Görünen isim (Örn: İngilizce)
            cmbDiller.ValueMember = "Value";   // Arka plandaki kod (Örn: en)

            cmbDiller.SelectedIndex = 0; // İlk sıradakini seçili yap
        }

        // ÇEVİR Butonuna Tıklanınca
        private void btnCevir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKaynak.Text))
            {
                MessageBox.Show("Lütfen çevrilecek bir metin girin.");
                return;
            }

            try
            {
                string metin = txtKaynak.Text;
                string hedefDil = cmbDiller.SelectedValue.ToString();
                string kaynakDil = "auto"; // Otomatik algıla

                // Çeviri fonksiyonunu çağır
                string sonuc = CeviriYap(metin, kaynakDil, hedefDil);
                txtHedef.Text = sonuc;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }

        // Google Translate API Çağıran Fonksiyon
        // Google Translate API Çağıran Fonksiyon (DÜZELTİLMİŞ HALİ)
        public string CeviriYap(string text, string fromLang, string toLang)
        {
            string url = $"https://translate.googleapis.com/translate_a/single?client=gtx&sl={fromLang}&tl={toLang}&dt=t&q={Uri.EscapeDataString(text)}";

            using (WebClient webClient = new WebClient())
            {
                webClient.Encoding = Encoding.UTF8;

                try
                {
                    string result = webClient.DownloadString(url);

                    // 1. Tırnaklar arasını al
                    int pFrom = result.IndexOf("\"") + 1;
                    int pTo = result.IndexOf("\"", pFrom);
                    string cevrilen = result.Substring(pFrom, pTo - pFrom);

                    // --- YENİ EKLENEN KISIM: TEMİZLİK ---
                    // Gelen metindeki \n (yeni satır) kodlarını düzeltiyoruz
                    cevrilen = cevrilen.Replace("\\r\\n", "\r\n"); // Windows satır sonu
                    cevrilen = cevrilen.Replace("\\n", "\r\n");   // Normal satır sonu
                    cevrilen = cevrilen.Replace("\\r", "");       // Gereksiz kalanları sil
                                                                  // ------------------------------------

                    return cevrilen;
                }
                catch
                {
                    return "Çeviri alınamadı.";
                }
            }
        }

        private void lblHedef_Click(object sender, EventArgs e)
        {

        }
    }
    
}