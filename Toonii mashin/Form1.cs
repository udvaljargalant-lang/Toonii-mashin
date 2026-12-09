
using System;
using System.Windows.Forms;
using System.Globalization;

namespace Toonii_mashin
{
    public partial class Form1 : Form
    {
        double too1 = 0;
        double too2 = 0;
        string uildel = "";
        bool shineToo = true;

        public Form1()
        {
            InitializeComponent();

            textBox1.Text = "0";
            textBox1.ReadOnly = true;
            textBox1.TextAlign = HorizontalAlignment.Right;

            Holboh(this);
        }

        // Бүх товчлуурыг холбох
        private void Holboh(Control control)
        {
            foreach (Control c in control.Controls)
            {
                if (c is Button btn)
                {
                    btn.Click -= button1_Click;
                    btn.Click += button1_Click;
                }

                if (c.HasChildren)
                {
                    Holboh(c);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string utga = btn.Text.Trim();

            // Тоо оруулах
            if (utga.Length == 1 &&
                char.IsDigit(utga[0]))
            {
                if (textBox1.Text == "0" || shineToo)
                {
                    textBox1.Text = utga;
                    shineToo = false;
                }
                else
                {
                    textBox1.Text += utga;
                }
            }

            // Арифметик үйлдэл сонгох
            else if (utga == "+" || utga == "-" ||
                     utga == "*" || utga == "/")
            {
                too1 = TooAvah();
                uildel = utga;
                shineToo = true;
            }

            // Хариу бодох
            else if (utga == "=")
            {
                too2 = TooAvah();
                double hariu = 0;

                switch (uildel)
                {
                    case "+":
                        hariu = too1 + too2;
                        break;

                    case "-":
                        hariu = too1 - too2;
                        break;

                    case "*":
                        hariu = too1 * too2;
                        break;

                    case "/":
                        if (too2 == 0)
                        {
                            MessageBox.Show(
                                "0-д хувааж болохгүй!");
                            return;
                        }

                        hariu = too1 / too2;
                        break;

                    default:
                        return;
                }

                textBox1.Text = hariu.ToString(
                    CultureInfo.InvariantCulture);

                too1 = hariu;
                uildel = "";
                shineToo = true;
            }

            // Цэвэрлэх
            else if (utga.ToLower() == "clear")
            {
                textBox1.Text = "0";
                too1 = 0;
                too2 = 0;
                uildel = "";
                shineToo = true;
            }

            // Эерэг, сөрөг тэмдэг солих
            else if (utga == "+/-")
            {
                double too = TooAvah();

                textBox1.Text = (-too).ToString(
                    CultureInfo.InvariantCulture);

                shineToo = false;
            }

            // Бутархай тоо оруулах
            else if (utga == "," || utga == ".")
            {
                if (shineToo)
                {
                    textBox1.Text = "0,";
                    shineToo = false;
                }
                else if (!textBox1.Text.Contains(",") &&
                         !textBox1.Text.Contains("."))
                {
                    textBox1.Text += ",";
                }
            }
        }

        // TextBox доторх утгыг тоо болгох
        private double TooAvah()
        {
            return double.Parse(
                textBox1.Text.Replace(",", "."),
                CultureInfo.InvariantCulture);
        }

        private void textBox1_TextChanged(
            object sender, EventArgs e)
        {
        }
    }
}
