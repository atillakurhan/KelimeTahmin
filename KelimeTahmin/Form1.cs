using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KelimeTahmin
{
    public partial class Form1 : Form
    {
        ArrayList hayvanlar = new ArrayList() { "KEDİ", "KÖPEK", "ZÜRAFA", "PENGUEN", "TAVŞAN", "ASLAN", "KARTAL", "YUNUS", "FİL", "KAPLAN", "MAYMUN", "TİMSAH", "SİNCAP", "PAPAĞAN", "KAPLUMBAĞA" };
        ArrayList sehirler = new ArrayList() { "ANKARA", "İZMİR", "ANTALYA", "TRABZON", "MARDİN", "ESKİŞEHİR", "BURSA", "SAMSUN", "KONYA", "ADANA", "ERZURUM", "GAZİANTEP", "KAYSERİ", "RİZE", "ÇANAKKALE" };
        ArrayList meyveler = new ArrayList() { "ELMA", "ARMUT", "KARPUZ", "ÇİLEK", "MUZ", "PORTAKAL", "KİRAZ", "ŞEFTALİ", "KAVUN", "ÜZÜM", "İNCİR", "NAR", "ANANAS", "MANDALİNA", "KAYISI" };
        ArrayList ulkeler = new ArrayList() { "TÜRKİYE", "ALMANYA", "FRANSA", "İTALYA", "İSPANYA", "JAPONYA", "MISIR", "BREZİLYA", "KANADA", "HİNDİSTAN", "YUNANİSTAN", "MEKSİKA", "NORVEÇ", "ARJANTİN", "ÇİN" };
        ArrayList meslekler = new ArrayList() { "DOKTOR", "ÖĞRETMEN", "AVUKAT", "MÜHENDİS", "HEMŞİRE", "AŞÇI", "PİLOT", "POLİS", "İTFAİYECİ", "MİMAR", "ECZACI", "KUAFÖR", "FIRINCI", "BERBER", "GAZETECİ" };
        ArrayList sporlar = new ArrayList() { "FUTBOL", "BASKETBOL", "VOLEYBOL", "TENİS", "YÜZME", "BOKS", "GÜREŞ", "HENTBOL", "KAYAK", "OKÇULUK", "KARATE", "BİSİKLET", "ESKRİM", "GOLF", "BADMİNTON" };

        Random uret = new Random();
        string kelime = "";
        int sure = 20, hak = 3, puan = 0, acikHarf = 1;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            groupBox2.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked == false && radioButton2.Checked == false && radioButton3.Checked == false &&
                radioButton4.Checked == false && radioButton5.Checked == false && radioButton6.Checked == false)
            {
                MessageBox.Show("Lütfen bir kategori seçiniz");
            }
            else
            {
                ArrayList liste;
                if (radioButton1.Checked) liste = hayvanlar;
                else if (radioButton2.Checked) liste = sehirler;
                else if (radioButton3.Checked) liste = meyveler;
                else if (radioButton4.Checked) liste = ulkeler;
                else if (radioButton5.Checked) liste = meslekler;
                else liste = sporlar;

                if (liste.Count == 0)
                {
                    MessageBox.Show("Bu kategoride kelime kalmadı, başka kategori seçiniz");
                }
                else
                {
                    kelime = liste[uret.Next(0, liste.Count)].ToString();
                    liste.Remove(kelime);

                    acikHarf = 1;
                    hak = 3;
                    sure = 20;
                    label1.Text = sure.ToString();
                    label4.Text = "Kalan Hak: " + hak;
                    kelimeyiGoster();

                    textBox1.Clear();
                    groupBox1.Enabled = false;
                    groupBox2.Enabled = true;
                    textBox1.Focus();
                    timer1.Start();
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string tahmin = textBox1.Text.Trim().Replace("i", "İ").ToUpper();

            if (tahmin == "")
            {
                MessageBox.Show("Lütfen bir tahmin yazınız");
            }
            else if (tahmin == kelime)
            {
                timer1.Stop();
                int kazanilan = 10 + sure;
                puan = puan + kazanilan;
                listBox1.Items.Add(kelime + " - Doğru (+" + kazanilan + ")");
                MessageBox.Show("Tebrikler, doğru bildiniz! +" + kazanilan + " puan");
                kelimeBitti();
            }
            else
            {
                hak--;
                label4.Text = "Kalan Hak: " + hak;

                if (hak == 0)
                {
                    timer1.Stop();
                    listBox1.Items.Add(kelime + " - Bilemedi");
                    MessageBox.Show("Tahmin hakkınız bitti! Kelime: " + kelime);
                    kelimeBitti();
                }
                else
                {
                    MessageBox.Show("Yanlış tahmin! Kalan hak: " + hak);
                }
            }

            textBox1.Clear();
            textBox1.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (acikHarf < kelime.Length - 1)
            {
                acikHarf++;
                puan = puan - 5;
                label3.Text = "Puan: " + puan;
                kelimeyiGoster();
            }
            else
            {
                MessageBox.Show("Daha fazla ipucu verilemez");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult tus = MessageBox.Show("Oyun sıfırlansın mı?", "Kelime Tahmin", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (tus == DialogResult.Yes)
            {
                timer1.Stop();
                puan = 0;
                hak = 3;
                sure = 20;
                kelime = "";

                label1.Text = "20";
                label2.Text = "? ? ? ?";
                label3.Text = "Puan: 0";
                label4.Text = "Kalan Hak: 3";
                label5.Text = "Kategori seçip Yeni Kelime'ye basın";
                listBox1.Items.Clear();
                textBox1.Clear();
                radioButton1.Checked = false;
                radioButton2.Checked = false;
                radioButton3.Checked = false;
                radioButton4.Checked = false;
                radioButton5.Checked = false;
                radioButton6.Checked = false;

                groupBox1.Enabled = true;
                groupBox2.Enabled = false;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            sure--;
            label1.Text = sure.ToString();

            if (sure == 0)
            {
                timer1.Stop();
                listBox1.Items.Add(kelime + " - Süre doldu");
                MessageBox.Show("Süre doldu! Kelime: " + kelime);
                kelimeBitti();
            }
        }

        private void kelimeyiGoster()
        {
            string gorunen = "";
            for (int i = 0; i < kelime.Length; i++)
            {
                if (i < acikHarf)
                    gorunen = gorunen + kelime[i] + " ";
                else
                    gorunen = gorunen + "_ ";
            }
            label2.Text = gorunen;
            label5.Text = "İpucu: " + kelime.Length + " harfli bir kelime";
        }

        private void kelimeBitti()
        {
            label2.Text = kelime;
            label3.Text = "Puan: " + puan;
            groupBox2.Enabled = false;
            groupBox1.Enabled = true;
        }
    }
}
