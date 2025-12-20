using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Resources;

namespace Akıllı_Araç_Kiralama_Rezervasyon_Sistemi
{
    public partial class Form1 : Form
    {
        bool girisBasarili = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void GuvenlikKoduOlustur()
        {
            Random rnd = new Random();
            int kod = rnd.Next(1000, 9999);
            güvenlikkodutxt.Text = kod.ToString();
        }

        private void AlanlariTemizle()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            richTextBox1.Clear();
            checkBox2.Checked = false;
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now;
        }

        private double RezervasyonUcretiHesapla(int gun, double gunlukFiyat, bool kaskoVar)
        {
            double toplam = gun * gunlukFiyat;
            if (kaskoVar)
            {
                toplam += (gun * 400);
            }
            return toplam;
        }

        private int GunSayisiHesapla(DateTime baslangic, DateTime bitis)
        {
            TimeSpan fark = bitis.Date - baslangic.Date;
            int gun = fark.Days;
            return (gun <= 0) ? 1 : gun;
        }

        private bool AracMusaitMi(string istenenModel, DateTime bas, DateTime bit)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[6].Value != null && row.Cells[6].Value.ToString() == istenenModel)
                {
                    if (row.Tag is Tuple<DateTime, DateTime> kayitliTarihler)
                    {
                        DateTime kayitliBas = kayitliTarihler.Item1.Date;
                        DateTime kayitliBit = kayitliTarihler.Item2.Date;

                        // Tarih Çakışma Mantığı Güncellemesi:
                        // Yeni tarihler, kayıtlı tarihlerin arasında veya tam üstündeyse (<= ve >= eklendi)
                        if (bas.Date <= kayitliBit && bit.Date >= kayitliBas)
                        {
                            return false; // Araç dolu, müsait değil
                        }
                    }
                }
            }
            return true; // Müsait
        }

        private double ToplamGelirGetir()
        {
            double toplam = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[8].Value != null)
                {
                    toplam += Convert.ToDouble(row.Cells[8].Value);
                }
            }
            return toplam;
        }

        private string EnCokKiralananAracGetir()
        {
            Dictionary<string, int> aracSayilari = new Dictionary<string, int>();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[6].Value != null)
                {
                    string model = row.Cells[6].Value.ToString();
                    if (aracSayilari.ContainsKey(model))
                        aracSayilari[model]++;
                    else
                        aracSayilari.Add(model, 1);
                }
            }

            if (aracSayilari.Count == 0) return "Henüz kiralama yapılmadı.";

            var enCok = aracSayilari.OrderByDescending(x => x.Value).First();
            return $"{enCok.Key} ({enCok.Value} kez)";
        }

        private void AracResminiGetir(string modelAdi)
        {
            try
            {
                pictureBox1.Image = null;
                object resimObj = Properties.Resources.ResourceManager.GetObject(modelAdi);

                if (resimObj != null)
                {
                    pictureBox1.Image = (Image)resimObj;
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
            catch (Exception)
            {
            }
        }

        private bool GirisBilgileriDogruMu(string kAdi, string sifre, string kod, string kodTekrar)
        {
            return (kAdi == "Admin" && sifre == "1234" && kod == kodTekrar);
        }

        private void EkraniBuyut()
        {
            this.Width = 1200;
            this.Height = 800;
            this.CenterToScreen();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            TabControl.SelectedIndex = 0;
            GuvenlikKoduOlustur();

            this.Width = 600;
            this.Height = 550;
            this.CenterToScreen();
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            if (GirisBilgileriDogruMu(txtKulanıcıAdı.Text, txtSifre.Text, güvenlikkodutxt.Text, güvenlikKoduDoğrulamaTXt.Text))
            {
                girisBasarili = true;
                MessageBox.Show("Giriş Başarılı", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                EkraniBuyut();
                TabControl.SelectedIndex = 1;
            }
            else
            {
                MessageBox.Show("Hatalı Kullanıcı Adı, Şifre veya Güvenlik Kodu!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                GuvenlikKoduOlustur();
                güvenlikKoduDoğrulamaTXt.Clear();
            }
        }

        private void TabControl_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (!girisBasarili && e.TabPageIndex != 0)
            {
                e.Cancel = true;
                MessageBox.Show("Lütfen önce giriş yapınız!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (e.TabPageIndex == 2)
            {
                string mesaj = $"--- FİRMA DURUM RAPORU ---\n\n" +
                               $"Toplam Ciro: {ToplamGelirGetir()} TL\n" +
                               $"En Popüler Araç: {EnCokKiralananAracGetir()}";

                MessageBox.Show(mesaj, "Rapor", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string marka = comboBox1.Text;
            comboBox2.Items.Clear();
            pictureBox1.Image = null;

            switch (marka)
            {
                case "BMW":
                    comboBox2.Items.AddRange(new string[] { "m5", "bmw-520", "f30", "e60" });
                    break;
                case "MERCEDES":
                    comboBox2.Items.AddRange(new string[] { "A200", "CLA 200", "E200", "S400" });
                    break;
                case "RENAULT":
                    comboBox2.Items.AddRange(new string[] { "CLIO", "TALISMAN", "MEGANE", "AUSTRAL" });
                    break;
                case "FIAT":
                    comboBox2.Items.AddRange(new string[] { "EGEA", "LINEA", "DOBLO", "FIORINO" });
                    break;
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            string model = comboBox2.Text;
            string resimAdi = model;

            if (model == "5.20") resimAdi = "bmw520";
            if (model == "CLA 200") resimAdi = "cla200";

            AracResminiGetir(resimAdi);
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            int gun = GunSayisiHesapla(dateTimePicker1.Value, dateTimePicker2.Value);

            if (double.TryParse(textBox5.Text, out double gunlukFiyat))
            {
                double toplamTutar = RezervasyonUcretiHesapla(gun, gunlukFiyat, checkBox2.Checked);

                MessageBox.Show($"Kiralama Süresi: {gun} Gün\n" +
                                $"Günlük Fiyat: {gunlukFiyat} TL\n" +
                                $"Kasko: {(checkBox2.Checked ? "Var" : "Yok")}\n" +
                                $"-----------------------\n" +
                                $"TOPLAM TUTAR: {toplamTutar} TL");
            }
            else
            {
                MessageBox.Show("Lütfen 'Günlük Ücret' alanına sayı giriniz.");
            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(comboBox2.Text))
            {
                MessageBox.Show("Lütfen müşteri bilgilerini ve araç seçimini eksiksiz yapın.");
                return;
            }

            if (!AracMusaitMi(comboBox2.Text, dateTimePicker1.Value, dateTimePicker2.Value))
            {
                MessageBox.Show($"DİKKAT: {comboBox2.Text} modeli seçilen tarih aralığında zaten kiralanmış!\nLütfen başka tarih veya araç seçin.", "Çakışma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int gun = GunSayisiHesapla(dateTimePicker1.Value, dateTimePicker2.Value);

            if (double.TryParse(textBox5.Text, out double gunlukFiyat))
            {
                double toplamUcret = RezervasyonUcretiHesapla(gun, gunlukFiyat, checkBox2.Checked);

                int satirIndex = dataGridView1.Rows.Add(
                    textBox1.Text,
                    textBox2.Text,
                    textBox3.Text,
                    textBox4.Text,
                    richTextBox1.Text,
                    comboBox1.Text,
                    comboBox2.Text,
                    gun,
                    toplamUcret
                );

                dataGridView1.Rows[satirIndex].Tag = Tuple.Create(dateTimePicker1.Value.Date, dateTimePicker2.Value.Date);

                MessageBox.Show("Rezervasyon başarıyla kaydedildi.");
            }
            else
            {
                MessageBox.Show("Ücret hesaplanamadı, günlük fiyatı kontrol edin.");
            }
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            AlanlariTemizle();
        }

        private void button1_Click(object sender, EventArgs e) { }
        private void button1_Click_1(object sender, EventArgs e) { }
        private void tabPage1_Click(object sender, EventArgs e) { }
    }
}