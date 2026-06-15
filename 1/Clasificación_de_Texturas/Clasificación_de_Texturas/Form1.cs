using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clasificación_de_Texturas
{
    public partial class Form1 : Form
    {

        Bitmap bmpOriginal;
        Bitmap bmpResultado;
        string[,] clases;
        
        public Form1()
        {
            InitializeComponent();
        }
        private void Original_MouseClick(object sender, MouseEventArgs e)
        {
            Bitmap bmp = new Bitmap(Original.Image);

            Color c = bmp.GetPixel(e.X, e.Y);

            MessageBox.Show(
                "R=" + c.R +
                " G=" + c.G +
                " B=" + c.B);
        }
        private void Original_Click(object sender, EventArgs e)
        {
            }

        private void button1_Click(object sender, EventArgs e)
        {

            OpenFileDialog abrir = new OpenFileDialog();
            abrir.Filter = "Imagenes|*.jpg;*.jpeg;*.png;*.bmp";

            if (abrir.ShowDialog() == DialogResult.OK)
            {
                bmpOriginal = new Bitmap(abrir.FileName);

                Original.Image = bmpOriginal;

                Original.SizeMode = PictureBoxSizeMode.Zoom;
                resultado.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {

            if (bmpOriginal == null)
            {
                MessageBox.Show("Cargue una imagen.");
                return;
            }

            bmpResultado = new Bitmap(bmpOriginal.Width, bmpOriginal.Height);

            clases = new string[bmpOriginal.Width, bmpOriginal.Height];

            for (int x = 0; x < bmpOriginal.Width; x++)
            {
                for (int y = 0; y < bmpOriginal.Height; y++)
                {
                    Color p = bmpOriginal.GetPixel(x, y);

                    int r = p.R;
                    int g = p.G;
                    int b = p.B;

                    // Césped
                    if (g > r + 15 && g > b + 15)
                    {
                        bmpResultado.SetPixel(x, y, Color.Lime);
                        clases[x, y] = "Césped";
                    }

                    // Tierra
                    else if (r > 100 && g > 60 && b < 100)
                    {
                        bmpResultado.SetPixel(x, y, Color.SaddleBrown);
                        clases[x, y] = "Tierra";
                    }

                    //Agua
                    else if (b > 100 && g > 20 && r < 20)
                    {
                        bmpResultado.SetPixel(x, y, Color.Blue);
                        clases[x, y] = "Agua";
                    }
                    // Asfalto
                    else if (Math.Abs(r - g) < 25 &&
                             Math.Abs(g - b) < 25 &&
                             r >= 50 &&
                             r <= 150)
                    {
                        bmpResultado.SetPixel(x, y, Color.DarkGray);
                        clases[x, y] = "Asfalto";
                    }

                    // Cemento
                    else if (Math.Abs(r - g) < 20 &&
                             Math.Abs(g - b) < 20 &&
                             r > 170)
                    {
                        bmpResultado.SetPixel(x, y, Color.White);
                        clases[x, y] = "Cemento";
                    }

                    else
                    {
                        bmpResultado.SetPixel(x, y, p);
                        clases[x, y] = "No clasificado";
                    }
                }
            }

            resultado.Image = bmpResultado;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void resultado_MouseClick(object sender, MouseEventArgs e)
        {
            if (bmpResultado == null)
                return;

            float imageAspect = (float)bmpResultado.Width / bmpResultado.Height;
            float boxAspect = (float)resultado.Width / resultado.Height;

            float scale;
            int offsetX = 0;
            int offsetY = 0;

            if (imageAspect > boxAspect)
            {
                scale = (float)resultado.Width / bmpResultado.Width;
                offsetY = (int)((resultado.Height - bmpResultado.Height * scale) / 2);
            }
            else
            {
                scale = (float)resultado.Height / bmpResultado.Height;
                offsetX = (int)((resultado.Width - bmpResultado.Width * scale) / 2);
            }

            int realX = (int)((e.X - offsetX) / scale);
            int realY = (int)((e.Y - offsetY) / scale);

            if (realX < 0 || realY < 0 ||
                realX >= bmpResultado.Width ||
                realY >= bmpResultado.Height)
                return;

            MessageBox.Show(
                "Clase detectada: " + clases[realX, realY]
            );
         }
        
       
    }
}
