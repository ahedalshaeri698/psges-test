using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace مكتبة_إلكترونية
{
    public partial class loginfm : Form
    {
        public string name = "ahed", pass = "1234";
        public loginfm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "")
            {
                MessageBox.Show("من فضلك إدخل البيانات ");

            }
            else

                if (textBox1.Text == name && textBox2.Text == pass)
                {
                    this.Hide();
                    واجهة_البحث m = new  واجهة_البحث();
                    m.Show();
                }
                else if (textBox1.Text != name)
                {
                    MessageBox.Show("إسم المستخدم خاطئ");
                }
                else
                    if (textBox2.Text != pass)
                    {
                        MessageBox.Show("كلمة المرور خاطئة");
                    }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
