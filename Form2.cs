using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinForms.KeyboardAndMouseEvent
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_MouseMove(object sender, MouseEventArgs e)
        {
            label1.Text = $"ตําแหน่งเมาส์ X={e.X}, Y={e.Y}";
            // ถ้า X และ Y เท่ากัน จะแสดงข้อความพิเศษ
            if (e.X == e.Y)
            {
                MessageBox.Show($"พิกัด X={e.X}, Y={e.Y} เท่ากัน");
            }
        }

        private void Form2_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                MessageBox.Show($"คลิกเมาส์ซ้าย พิกัด X={e.X}, Y={e.Y} เท่ากัน");
            }
            else if (e.Button == MouseButtons.Right)
            {
                MessageBox.Show($"คลิกเมาส์ขวา พิกัด X={e.X}, Y={e.Y} เท่ากัน");
            }
        }

        private void btnTest_MouseEnter(object sender, EventArgs e)
        {
            btnTest.BackColor = Color.Green;
        }

        private void btnTest_MouseLeave(object sender, EventArgs e)
        {
            btnTest.BackColor = SystemColors.Control;
        }
    }
}
