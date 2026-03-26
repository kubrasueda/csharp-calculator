using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hesap_Makinesi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private char islem;
        private string islem2;
        private void Sbuton_Click(object sender, EventArgs e)
        {
            Button sayiBtn = (Button)sender;

            // Eğer işlem henüz seçilmemişse, sayıyı label1'e ekle
            if (islem == '\0' && string.IsNullOrEmpty(islem2))
            {
                // İlk sayıyı giriyorsanız label1'e ekleyin
                if (label1.Text == "")
                {
                    label1.Text = sayiBtn.Text;
                }
                else
                {
                    label1.Text += sayiBtn.Text;
                }
            }
            else
            {
                // İşlem seçildikten sonra sayıyı label3'e ekle
                if (label3.Text == "")
                {
                    label3.Text = sayiBtn.Text;
                }
                else
                {
                    label3.Text += sayiBtn.Text;
                }
            }
        }
        private void Onbuton_Click(object sender, EventArgs e)
        {
            // İşlem seçilmediyse label1'e, aksi takdirde label3'e virgül ekle
            if (islem == '\0')
            {
                if (label1.Text != "")
                {
                    if (!label1.Text.Contains(","))
                    {
                        label1.Text += ",";
                    }
                }
            }
            else
            {
                if (label3.Text != "")
                {
                    if (!label3.Text.Contains(","))
                    {
                        label3.Text += ",";
                    }
                }
            }
        }

        private void Eksibuton_Click(Object sender, EventArgs e)
        {
            // Eğer işlem seçilmediyse, ilk sayının işaretini değiştir
            if (label1.Text != "" && label2.Text == "")
            {
                label1.Text = (Convert.ToDouble(label1.Text) * -1).ToString();
            }
            // Eğer işlem seçildiyse, ikinci sayının işaretini değiştir
            else if (label1.Text != "" && label2.Text != "" && label3.Text != "")
            {
                label3.Text = (Convert.ToDouble(label3.Text) * -1).ToString();
            }
        }

        private void Isbuton_Click(object sender, EventArgs e)
        {
            // İlk sayıyı girmeden işlem yapılmasına izin vermiyoruz
            if (label1.Text == "")
            {
                MessageBox.Show("İlk sayı girilmeden işlem girilemez.");
                return; // Eğer label1 boşsa işlem yapılmaz
            }

            Button isBtn = (Button)sender;

            if (isBtn.Text == "mod")
            {
                label2.Text = "mod";  // label2'ye "mod" yazdır
                islem = '%';           // Mod işlemi için islem değişkenine '%' karakterini atayın işlem türünü label2'ye yazdır
            }
            else
            {
                label2.Text = isBtn.Text;
                islem = Convert.ToChar(label2.Text);
            }

        }

        private void Isbuton2_Click(object sender, EventArgs e)
        {
            if(label1.Text == "")
            {
                MessageBox.Show("İlk sayı girilmeden işlem girilemez.");
                return; // Eğer label1 boşsa işlem yapılmaz
            }

            Button isBtn2 = (Button)sender;

            label2.Text = isBtn2.Text;
            islem2 = label2.Text;
        }
        
        private void kokButon_Click(object obj, EventArgs e)
        {
            if(label1.Text == "")
            {
                MessageBox.Show("İlk sayı girilmeden işlem girilemez.");
                return;
            }
            else
            {
                if(Convert.ToDouble(label1.Text) >= 0)
                {
                    label2.Text = "√";
                    label4.Text = Math.Sqrt(Convert.ToDouble(label1.Text)).ToString();
                }
                else
                {
                    MessageBox.Show("Negatif sayı ile kök alamazsınız.");
                    return;
                }
            }
            
        }

        private void fakButon_Click(Object sender, EventArgs e)
        {
            if (label1.Text == "")
            {
                MessageBox.Show("Sayı girilmeden faktöriyel hesaplanamaz!");
                return;       // Eğer label1 boşsa işlem yapılmaz
            }

            int s1 = Convert.ToInt32(label1.Text);

            if (s1 < 0)
            {
                MessageBox.Show("Negatif sayının faktöriyeli hesaplanamaz!");
                return;
            }
            long fak = 1;

            if (s1 == 0)
            {
                fak = 1;
            }

            for (int i = 2; i <= s1; i++)
            {
                fak *= i;
            }

            label2.Text = "!";
            label4.Text = "= " + fak.ToString();
        }

        private void fibbuton_Click(Object sender, EventArgs e)
        {
            int k = Convert.ToInt32(label1.Text);
            if (k < 0)
            {
                MessageBox.Show("Negatif sayının Fibonaccisi hesaplanamaz!");
                return;
            }
            if (k <= 1)
            {
                label4.Text = k.ToString();
                return;
            }

            long s1 = 0, s2 = 1;
            for (int i = 2; i <= k; i++)
            {
                long temp = s1 + s2;
                s1 = s2;
                s2 = temp;
            }
            label2.Text = "F";
            label4.Text ="= " + s2.ToString();
        }



        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Esittir_Click(object sender, EventArgs e)
        {
            double s1 = Convert.ToDouble(label1.Text), s2 = Convert.ToDouble(label3.Text);
            double sonuc = 0;

            switch (islem)
            {
                case '+':
                    sonuc = s1 + s2;
                    break;
                case '-':
                    sonuc = s1 - s2;
                    break;
                case '*':
                    sonuc = s1 * s2;
                    break;
                case '/':
                    if (s1 == 0)
                    {
                        label4.Text = "sonsuz";
                    }
                    else
                    {
                        sonuc = s1 / s2;
                    }
                    break;
                case '^':
                    sonuc = Math.Pow(s1, s2);
                    break;

            }
            int ss1 = Convert.ToInt32(s1);
            int ss2 = Convert.ToInt32(s2);
            switch (islem2)
            {
                case "Ebob":                   
                    while (ss2 != 0)
                    {
                        int temp = ss2;
                        ss2 = ss1 % ss2;
                        ss1 = temp;
                    }
                    sonuc = Convert.ToDouble(ss1);
                    break;
                case "Mod":
                    sonuc = (ss1 % ss2);
                    break;
            }
            label4.Text = "= " + sonuc.ToString();
        }

        private void CEbuton_Click(object sender, EventArgs e)
        {
            if (label4.Text == "")
            {
                if (islem == '\0' && islem2 == "")
                {
                    label1.Text = "";  // İlk sayıyı temizle
                }
                else
                {
                    // Eğer sadece bir işlem seçildiyse, ilk sayıyı temizlememek için
                    // öncelikle label2'yi temizlemeyi, sonra label3'ü temizlemeyi tercih ediyoruz
                    if (label3.Text != "")
                    {
                        label3.Text = "";  // İkinci sayıyı temizle
                    }
                    else if (label2.Text != "")
                    {
                        label2.Text = "";  // İşlem türünü temizle
                    }
                }
            }
        }
        private void Cbuton_Click(object sender, EventArgs e)
        {
            // Tüm label'ları temizle ve işlemi sıfırla
            label1.Text = "";
            label2.Text = "";
            label3.Text = "";
            label4.Text = "";
            islem = '\0';
            islem2 = "";
        }

        private void SilButon_Click(object sender, EventArgs e)
        {
            // Eğer işlem yapılmamışsa (islem ve islem2 boşsa), label1'deki son karakteri sil
            if (islem == '\0' && string.IsNullOrEmpty(islem2) && label1.Text.Length > 0)
            {
                string yeni = "";
                for (int i = 0; i < label1.Text.Length - 1; i++)
                {
                    yeni += label1.Text[i];
                }
                label1.Text = yeni; 
            }
            // Eğer işlem yapılmışsa ve ikinci sayı girilmemişse, label2'deki işlem türünden son karakteri sil
            else if ((islem != '\0' || !string.IsNullOrEmpty(islem2)) && label3.Text == "" && label2.Text.Length > 0)
            {
                string yeni = "";
                for (int i = 0; i < label2.Text.Length - 1; i++)
                {
                    yeni += label2.Text[i];
                }
                label2.Text = yeni;
            }
            // Eğer işlem yapılmışsa ve ikinci sayı girilmişse, label3'teki ikinci sayıdan son karakteri sil
            else if (label3.Text.Length > 0)
            {
                string yeni = "";
                for (int i = 0; i < label3.Text.Length - 1; i++)
                {
                    yeni += label3.Text[i]; 
                }
                label3.Text = yeni; 
            }
        }
    }
}