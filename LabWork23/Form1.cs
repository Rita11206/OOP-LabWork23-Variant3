using System;
using System.Drawing;
using System.Windows.Forms;

namespace GraphApp
{
    public partial class Form1 : Form
    {
        private double a = 1;
        private double b = 1;
        private bool isReady = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void BtnPlot_Click(object sender, EventArgs e)
        {
            // Перевірка, чи введено коректні числа
            if (double.TryParse(txtA.Text, out double inputA) &&
                double.TryParse(txtB.Text, out double inputB))
            {
                a = inputA;
                b = inputB;
                isReady = true;
                picGraph.Invalidate(); // Перемалювати PictureBox
            }
            else
            {
                MessageBox.Show("Будь ласка, введіть коректні числа для параметрів 'a' та 'b'.", "Помилка вводу");
            }
        }

        private void PicGraph_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int width = picGraph.Width;
            int height = picGraph.Height;
            int cx = width / 2;
            int cy = height / 2;

            float scale = 20f; // 20 пікселів = 1 одиниця

            Pen axisPen = new Pen(Color.Black, 1);
            Pen graphPen = new Pen(Color.Red, 2);
            Font font = new Font("Arial", 8);
            Brush brush = Brushes.Black;

            // Осі
            g.DrawLine(axisPen, 0, cy, width, cy);
            g.DrawLine(axisPen, cx, 0, cx, height);

            g.DrawString("X", font, brush, width - 15, cy - 15);
            g.DrawString("Y", font, brush, cx + 5, 5);
            g.DrawString("0", font, brush, cx + 2, cy + 2);

            // Засічки X
            for (int i = 1; i * scale < cx; i++)
            {
                g.DrawLine(axisPen, cx + i * scale, cy - 3, cx + i * scale, cy + 3);
                g.DrawLine(axisPen, cx - i * scale, cy - 3, cx - i * scale, cy + 3);

                if (i % 5 == 0)
                {
                    g.DrawString((i).ToString(), font, brush, cx + i * scale - 5, cy + 5);
                    g.DrawString((-i).ToString(), font, brush, cx - i * scale - 10, cy + 5);
                }
            }

            // Засічки Y
            for (int i = 1; i * scale < cy; i++)
            {
                g.DrawLine(axisPen, cx - 3, cy - i * scale, cx + 3, cy - i * scale);
                g.DrawLine(axisPen, cx - 3, cy + i * scale, cx + 3, cy + i * scale);

                if (i % 5 == 0)
                {
                    g.DrawString((i).ToString(), font, brush, cx + 5, cy - i * scale - 5);
                    g.DrawString((-i).ToString(), font, brush, cx + 5, cy + i * scale - 5);
                }
            }

            if (!isReady) return;

            // Розрахунок графіка
            // Гіперболічний косинус дуже швидко зростає, тому беремо невеликий діапазон для t
            float tMin = -3f;
            float tMax = 3f;
            float dt = 0.05f;

            PointF? prevPoint = null;

            for (float t = tMin; t <= tMax; t += dt)
            {
                // Варіант 3: x = a * ch(t), y = b * ch(t)
                double xMath = a * Math.Cosh(t);
                double yMath = b * Math.Cosh(t);

                float xScreen = cx + (float)(xMath * scale);
                float yScreen = cy - (float)(yMath * scale);

                PointF currentPoint = new PointF(xScreen, yScreen);

                // Оскільки гіперболічний косинус симетричний (ch(t) = ch(-t)),
                // графік буде малюватися туди й назад по одній і тій же траєкторії.
                if (prevPoint.HasValue)
                {
                    // Малюємо лінію, тільки якщо обидві точки знаходяться в межах розумних координат, 
                    // щоб уникнути помилок переповнення при великих значеннях
                    if (Math.Abs(currentPoint.X) < 10000 && Math.Abs(currentPoint.Y) < 10000 &&
                        Math.Abs(prevPoint.Value.X) < 10000 && Math.Abs(prevPoint.Value.Y) < 10000)
                    {
                        g.DrawLine(graphPen, prevPoint.Value, currentPoint);
                    }
                }
                prevPoint = currentPoint;
            }
        }
    }
}