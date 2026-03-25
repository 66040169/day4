using System;
using System.Windows.Forms;

namespace WinFormsApp8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int lines = Convert.ToInt32(getlines.Text);
                string string_text = getstring.Text;
                string res = "";

                for (int line = 1; line <= lines; line++)
                {
                    for (int letter = 1; letter <= line; letter++)
                    {
                        res += string_text;
                    }
                    res += Environment.NewLine; // ใช้ Environment.NewLine เพื่อความชัวร์ใน Windows
                }
                showres.Text = res;
            }
            catch (Exception ex)
            {
                MessageBox.Show("กรุณากรอกตัวเลขในช่องจำนวนแถวให้ถูกต้องครับ", "ข้อผิดพลาด");
            }
        }
    }
}