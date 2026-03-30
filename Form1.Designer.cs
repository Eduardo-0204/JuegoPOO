using System.Drawing;
using System.Windows.Forms;

namespace JuegoPOO
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblJugador = new Label();
            lblVidaJugador = new Label();
            lblVidaEnemigo = new Label();
            lblTurno = new Label();
            cmbPersonaje = new ComboBox();
            btnCrear = new Button();
            btnAtacar = new Button();
            btnEspecial = new Button();
            btnCurar = new Button();
            pbVidaJugador = new ProgressBar();
            pbVidaEnemigo = new ProgressBar();
            pbJugador = new PictureBox();
            pbEnemigo = new PictureBox();
            txtLog = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pbJugador).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbEnemigo).BeginInit();
            SuspendLayout();
            // 
            // lblJugador
            // 
            lblJugador.Location = new Point(30, 20);
            lblJugador.Name = "lblJugador";
            lblJugador.Size = new Size(100, 23);
            lblJugador.TabIndex = 0;
            lblJugador.Text = "Jugador:";
            // 
            // lblVidaJugador
            // 
            lblVidaJugador.Location = new Point(30, 60);
            lblVidaJugador.Name = "lblVidaJugador";
            lblVidaJugador.Size = new Size(100, 23);
            lblVidaJugador.TabIndex = 2;
            lblVidaJugador.Text = "Vida";
            // 
            // lblVidaEnemigo
            // 
            lblVidaEnemigo.Location = new Point(400, 60);
            lblVidaEnemigo.Name = "lblVidaEnemigo";
            lblVidaEnemigo.Size = new Size(100, 23);
            lblVidaEnemigo.TabIndex = 3;
            lblVidaEnemigo.Text = "Vida";
            // 
            // lblTurno
            // 
            lblTurno.ForeColor = Color.Gold;
            lblTurno.Location = new Point(262, 20);
            lblTurno.Name = "lblTurno";
            lblTurno.Size = new Size(100, 23);
            lblTurno.TabIndex = 1;
            lblTurno.Text = "Turno: Jugador";
            // 
            // cmbPersonaje
            // 
            cmbPersonaje.BackColor = Color.Black;
            cmbPersonaje.ForeColor = Color.White;
            cmbPersonaje.Items.AddRange(new object[] { "Guerrero", "Mago", "Arquero" });
            cmbPersonaje.Location = new Point(136, 17);
            cmbPersonaje.Name = "cmbPersonaje";
            cmbPersonaje.Size = new Size(120, 36);
            cmbPersonaje.TabIndex = 4;
            // 
            // btnCrear
            // 
            btnCrear.Location = new Point(30, 320);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(75, 23);
            btnCrear.TabIndex = 9;
            btnCrear.Click += btnCrear_Click;
            // 
            // btnAtacar
            // 
            btnAtacar.Location = new Point(150, 320);
            btnAtacar.Name = "btnAtacar";
            btnAtacar.Size = new Size(75, 23);
            btnAtacar.TabIndex = 10;
            btnAtacar.Click += btnAtacar_Click;
            // 
            // btnEspecial
            // 
            btnEspecial.Location = new Point(270, 320);
            btnEspecial.Name = "btnEspecial";
            btnEspecial.Size = new Size(75, 23);
            btnEspecial.TabIndex = 11;
            btnEspecial.Click += btnEspecial_Click;
            // 
            // btnCurar
            // 
            btnCurar.Location = new Point(390, 320);
            btnCurar.Name = "btnCurar";
            btnCurar.Size = new Size(75, 23);
            btnCurar.TabIndex = 12;
            btnCurar.Click += btnCurar_Click;
            // 
            // pbVidaJugador
            // 
            pbVidaJugador.Location = new Point(30, 280);
            pbVidaJugador.Name = "pbVidaJugador";
            pbVidaJugador.Size = new Size(180, 25);
            pbVidaJugador.TabIndex = 7;
            // 
            // pbVidaEnemigo
            // 
            pbVidaEnemigo.Location = new Point(370, 280);
            pbVidaEnemigo.Name = "pbVidaEnemigo";
            pbVidaEnemigo.Size = new Size(180, 25);
            pbVidaEnemigo.TabIndex = 8;
            // 
            // pbJugador
            // 
            pbJugador.BorderStyle = BorderStyle.Fixed3D;
            pbJugador.Location = new Point(30, 90);
            pbJugador.Name = "pbJugador";
            pbJugador.Size = new Size(180, 180);
            pbJugador.SizeMode = PictureBoxSizeMode.StretchImage;
            pbJugador.TabIndex = 5;
            pbJugador.TabStop = false;
            // 
            // pbEnemigo
            // 
            pbEnemigo.BorderStyle = BorderStyle.Fixed3D;
            pbEnemigo.Location = new Point(370, 90);
            pbEnemigo.Name = "pbEnemigo";
            pbEnemigo.Size = new Size(180, 180);
            pbEnemigo.SizeMode = PictureBoxSizeMode.StretchImage;
            pbEnemigo.TabIndex = 6;
            pbEnemigo.TabStop = false;
            // 
            // txtLog
            // 
            txtLog.BackColor = Color.Black;
            txtLog.ForeColor = Color.Lime;
            txtLog.Location = new Point(30, 370);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(520, 150);
            txtLog.TabIndex = 13;
            // 
            // Form1
            // 
            BackColor = Color.FromArgb(30, 30, 30);
            ClientSize = new Size(600, 550);
            Controls.Add(lblJugador);
            Controls.Add(lblTurno);
            Controls.Add(lblVidaJugador);
            Controls.Add(lblVidaEnemigo);
            Controls.Add(cmbPersonaje);
            Controls.Add(pbJugador);
            Controls.Add(pbEnemigo);
            Controls.Add(pbVidaJugador);
            Controls.Add(pbVidaEnemigo);
            Controls.Add(btnCrear);
            Controls.Add(btnAtacar);
            Controls.Add(btnEspecial);
            Controls.Add(btnCurar);
            Controls.Add(txtLog);
            Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            ForeColor = Color.White;
            Name = "Form1";
            Text = " Juego RPG - Combate";
            ((System.ComponentModel.ISupportInitialize)pbJugador).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbEnemigo).EndInit();
            ResumeLayout(false);
            PerformLayout();

            // CONFIGURAR BOTONES BONITOS
            ConfigurarBoton(btnCrear, "Crear", 30, 320, Color.FromArgb(0, 200, 0));
            ConfigurarBoton(btnAtacar, "Atacar", 150, 320, Color.FromArgb(200, 0, 0));
            ConfigurarBoton(btnEspecial, "Especial", 270, 320, Color.FromArgb(0, 120, 255));
            ConfigurarBoton(btnCurar, "Curar", 390, 320, Color.FromArgb(255, 140, 0));
        }

        #endregion


        // MÉTODO PARA BOTONES

        private void ConfigurarBoton(Button btn, string texto, int x, int y, Color color)
        {
            btn.Text = texto;
            btn.Location = new Point(x, y);
            btn.Size = new Size(110, 45);

            btn.BackColor = color;
            btn.ForeColor = Color.White;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }

        private Label lblJugador;
        private Label lblVidaJugador;
        private Label lblVidaEnemigo;
        private Label lblTurno;

        private ComboBox cmbPersonaje;

        private Button btnCrear;
        private Button btnAtacar;
        private Button btnEspecial;
        private Button btnCurar;

        private ProgressBar pbVidaJugador;
        private ProgressBar pbVidaEnemigo;

        private PictureBox pbJugador;
        private PictureBox pbEnemigo;

        private TextBox txtLog;
    }

}