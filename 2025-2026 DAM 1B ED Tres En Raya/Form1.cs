using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2025_2026_DAM_1B_ED_Tres_En_Raya
{
    public partial class Form1 : Form
    {
        private Button[,] tablero;
        private bool turnoX;
        private int fichasX;
        private int fichasO;

        public Form1()
        {
            InitializeComponent();

            tablero = new Button[3, 3];
            turnoX = true;
            fichasX = 4;
            fichasO = 4;

            for (int i = 0; i < tablero.GetLength(0); i++)
            {
                for (int j = 0; j < tablero.GetLength(1); j++)
                {
                    tablero[i, j] = new Button();

                    tablero[i, j].Height = 100;
                    tablero[i, j].Width = 100;

                    tablero[i, j].Top = (i + 1) * 100;
                    tablero[i, j].Left = j * 100;

                    tablero[i, j].Tag = "" + i + "" + j;

                    tablero[i, j].BackgroundImageLayout = ImageLayout.Zoom;

                    tablero[i, j].Click += new EventHandler(botonPulsado);

                    this.Controls.Add(tablero[i, j]);
                }
            }
        }

        private void botonPulsado(object sender, EventArgs e)
        {
            Button boton = (Button)sender;

            if (boton.Tag.Equals("X") || boton.Tag.Equals("O"))
            {
                MessageBox.Show("La casilla está ocupada.");
                return;
            }

            if (turnoX)
            {
                if (fichasX == 0)
                {
                    MessageBox.Show("No quedan fichas para el jugador X.");
                    return;
                }

                boton.Tag = "X";
                boton.BackgroundImage = Properties.Resources.X;
                fichasX--;
                lblTurno.Text = "Turno de O";
                imgTurno.Image = Properties.Resources.O;
            }
            else
            {
                if (fichasO == 0)
                {
                    MessageBox.Show("No quedan fichas para el jugador O.");
                    return;
                }

                boton.Tag = "O";
                boton.BackgroundImage = Properties.Resources.O;
                fichasO--;
                lblTurno.Text = "Turno de X";
                imgTurno.Image = Properties.Resources.X;
            }

            turnoX = !turnoX;
            comprobarGanador();
        }

        private void comprobarGanador()
        {
            // DIAGONAL DESCENDENTE
            if (tablero[0, 0].Tag.Equals(tablero[1, 1].Tag) &&
                tablero[1, 1].Tag.Equals(tablero[2, 2].Tag))
            {
                MessageBox.Show("Ha ganado " + tablero[0, 0].Tag + ".");
                reiniciar();
            }

            // DIAGONAL ASCENDENTE
            if (tablero[2, 0].Tag.Equals(tablero[1, 1].Tag) &&
                tablero[1, 1].Tag.Equals(tablero[0, 2].Tag))
            {
                MessageBox.Show("Ha ganado " + tablero[2, 0].Tag + ".");
                reiniciar();
            }

            // FILAS
            for (int i = 0; i < tablero.GetLength(0); i++)
            {
                if (tablero[i, 0].Tag.Equals(tablero[i, 1].Tag) &&
                tablero[i, 1].Tag.Equals(tablero[i, 2].Tag))
                {
                    MessageBox.Show("Ha ganado " + tablero[i, 0].Tag + ".");
                    reiniciar();
                }
            }

            // COLUMNAS
            for (int j = 0; j < tablero.GetLength(1); j++)
            {

                if (tablero[0, j].Tag.Equals(tablero[1, j].Tag) &&
                tablero[1, j].Tag.Equals(tablero[2, j].Tag))
                {
                    MessageBox.Show("Ha ganado " + tablero[0, j].Tag + ".");
                    reiniciar();
                }
            }
        }

        private void reiniciar()
        {
            fichasX = 4;
            fichasO = 4;
            turnoX = true;
            lblTurno.Text = "Turno de X";
            imgTurno.Image = Properties.Resources.X;

            for (int i = 0; i < tablero.GetLength(0); i++)
            {
                for (int j = 0; j < tablero.GetLength(1); j++)
                {
                    tablero[i, j].BackgroundImage = null;
                    tablero[i, j].Tag = "" + i + "" + j;
                }
            }
        }
    }
}
