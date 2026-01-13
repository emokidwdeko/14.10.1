using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp6
{
    public partial class CaptchForm : Form
    {
        public CaptchForm()
        {
            InitializeComponent();
        }

        private string Captch;
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
           // Проверка напичатанного текста и текста Captcha
           if (textBox2.Text == Captch)
                Close();
        }



        private void CaptchForm_Load_1(object sender, EventArgs e)
        {
            CreateCaptcha();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            CreateCaptcha();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            CreateCaptcha();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            CreateCaptcha();
        }

        private void CreateCaptcha()
        {
            timer2.Stop();

            string combination = "0123456789ABBГДЕЁЖЗИЙКЛИН" +
                                "ОПРСТУФХЦЧШЦЫЬЭЮЯабвгдеёжзийклинопрстуфхцчшцыьэюя";

            Captch = null;
            Random r = new Random();

            for (int i = 0; i < 5; i++)
                Captch += combination[r.Next(combination.Length)];

            label2.Text = Captch;
            textBox2.Text = ""; // очищаем поле ввода
            timer2.Start();
        }
    }
}
