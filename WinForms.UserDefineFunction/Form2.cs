using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinForms.UserDefineFunction
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double txtHeight = 0.0;
            double txtBase = 0.0;
            double triangleArea = 0.0;
            if (double.TryParse(textBox1.Text, out txtHeight) && double.TryParse(textBox2.Text, out txtBase))
            {
                triangleArea = CalculateTriangleArea(txtHeight, txtBase);
                label5.Text = triangleArea.ToString("F2");
            }
            else
            {
                label5.Text = "Invalid input";
            }
        }

        double CalculateTriangleArea(double height, double baseLength)
        {
            return 0.5 * height * baseLength;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double radius = 0.0;
            double circleArea = 0.0;
            double circleLength = 0.0;

            if (double.TryParse(textBox4.Text, out radius))
            {
                circleArea = CalCircleArea(radius);
                circleLength = CalCircleLength(radius);

                label11.Text = circleLength.ToString("F2");
                label10.Text = circleArea.ToString("F2");
            }
            else
            {
                label11.Text = "Invalid input";
                label10.Text = "Invalid input";
            }
        }
        double CalCircleArea(double radius = 0, double Pi = 3.14)
        {
            double circleArea = Pi * double.Pow(radius, 2);
            return circleArea;
        }
        double CalCircleLength(double radius = 0)
        {
            double circleLength = 2 * double.Pi * radius;
            return circleLength;
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
