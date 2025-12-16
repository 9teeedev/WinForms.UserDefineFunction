namespace WinForms.UserDefineFunction
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        string firstname;
        string lastname;
        string username;
        string password;
        string retypepassword;
        private bool check_firstname()
        {
            firstname = textBox1.Text;
            if (string.IsNullOrWhiteSpace(firstname))
            {
                MessageBox.Show("กำหนดให้ชื่อไม่เป็นค่าว่าง", "ชื่อ");
                textBox1.Focus();
                return false;
            }
            if (firstname.Length < 2)
            {
                MessageBox.Show("กำหนดให้ชื่อไม่ต่ำกว่า 2 ตัวอักษร", "ชื่อ");
                textBox1.Focus();
                return false;
            }
            return true;
        }
        private bool check_lastname()
        {
            lastname = textBox5.Text;
            if (string.IsNullOrWhiteSpace(lastname))
            {
                MessageBox.Show("กำหนดให้ชื่อไม่เป็นค่าว่าง", "นามสกุล");
                textBox1.Focus();
                return false;
            }
            if (lastname.Length < 2)
            {
                MessageBox.Show("กำหนดให้ชื่อไม่ต่ำกว่า 2 ตัวอักษร", "นามสกุล");
                textBox1.Focus();
                return false;
            }
            return true;
        }
        private bool check_name(TextBox name)
        {
            if (string.IsNullOrWhiteSpace(name.Text))
            {
                MessageBox.Show("ต้องไม่เป็นค่าว่าง", "แจ้งเตือน");
                name.Focus();
                return false;
            }
            if (name.Text.Length < 2)
            {
                MessageBox.Show("ต้องไม่ต่ำกว่า 2 ตัวอักษร", "แจ้งเตือน");
                name.Focus();
                return false;
            }
            return true;
        }
        private bool check_username()
        {
            username = textBox2.Text;
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("กำหนดให้ชื่อผู้ใช้ไม่เป็นค่าว่าง", "แจ้งเตือน");
                textBox2.Focus();
                return false;
            }
            if (username.Length > 20)
            {
                MessageBox.Show("กำหนดให้ชื่อผู้ใช้ไม่เกิน 20 ตัวอักษร", "แจ้งเตือน");
                textBox2.Focus();
                return false;
            }
            return true;
        }

        private bool check_password(TextBox password, TextBox confirmPassword)
        {
            
            if (string.IsNullOrWhiteSpace(password.Text) || string.IsNullOrWhiteSpace(confirmPassword.Text))
            {
                MessageBox.Show("กำหนดให้รหัสผ่านไม่เป็นค่าว่าง", "แจ้งเตือน");
                password.Focus();
                return false;
            }
            if (password.Text.Length < 8 || confirmPassword.Text.Length < 8)
            {
                MessageBox.Show("กำหนดให้รหัสผ่านไม่ต่ำกว่า 8 ตัวอักษร", "แจ้งเตือน");
                password.Focus();
                return false;
            }
            if (password.Text != confirmPassword.Text)
            {
                MessageBox.Show("รหัสผ่านไม่ตรงกัน", "แจ้งเตือน");
                confirmPassword.Focus();
                return false;
            }
            MessageBox.Show("สมัครสมาชิกเรียบร้อย", "แจ้งเตือน");
            return true;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            //check_firstname();
            //if (!isValid) return;

            //check_lastname();
            //if (!isValid) return;

            if (!check_name(textBox1)) return;

            if (!check_name(textBox5)) return;

            if (!check_username()) return;

            if (!check_password(textBox3, textBox4)) return;
        }
    }
}
