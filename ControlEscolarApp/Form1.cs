using System;
using System.Drawing;
using System.Windows.Forms;

namespace ControlEscolarApp
{
    public partial class Form1 : Form
    {
        GestionDatos gd = new GestionDatos();
        DataGridView dgv = new DataGridView();
        Label lblEstadistica = new Label { Location = new Point(20, 250), AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) };

        public Form1()
        {
            this.Text = "Sistema Integral de Gestión Académica";
            this.Size = new Size(750, 500);
            this.BackColor = Color.FromArgb(240, 240, 240);

            // Configuración del DataGrid
            dgv.Size = new Size(700, 200); dgv.Location = new Point(20, 20);
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BorderStyle = BorderStyle.None;
            dgv.Columns.Add("Alumno", "Alumno");
            dgv.Columns.Add("P1", "P1");
            dgv.Columns.Add("P2", "P2");
            dgv.Columns.Add("P3", "P3");

            // Carga de datos
            for (int i = 0; i < gd.Alumnos.Length; i++)
                dgv.Rows.Add(gd.Alumnos[i], gd.Calificaciones[i, 0], gd.Calificaciones[i, 1], gd.Calificaciones[i, 2]);

            // Botones de acción avanzada
            string[] labels = { "CALCULAR PROMEDIOS", "GENERAR REPORTE", "LIMPIAR", "SALIR" };
            for (int i = 0; i < labels.Length; i++)
            {
                Button btn = new Button { Text = labels[i], Location = new Point(20 + (i * 170), 300), Size = new Size(160, 60), BackColor = Color.MidnightBlue, ForeColor = Color.White };
                btn.Click += Acciones_Click;
                this.Controls.Add(btn);
            }

            this.Controls.AddRange(new Control[] { dgv, lblEstadistica });
        }

        private void Acciones_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            if (b.Text == "CALCULAR PROMEDIOS")
            {
                double totalPromedio = 0;
                for (int i = 0; i < gd.Alumnos.Length; i++) totalPromedio += gd.ObtenerPromedio(i);
                lblEstadistica.Text = $"Promedio Grupal Actual: {(totalPromedio / gd.Alumnos.Length):F2}";
                MessageBox.Show("Cálculos de matriz realizados correctamente.", "Notificación");
            }
            else if (b.Text == "SALIR") Application.Exit();
        }
    }
}