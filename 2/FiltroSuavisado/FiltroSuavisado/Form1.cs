using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FiltroSuavisado
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog abrir = new OpenFileDialog();

            abrir.Filter = "Imagenes|*.jpg;*.jpeg;*.png;*.bmp";

            if (abrir.ShowDialog() == DialogResult.OK)
            {
                Original.Image = Image.FromFile(abrir.FileName);

                Original.SizeMode = PictureBoxSizeMode.Zoom;
                Resultado.SizeMode = PictureBoxSizeMode.Zoom;
            }

        }
        private Bitmap Suavizar(Bitmap original)
        {
            Bitmap resultado = new Bitmap(original);
           

            for (int x = 1; x < original.Width - 1; x++)
            {
                for (int y = 1; y < original.Height - 1; y++)
                {
                    int sumaR = 0;
                    int sumaG = 0;
                    int sumaB = 0;

                    for (int i = -1; i <= 1; i++)
                    {
                        for (int j = -1; j <= 1; j++)
                        {
                            Color vecino =
                                original.GetPixel(x + i, y + j);

                            sumaR += vecino.R;
                            sumaG += vecino.G;
                            sumaB += vecino.B;
                        }
                    }

                    resultado.SetPixel(
                        x,
                        y,
                        Color.FromArgb(
                            sumaR / 9,
                            sumaG / 9,
                            sumaB / 9));
                }
            }

            return resultado;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (Original.Image == null)
            {
                MessageBox.Show("Primero cargue una imagen.");
                return;
            }

            Bitmap img = new Bitmap(Original.Image);

            for (int k = 0; k < 1; k++)
            {
                img = Suavizar(img);
            }

            Resultado.Image = img;
        }
    }
}
