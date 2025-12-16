namespace WinForms.UserDefineFunction
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            textBox1 = new TextBox();
            groupBox1 = new GroupBox();
            button1 = new Button();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label3 = new Label();
            textBox2 = new TextBox();
            label4 = new Label();
            label2 = new Label();
            groupBox2 = new GroupBox();
            label15 = new Label();
            label11 = new Label();
            button2 = new Button();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label12 = new Label();
            label13 = new Label();
            textBox4 = new TextBox();
            label14 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(104, 55);
            label1.Name = "label1";
            label1.Size = new Size(57, 21);
            label1.TabIndex = 0;
            label1.Text = "ความสูง";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(176, 52);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(276, 29);
            textBox1.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(255, 192, 255);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(44, 27);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(664, 296);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "คำนวณพื้นที่สามเหลี่ยม";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(192, 255, 192);
            button1.Location = new Point(513, 52);
            button1.Name = "button1";
            button1.Size = new Size(107, 78);
            button1.TabIndex = 9;
            button1.Text = "Go";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(458, 191);
            label7.Name = "label7";
            label7.Size = new Size(62, 21);
            label7.TabIndex = 8;
            label7.Text = "cm. ^ 2";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(57, 191);
            label6.Name = "label6";
            label6.Size = new Size(104, 21);
            label6.TabIndex = 7;
            label6.Text = "พื้นที่สามเหลี่ยม";
            // 
            // label5
            // 
            label5.BackColor = Color.FromArgb(192, 192, 255);
            label5.Location = new Point(176, 147);
            label5.Name = "label5";
            label5.Size = new Size(276, 108);
            label5.TabIndex = 6;
            label5.Text = "label5";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(458, 104);
            label3.Name = "label3";
            label3.Size = new Size(34, 21);
            label3.TabIndex = 5;
            label3.Text = "cm.";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(176, 101);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(276, 29);
            textBox2.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(72, 104);
            label4.Name = "label4";
            label4.Size = new Size(89, 21);
            label4.TabIndex = 3;
            label4.Text = "ความยาวฐาน";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(458, 55);
            label2.Name = "label2";
            label2.Size = new Size(34, 21);
            label2.TabIndex = 2;
            label2.Text = "cm.";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.FromArgb(255, 192, 255);
            groupBox2.Controls.Add(label15);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(label13);
            groupBox2.Controls.Add(textBox4);
            groupBox2.Controls.Add(label14);
            groupBox2.Location = new Point(44, 348);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(664, 296);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            groupBox2.Text = "คำนวณพื้นที่วงกลม";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(458, 115);
            label15.Name = "label15";
            label15.Size = new Size(34, 21);
            label15.TabIndex = 11;
            label15.Text = "cm.";
            // 
            // label11
            // 
            label11.BackColor = Color.FromArgb(192, 192, 255);
            label11.Location = new Point(176, 93);
            label11.Name = "label11";
            label11.Size = new Size(276, 64);
            label11.TabIndex = 10;
            label11.Text = "label11";
            label11.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(192, 255, 192);
            button2.Location = new Point(513, 52);
            button2.Name = "button2";
            button2.Size = new Size(107, 78);
            button2.TabIndex = 9;
            button2.Text = "Go";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(458, 191);
            label8.Name = "label8";
            label8.Size = new Size(62, 21);
            label8.TabIndex = 8;
            label8.Text = "cm. ^ 2";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(81, 191);
            label9.Name = "label9";
            label9.Size = new Size(80, 21);
            label9.TabIndex = 7;
            label9.Text = "พื้นที่วงกลม";
            // 
            // label10
            // 
            label10.BackColor = Color.FromArgb(192, 192, 255);
            label10.Location = new Point(176, 169);
            label10.Name = "label10";
            label10.Size = new Size(276, 64);
            label10.TabIndex = 6;
            label10.Text = "label10";
            label10.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(91, 115);
            label12.Name = "label12";
            label12.Size = new Size(70, 21);
            label12.TabIndex = 3;
            label12.Text = "เส้นรอบวง";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(458, 55);
            label13.Name = "label13";
            label13.Size = new Size(34, 21);
            label13.TabIndex = 2;
            label13.Text = "cm.";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(176, 52);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(276, 29);
            textBox4.TabIndex = 1;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(126, 55);
            label14.Name = "label14";
            label14.Size = new Size(35, 21);
            label14.TabIndex = 0;
            label14.Text = "รัศมี";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 224, 192);
            ClientSize = new Size(1029, 680);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private GroupBox groupBox1;
        private Label label2;
        private Label label6;
        private Label label5;
        private Label label3;
        private TextBox textBox2;
        private Label label4;
        private Button button1;
        private Label label7;
        private GroupBox groupBox2;
        private Button button2;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label12;
        private Label label13;
        private TextBox textBox4;
        private Label label14;
        private Label label11;
        private Label label15;
    }
}