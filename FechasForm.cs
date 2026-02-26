using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Lab2CSV.Services; // <--- Asegúrate que coincida con tu namespace

namespace Lab2CSV
{
    public partial class FechasForm : Form
    {
        private DatabaseService _dbService;

        public FechasForm()
        {
            InitializeComponent();
            _dbService = new DatabaseService();

            // Configuración inicial de la ventana
            this.Text = "Selección de Fechas";
            this.StartPosition = FormStartPosition.CenterScreen;

            // Fechas por defecto (Hoy)
            dtpFechaInicio.Value = DateTime.Now;
            dtpFechaFin.Value = DateTime.Now;

            // Vinculamos el evento del botón
            btnBuscar.Click += BtnBuscar_Click;
        }

        private void BtnBuscar_Click(object? sender, EventArgs e)
        {
            // --- MENSAJE DE ADVERTENCIA AL USUARIO ---
            string mensaje = "El sistema procederá a consultar la base de datos.\n\n" +
                             "Dependiendo del volumen de información en el rango seleccionado, " +
                             "es posible que la aplicación no responda durante unos segundos.\n\n" +
                             "¿Desea continuar?";

            DialogResult resultado = MessageBox.Show(mensaje, "Confirmación de Consulta",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Information);

            if (resultado == DialogResult.No)
            {
                return; // Si el usuario dice que no, cancelamos la operación
            }
            try
            {
                // 1. Obtener fechas
                // TRUCO IMPORTANTE: En tu Python tenías el problema del rango exclusivo (<).
                // Aquí tomamos la fecha de inicio a las 00:00:00
                DateTime inicio = dtpFechaInicio.Value.Date;

                // Y la fecha fin le sumamos 1 día para cubrir todo el día seleccionado hasta las 23:59:59 implícitamente
                DateTime fin = dtpFechaFin.Value.Date.AddDays(1);

                // Feedback visual (reloj de arena)
                this.Cursor = Cursors.WaitCursor;
                btnBuscar.Enabled = false;



                // 2. Llamar a la Base de Datos
                var datos = _dbService.GenerateReport(inicio, fin);

                // Restaurar cursor
                this.Cursor = Cursors.Default;
                btnBuscar.Enabled = true;

                // 3. Validar resultados
                if (datos.Count == 0)
                {
                    MessageBox.Show("No se encontraron registros en el rango seleccionado.",
                                    "Sin Resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 4. Abrir la Vista Previa (PreviewForm)
                // Ocultamos esta ventana temporalmente para que se sienta como un flujo
                this.Hide();

                // Pasamos los datos al otro formulario
                using (PreviewForm preview = new PreviewForm(datos))
                {
                    preview.ShowDialog(); // Esto detiene el código aquí hasta que cierres la otra ventana
                }

                // Cuando cierras la Preview, esta ventana reaparece
                this.Show();
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                btnBuscar.Enabled = true;
                MessageBox.Show($"Error crítico: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}