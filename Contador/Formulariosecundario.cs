#nullable disable
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Contador
{
    public partial class Formulariosecundario : Form
    {
        public static int Uno = 0;
        public static int Dos = 0;
        public Formulariosecundario()
        {

            InitializeComponent();
            textBox1.KeyDown += TextBox1_KeyDown;
            textBox2.KeyDown += TextBox2_KeyDown;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Uno++;

            CambiarImagen(Uno);
        }
        private void TextBox1_KeyDown(object sender, KeyEventArgs e)
        {
            // Si la tecla presionada es Enter
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; 

                
                textBox1.ReadOnly = true;

               
            }
        }
        private void TextBox2_KeyDown(object sender, KeyEventArgs e)
        {
       
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

             
                textBox2.ReadOnly = true;

             
            }
        }
        private void CambiarImagen(int numero)
        {
            switch (numero)
            {
                case 1:
                    pictureBox1.Image = Properties.Resources.palo1;
                    break;
                case 2:
                    pictureBox1.Image = Properties.Resources.palo2;
                    break;
                case 3:
                    pictureBox1.Image = Properties.Resources.palo3;
                    break;
                case 4:
                    pictureBox1.Image = Properties.Resources.palo4;
                    break;
                case 5:
                    pictureBox1.Image = Properties.Resources.palo5;
                    break;
                case 6:
                    pictureBox2.Image = Properties.Resources.palo1;
                    break;
                case 7:
                    pictureBox2.Image = Properties.Resources.palo2;
                    break;
                case 8:
                    pictureBox2.Image = Properties.Resources.palo3;
                    break;
                case 9:
                    pictureBox2.Image = Properties.Resources.palo4;
                    break;
                case 10:
                    pictureBox2.Image = Properties.Resources.palo5;
                    break;
                case 11:
                    pictureBox3.Image = Properties.Resources.palo1;
                    break;
                case 12:
                    pictureBox3.Image = Properties.Resources.palo2;
                    break;
                case 13:
                    pictureBox3.Image = Properties.Resources.palo3;
                    break;
                case 14:
                    pictureBox3.Image = Properties.Resources.palo4;
                    break;
                case 15:
                    pictureBox3.Image = Properties.Resources.palo5;
                    break;
                default:
                    pictureBox1.Image = null; // si no hay imagen, queda vacío
                    break;
            }
        }
        private void CambiarImagen2(int numero)
        {
            switch (numero)
            {
                case 1:
                    pictureBox4.Image = Properties.Resources.palo1;
                    break;
                case 2:
                    pictureBox4.Image = Properties.Resources.palo2;
                    break;
                case 3:
                    pictureBox4.Image = Properties.Resources.palo3;
                    break;
                case 4:
                    pictureBox4.Image = Properties.Resources.palo4;
                    break;
                case 5:
                    pictureBox4.Image = Properties.Resources.palo5;
                    break;
                case 6:
                    pictureBox5.Image = Properties.Resources.palo1;
                    break;
                case 7:
                    pictureBox5.Image = Properties.Resources.palo2;
                    break;
                case 8:
                    pictureBox5.Image = Properties.Resources.palo3;
                    break;
                case 9:
                    pictureBox5.Image = Properties.Resources.palo4;
                    break;
                case 10:
                    pictureBox5.Image = Properties.Resources.palo5;
                    break;
                case 11:
                    pictureBox6.Image = Properties.Resources.palo1;
                    break;
                case 12:
                    pictureBox6.Image = Properties.Resources.palo2;
                    break;
                case 13:
                    pictureBox6.Image = Properties.Resources.palo3;
                    break;
                case 14:
                    pictureBox6.Image = Properties.Resources.palo4;
                    break;
                case 15:
                    pictureBox6.Image = Properties.Resources.palo5;
                    break;
                default:
                    pictureBox1.Image = null; // si no hay imagen, queda vacío
                    break;
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Contador_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Dos++;

            CambiarImagen2(Dos);
        }
    }
}
