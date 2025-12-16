namespace WinForms.UserDefineFunction
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            textBox2 = new TextBox();
            label3 = new Label();
            textBox3 = new TextBox();
            label4 = new Label();
            textBox4 = new TextBox();
            label5 = new Label();
            button1 = new Button();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            textBox5 = new TextBox();
            label10 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(128, 37);
            label1.Name = "label1";
            label1.Size = new Size(20, 15);
            label1.TabIndex = 0;
            label1.Text = "ชื่อ";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(154, 34);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(234, 23);
            textBox1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(407, 37);
            label2.Name = "label2";
            label2.Size = new Size(113, 15);
            label2.TabIndex = 2;
            label2.Text = "ต้องไม่ต่ำกว่า 2 ตัวอักษร";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(154, 112);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(234, 23);
            textBox2.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(85, 115);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 3;
            label3.Text = "ชื่อบัญชีผู้ใช้";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(154, 150);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(234, 23);
            textBox3.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(104, 153);
            label4.Name = "label4";
            label4.Size = new Size(44, 15);
            label4.TabIndex = 5;
            label4.Text = "รหัสผ่าน";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(154, 188);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(234, 23);
            textBox4.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(78, 191);
            label5.Name = "label5";
            label5.Size = new Size(70, 15);
            label5.TabIndex = 7;
            label5.Text = "ยืนยันรหัสผ่าน";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(192, 255, 255);
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(177, 236);
            button1.Name = "button1";
            button1.Size = new Size(182, 42);
            button1.TabIndex = 9;
            button1.Text = "สมัครสมาชิก";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(407, 115);
            label6.Name = "label6";
            label6.Size = new Size(107, 15);
            label6.TabIndex = 10;
            label6.Text = "ต้องไม่เกิน 20 ตัวอักษร";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(407, 153);
            label7.Name = "label7";
            label7.Size = new Size(97, 15);
            label7.TabIndex = 11;
            label7.Text = "ไม่ต่ำกว่า 8 ตัวอักษร";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(407, 191);
            label8.Name = "label8";
            label8.Size = new Size(93, 15);
            label8.TabIndex = 12;
            label8.Text = "รหัสผ่านต้องตรงกัน";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(407, 77);
            label9.Name = "label9";
            label9.Size = new Size(113, 15);
            label9.TabIndex = 15;
            label9.Text = "ต้องไม่ต่ำกว่า 2 ตัวอักษร";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(154, 74);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(234, 23);
            textBox5.TabIndex = 14;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(103, 77);
            label10.Name = "label10";
            label10.Size = new Size(45, 15);
            label10.TabIndex = 13;
            label10.Text = "นามสกุล";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            ClientSize = new Size(800, 450);
            Controls.Add(label9);
            Controls.Add(textBox5);
            Controls.Add(label10);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(button1);
            Controls.Add(textBox4);
            Controls.Add(label5);
            Controls.Add(textBox3);
            Controls.Add(label4);
            Controls.Add(textBox2);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "User Define Function";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private Label label2;
        private TextBox textBox2;
        private Label label3;
        private TextBox textBox3;
        private Label label4;
        private TextBox textBox4;
        private Label label5;
        private Button button1;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private TextBox textBox5;
        private Label label10;
    }
}
