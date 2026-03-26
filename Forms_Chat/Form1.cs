using System.DirectoryServices.ActiveDirectory;

namespace Forms_Chat
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != string.Empty)
            {
                label4.Text = string.Empty;
                label1.Text = textBox1.Text;
                pictureBox1.Visible = true;
                label1.Visible = true;
                textBox1.Clear();
                bool bulundu = false;

                for (int i = 0; i < Class1.soru.Count; i++)
                {
                    if (label1.Text.ToLower() == Class1.soru[i])
                    {
                        label2.Text = Class1.cevap[i];
                        label2.Visible = true;
                        pictureBox2.Visible = true;
                        bulundu = true;
                        break;
                    }
                }

                if (!bulundu)
                {
                    label2.Text = "Soru Yanıtı Yok...";
                    label2.Visible = true;
                    pictureBox2.Visible = true;
                }
            }
            else
            {
                button1.Enabled = false;
                label4.Text = "LÜTFEN DOLDURUNUZ";
                label4.Visible = true;
                timer1.Start();
            }
        }
       

        private void timer1_Tick(object sender, EventArgs e)
        {
            button1.Enabled = true;
            timer1.Stop();
        }
    }
}
