namespace WinForms.KeyboardAndMouseEvent
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
        }

        int step = 10;

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            //lblResult.Text = "กดปุ่ม: " + e.KeyCode.ToString();

            //if (e.KeyCode == Keys.Escape)
            //{
            //    Application.Exit();
            //}

            //if (e.Control && e.KeyCode == Keys.S)
            //{
            //    MessageBox.Show("Save");
            //}
            //else if (e.Control && e.KeyCode == Keys.O)
            //{
            //    MessageBox.Show("Open");
            //}
            //else if (e.Control && e.KeyCode == Keys.Q)
            //{
            //    Application.Exit();
            //}

            if (e.KeyCode == Keys.Up)
                lblResult.Top -= step;
            else if (e.KeyCode == Keys.Down)
                lblResult.Top += step;
            else if (e.KeyCode == Keys.Left)
                lblResult.Left -= step;
            else if (e.KeyCode == Keys.Right)
                lblResult.Left += step;

        }

        private void txtInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                TextBox tb = sender as TextBox;

                // อนุญาตตัวเลข และปุ่มควบคุม (Backspace)
                if (char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar))
                {
                    return;
                }

                // อนุญาตจุดทศนิยม (.)
                if (e.KeyChar == '.')
                {
                    // ถ้ามีจุดอยู่แล้ว ไม่ให้พิมพ์ซ้ำ
                    if (tb.Text.Contains("."))
                    {
                        e.Handled = true;
                    }
                    return;
                }


                e.Handled = true;
            }
        }

        private void txtCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.KeyChar = char.ToUpper(e.KeyChar);

            if (txtCode.Text.Length >= 5 && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = sender as TextBox;

            // จำกัดความยาวไม่เกิน 30 ตัว
            if (!char.IsControl(e.KeyChar) && tb.Text.Length >= 30)
            {
                e.Handled = true;
                return;
            }

            // อนุญาตปุ่มควบคุม (Backspace)
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            // ภาษาอังกฤษ (A-Z, a-z)
            bool isEnglish = (e.KeyChar >= 'A' && e.KeyChar <= 'Z') ||
                             (e.KeyChar >= 'a' && e.KeyChar <= 'z');

            // ภาษาไทย (Unicode)
            bool isThai = (e.KeyChar >= '\u0E00' && e.KeyChar <= '\u0E7F');

            // เว้นวรรค
            bool isSpace = e.KeyChar == ' ';

            // ถ้าไม่ใช่ ไทย / อังกฤษ / เว้นวรรค → ไม่อนุญาต
            if (!isEnglish && !isThai && !isSpace)
            {
                e.Handled = true;
            }
        }


    }
}
