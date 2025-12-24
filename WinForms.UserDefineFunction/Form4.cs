using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinForms.UserDefineFunction
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string letter = (string)textBox1.Text;
            int size = int.Parse(textBox2.Text);
            if (radioButton1.Checked)
            {
                textBox3.Text = LetterTriangle1(letter, size);
            }
            else if (radioButton2.Checked)
            {
                textBox3.Text = LetterTriangle2(letter);
            }
            else if (radioButton3.Checked)
            {
                textBox3.Text = LetterTriangle3(letter, size, out string result);
            }
        }
        private string LetterTriangle1(string letter, int size)
        {
            return letter+size.ToString();
        }
        private string LetterTriangle2(string letter, int size = 5)
        {
            return letter + size.ToString();
        }
        private string LetterTriangle3(string letter, int size, out string result)
        {
            result = letter + size.ToString();
            return result;
        }

        

        
    }
}
