using System;
using System.Windows.Forms;
using Lab2CSV.Services;

namespace Lab2CSV
{
    public partial class FechasForm : Form
    {
        private readonly DatabaseService _dbService;

        public FechasForm()
        {
            InitializeComponent();
            _dbService = new DatabaseService();

            this.Text = "Selección de Fechas";
            this.StartPosition = FormStartPosition.CenterScreen;

            dtpFechaInicio.Value = DateTime.Now;
            dtpFechaFin.Value = DateTime.Now;

            btnBuscar.Click += BtnBuscar_Click;
        }

        private void BtnBuscar_Click(object? sender, EventArgs e)
        {
            string mensaje = "El sistema procederá a consultar la base de datos.\n\n" +
                             "Dependiendo del volumen de información en el rango seleccionado, " +
                             "es posible que la aplicación no responda durante unos segundos.\n\n" +
                             "¿Desea continuar?";

            DialogResult resultado = MessageBox.Show(mensaje, "Confirmación de Consulta",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Information);

            if (resultado == DialogResult.No)
            {
                return;
            }

            try
            {
                DateTime inicio = dtpFechaInicio.Value.Date;
                DateTime fin = dtpFechaFin.Value.Date.AddDays(1);

                this.Cursor = Cursors.WaitCursor;
                btnBuscar.Enabled = false;

                var datos = _dbService.GenerateReport(inicio, fin);

                if (datos.Count == 0)
                {
                    MessageBox.Show("No se encontraron registros en el rango seleccionado.",
                                    "Sin Resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                this.Hide();

                using (PreviewForm preview = new PreviewForm(datos))
                {
                    preview.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error crítico: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                btnBuscar.Enabled = true;
                if (!this.Visible) this.Show();
            }
        }
    }
}
