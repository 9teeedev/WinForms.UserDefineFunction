using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinForms.UserDefineFunction
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int i;
            int j;
            if (int.TryParse(textBox1.Text, out i) && int.TryParse(textBox2.Text, out j))
            {
                label8.Text = $"I : {i}\nJ : {j}";
                SWAP(ref i, ref j);
                label5.Text = $"I : {i}\nJ : {j}";
            }
            else
            {
                label5.Text = "Invalid input";
                label8.Text = "Invalid input";
            }
        }
        void SWAP(ref int x, ref int y)
        {
            int z = x;
            x = y;
            y = z;
        }
        private int RandomNumber(ref int x)
        {
            Random rnd = new Random();
            x += rnd.Next(1, 100);
            return x;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int l = 0;
            if (int.TryParse(textBox4.Text, out l))
            {
                label11.Text = l.ToString();
                label14.Text = RandomNumber(ref l).ToString();
                textBox4.Text = l.ToString();
            }
            else
            {
                label11.Text = "Invalid input";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            double sumary = 0.0;
            string[] inputs = textBox3.Lines;
            double[] numbers = new double[inputs.Length];
            for(int i=0; i<inputs.Length; i++)
            {
                if(!double.TryParse(inputs[i], out numbers[i]))
                {
                    numbers[i] = 0.0;
                }
                
            }
            sumary = CalculateSumary(numbers);
            MessageBox.Show($"ผลรวม = {sumary:F2}");
        }

        private double CalculateSumary(double[] numbers)
        {
            return numbers.Sum();
        }
    }
}
