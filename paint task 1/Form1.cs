using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace paint_task_1
{
    public partial class Form1 : Form
    {
        Bitmap canvas;
        Graphics graphics;

        string selectedShape = "";
        Color selectedColor = Color.Black;

        Point startPoint;
        Point currentPoint;

        bool isDrawing = false;

        PictureBox pictureBox;
        NumericUpDown numericUpDown;

        public Form1()
        {
            InitializeComponent();

            pictureBox = Controls.OfType<PictureBox>().FirstOrDefault();
            numericUpDown = Controls.OfType<NumericUpDown>().FirstOrDefault();

            canvas = new Bitmap(pictureBox.Width, pictureBox.Height);

            graphics = Graphics.FromImage(canvas);
            graphics.Clear(Color.White);

            pictureBox.Image = canvas;

            pictureBox.MouseDown += PictureBox_MouseDown;
            pictureBox.MouseMove += PictureBox_MouseMove;
            pictureBox.MouseUp += PictureBox_MouseUp;
            pictureBox.Paint += PictureBox_Paint;

            foreach (Button btn in Controls.OfType<Button>())
            {
                btn.Click += Button_Click;
            }
        }

        private void Button_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            switch (btn.Text.ToLower())
            {
                case "düzbucaqlı":
                    selectedShape = "Rectangle";
                    break;

                case "dairə":
                    selectedShape = "Ellipse";
                    break;

                case "xətt":
                    selectedShape = "Line";
                    break;

                case "rəng seç":
                    ColorDialog colorDialog = new ColorDialog();

                    if (colorDialog.ShowDialog() == DialogResult.OK)
                    {
                        selectedColor = colorDialog.Color;
                        btn.BackColor = selectedColor;
                        btn.ForeColor = Color.White;
                    }
                    break;

                case "təmizlə":
                    graphics.Clear(Color.White);
                    pictureBox.Invalidate();
                    break;

                case "yadda saxla":
                    SaveFileDialog saveDialog = new SaveFileDialog();

                    saveDialog.Filter = "PNG Image|*.png|JPEG Image|*.jpg|Bitmap Image|*.bmp";
                    saveDialog.FileName = "Sekil";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        canvas.Save(saveDialog.FileName);
                        MessageBox.Show("Şəkil uğurla yadda saxlanıldı!");
                    }
                    break;
            }
        }

        private void PictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && selectedShape != "")
            {
                isDrawing = true;
                startPoint = e.Location;
                currentPoint = e.Location;
            }
        }

        private void PictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing)
            {
                currentPoint = e.Location;
                pictureBox.Invalidate();
            }
        }

        private void PictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (isDrawing)
            {
                currentPoint = e.Location;

                DrawShape(graphics, startPoint, currentPoint);

                isDrawing = false;

                pictureBox.Invalidate();
            }
        }

        private void PictureBox_Paint(object sender, PaintEventArgs e)
        {
            if (isDrawing)
            {
                using (Pen pen = new Pen(selectedColor, (float)numericUpDown.Value))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;

                    Rectangle rect = GetRectangle(startPoint, currentPoint);

                    switch (selectedShape)
                    {
                        case "Rectangle":
                            e.Graphics.DrawRectangle(pen, rect);
                            break;

                        case "Ellipse":
                            e.Graphics.DrawEllipse(pen, rect);
                            break;

                        case "Line":
                            e.Graphics.DrawLine(pen, startPoint, currentPoint);
                            break;
                    }
                }
            }
        }

        private void DrawShape(Graphics g, Point start, Point end)
        {
            using (Pen pen = new Pen(selectedColor, (float)numericUpDown.Value))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;

                Rectangle rect = GetRectangle(start, end);

                switch (selectedShape)
                {
                    case "Rectangle":
                        g.DrawRectangle(pen, rect);
                        break;

                    case "Ellipse":
                        g.DrawEllipse(pen, rect);
                        break;

                    case "Line":
                        g.DrawLine(pen, start, end);
                        break;
                }
            }
        }

        private Rectangle GetRectangle(Point start, Point end)
        {
            return new Rectangle(
                Math.Min(start.X, end.X),
                Math.Min(start.Y, end.Y),
                Math.Abs(end.X - start.X),
                Math.Abs(end.Y - start.Y)
            );
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            graphics.Dispose();
            canvas.Dispose();

            base.OnFormClosing(e);
        }
    }
}