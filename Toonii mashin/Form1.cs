using System;
using System.Globalization;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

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

            // Компьютерийн гарнаас удирдах
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
        }

        // Бүх товчлуурыг холбох
        private void Holboh(Control control)
        {
            foreach (Control c in control.Controls)
            {
                if (c is System.Windows.Forms.Button btn)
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

        // Mouse-оор товчлуур дарах
        private void button1_Click(object? sender, EventArgs e)
        {
            if (sender is System.Windows.Forms.Button btn)
            {
                Bodoh(btn.Text.Trim());
            }
        }

        // Keyboard-оор удирдах
        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            string utga = "";

            if (e.Control || e.Alt)
                return;

            // Гарны дээд талын тоонууд
            if (e.KeyCode >= Keys.D0 &&
                e.KeyCode <= Keys.D9 &&
                !e.Shift)
            {
                utga = ((int)e.KeyCode -
                        (int)Keys.D0).ToString();
            }

            // Гарны баруун талын тоонууд
            else if (e.KeyCode >= Keys.NumPad0 &&
                     e.KeyCode <= Keys.NumPad9)
            {
                utga = ((int)e.KeyCode -
                        (int)Keys.NumPad0).ToString();
            }

            else
            {
                switch (e.KeyCode)
                {
                    case Keys.Add:
                        utga = "+";
                        break;

                    case Keys.Subtract:
                    case Keys.OemMinus:
                        utga = "-";
                        break;

                    case Keys.Multiply:
                        utga = "*";
                        break;

                    case Keys.Divide:
                    case Keys.OemQuestion:
                        utga = "/";
                        break;

                    case Keys.D8 when e.Shift:
                        utga = "*";
                        break;

                    case Keys.Oemplus:
                        utga = e.Shift ? "+" : "=";
                        break;

                    case Keys.Enter:
                        utga = "=";
                        break;

                    case Keys.Escape:
                    case Keys.Delete:
                        utga = "clear";
                        break;

                    case Keys.Decimal:
                    case Keys.Oemcomma:
                    case Keys.OemPeriod:
                        utga = ",";
                        break;

                    case Keys.Back:
                        utga = "back";
                        break;

                    case Keys.F9:
                        utga = "+/-";
                        break;
                }
            }

            if (utga != "")
            {
                Bodoh(utga);

                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        // Enter товчийг найдвартай ажиллуулах
        protected override bool ProcessCmdKey(
            ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                Bodoh("=");
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Тооны машины үндсэн үйлдэл
        private void Bodoh(string utga)
        {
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

            // Арифметик үйлдэл
            else if (utga == "+" ||
                     utga == "-" ||
                     utga == "*" ||
                     utga == "/")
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
            else if (utga.ToLower() == "clear" ||
                     utga.ToLower() == "c")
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

            // Аравтын бутархай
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

            // Сүүлийн цифр устгах
            else if (utga == "back")
            {
                if (shineToo)
                    return;

                if (textBox1.Text.Length > 1)
                {
                    textBox1.Text =
                        textBox1.Text.Substring(
                            0, textBox1.Text.Length - 1);

                    if (textBox1.Text == "-")
                    {
                        textBox1.Text = "0";
                    }
                }

                else
                {
                    textBox1.Text = "0";
                }
            }
        }

        // TextBox-ийн утгыг тоо болгох
        private double TooAvah()
        {
            double.TryParse(
                textBox1.Text.Replace(",", "."),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double too);

            return too;
        }

        private void textBox1_TextChanged(
            object? sender, EventArgs e)
        {
        }

        private void button17_Click(
            object? sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged(
            object? sender, EventArgs e)
        {
        }
    }
}
