using System;
using System.Drawing;
using System.IO; 
using System.Windows.Forms;

namespace JuegoPOO
{
    public partial class Form1 : Form
    {
        Personaje jugador;
        Personaje enemigo;

        Random random = new Random();

        bool turnoJugador = true;
        int turno = 1;
        int contadorPartidas = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            if (cmbPersonaje.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un personaje");
                return;
            }

            CrearJugador();
            contadorPartidas++;
            enemigo = CrearEnemigo();

            InicializarBarras();
            IniciarCombate();
        }

        private void CrearJugador()
        {
            string tipo = cmbPersonaje.SelectedItem.ToString();

            switch (tipo)
            {
                case "Guerrero":
                    jugador = new Guerrero("Guerrero");
                    CargarImagen(pbJugador, "imagenes/guerrero.JPG");
                    break;

                case "Mago":
                    jugador = new Mago("Mago");
                    CargarImagen(pbJugador, "imagenes/mago.JPG");
                    break;

                default:
                    jugador = new Arquero("Arquero");
                    CargarImagen(pbJugador, "imagenes/arquero.JPG");
                    break;
            }
        }

        private Personaje CrearEnemigo()
        {
            txtLog.AppendText($"Partida número: {contadorPartidas}\n");

            if (contadorPartidas % 5 == 0)
            {
                txtLog.AppendText("¡CUIDADO! Ha aparecido el JEFE FINAL.\n");
                CargarImagen(pbEnemigo, "imagenes/Boss.JPG");
                return new Boss("¡EL GRAN JEFE!");
            }

            int tipo = random.Next(1, 4);

            switch (tipo)
            {
                case 1:
                    CargarImagen(pbEnemigo, "imagenes/guerrero.JPG");
                    return new Guerrero("Guerrero Enemigo");

                case 2:
                    CargarImagen(pbEnemigo, "imagenes/mago.JPG");
                    return new Mago("Mago Enemigo");

                default:
                    CargarImagen(pbEnemigo, "imagenes/arquero.JPG");
                    return new Arquero("Arquero Enemigo");
            }
        }

        private void btnAtacar_Click(object sender, EventArgs e)
        {
            if (!ValidarTurno()) return;

            int daño = jugador.Atacar();
            EjecutarAtaque(jugador, enemigo, daño, "Jugador ataca");

            if (VerificarFinCombate(enemigo)) return;

            CambiarTurno();
            TurnoEnemigo();
        }

        private void btnEspecial_Click(object sender, EventArgs e)
        {
            if (!ValidarTurno()) return;

            int daño = jugador.Ataque * 2;
            EjecutarAtaque(jugador, enemigo, daño, "Ataque especial");

            if (VerificarFinCombate(enemigo)) return;

            CambiarTurno();
            TurnoEnemigo();
        }

        private void btnCurar_Click(object sender, EventArgs e)
        {
            if (jugador == null)
            {
                MessageBox.Show("Primero crea un personaje.");
                return;
            }

            int curacion = 20;
            jugador.Vida += curacion;

            if (jugador.Vida > pbVidaJugador.Maximum)
                jugador.Vida = pbVidaJugador.Maximum;

            pbVidaJugador.Value = jugador.Vida;

            txtLog.AppendText($"Jugador se cura {curacion} puntos.\n\n");
        }

        private void TurnoEnemigo()
        {
            int accion = random.Next(1, 3);

            if (accion == 1)
            {
                int daño = enemigo.Atacar();
                EjecutarAtaque(enemigo, jugador, daño, "Enemigo ataca");
            }
            else
            {
                int curar = random.Next(10, 20);
                enemigo.Vida += curar;

                if (enemigo.Vida > pbVidaEnemigo.Maximum)
                    enemigo.Vida = pbVidaEnemigo.Maximum;

                txtLog.AppendText($"Enemigo se cura {curar}\n");
            }

            if (VerificarFinCombate(jugador)) return;

            turnoJugador = true;
            turno++;
            lblTurno.Text = "Turno: Jugador";

            txtLog.AppendText($"Turno {turno}\n\n");
        }

        private void EjecutarAtaque(Personaje atacante, Personaje defensor, int daño, string mensaje)
        {
            defensor.Vida -= daño;

            if (defensor.Vida < 0)
                defensor.Vida = 0;

            txtLog.AppendText($"{mensaje} y causa {daño} de daño\n");

            ActualizarBarras();
        }

        private void ActualizarBarras()
        {
            pbVidaJugador.Value = jugador.Vida;
            pbVidaEnemigo.Value = enemigo.Vida;
        }

        private bool VerificarFinCombate(Personaje personaje)
        {
            if (personaje.Vida <= 0)
            {
                if (personaje == enemigo)
                    MessageBox.Show("¡Ganaste!");
                else
                    MessageBox.Show("Perdiste");

                return true;
            }
            return false;
        }

        private bool ValidarTurno()
        {
            if (!turnoJugador)
            {
                MessageBox.Show("Es turno del enemigo");
                return false;
            }
            return true;
        }

        private void CambiarTurno()
        {
            turnoJugador = false;
            lblTurno.Text = "Turno: Enemigo";
        }

        private void InicializarBarras()
        {
            pbVidaJugador.Maximum = jugador.Vida;
            pbVidaJugador.Value = jugador.Vida;

            pbVidaEnemigo.Maximum = enemigo.Vida;
            pbVidaEnemigo.Value = enemigo.Vida;
        }

        private void IniciarCombate()
        {
            turnoJugador = true;
            turno = 1;

            lblTurno.Text = "Turno: Jugador";

            txtLog.AppendText($"Jugador eligió: {jugador.Nombre}\n");
            txtLog.AppendText($"Enemigo apareció: {enemigo.Nombre}\n");
            txtLog.AppendText("¡Comienza la batalla!\n\n");
        }

        private void CargarImagen(PictureBox pb, string ruta)
        {
            if (File.Exists(ruta))
                pb.Image = Image.FromFile(ruta);
        }
    }
}