using System;
using System.IO; // Dosya okuma ve yazma iþlemleri için bu kütüphane þart
using System.Windows.Forms;

namespace WinFormsNotepad // Proje adýnýz neyse burada o yazar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Program baþladýðýnda dosya diyalog pencereleri için filtreleri ayarlayalým
            openFileDialog1.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            saveFileDialog1.Filter = "Text File (*.txt)|*.txt";
        }

        // "Dosya -> Yeni" menüsüne týklandýðýnda
        private void yeniToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // textBox1, tasarýmda eklediðimiz TextBox'ýn varsayýlan adýdýr.
            textBox1.Clear();
        }

        // "Dosya -> Aç" menüsüne týklandýðýnda
        private void açToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // openFileDialog1, tasarýmda eklediðimiz bileþenin adýdýr.
            // Kullanýcý bir dosya seçip "OK" butonuna basarsa...
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string dosyaYolu = openFileDialog1.FileName;
                    // Dosyanýn tüm içeriðini oku ve TextBox'a yazdýr
                    string icerik = File.ReadAllText(dosyaYolu);
                    textBox1.Text = icerik;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya okunurken bir hata oluþtu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // "Dosya -> Kaydet" menüsüne týklandýðýnda
        private void kaydetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // saveFileDialog1, tasarýmda eklediðimiz bileþenin adýdýr.
            // Kullanýcý bir yer seçip "Save" butonuna basarsa...
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string dosyaYolu = saveFileDialog1.FileName;
                    // TextBox'taki mevcut metni seçilen dosyaya yaz
                    File.WriteAllText(dosyaYolu, textBox1.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya kaydedilirken bir hata oluþtu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // "Dosya -> Çýkýþ" menüsüne týklandýðýnda
        private void çýkýþToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Uygulamayý kapat
            Application.Exit();
        }
    }
}