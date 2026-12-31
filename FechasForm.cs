using System;
using System.Threading;
using System.Windows.Forms;
using Lab2CSV.Services;

namespace Lab2CSV
{
    public partial class FechasForm : Form
    {
        private readonly DatabaseService _dbService;
        private CancellationTokenSource? _cts;
        private bool _consultaEnCurso;

        public FechasForm()
        {
            InitializeComponent();
            CentrarBotones();
            _dbService = new DatabaseService();

            this.Text = "Selección de Fechas";
            this.StartPosition = FormStartPosition.CenterScreen;

            dtpFechaInicio.Value = DateTime.Now;
            dtpFechaFin.Value = DateTime.Now;

            btnBuscar.Click += BtnBuscar_Click;
            btnCancelar.Click += BtnCancelar_Click;
            this.FormClosing += FechasForm_FormClosing;
            dtpFechaInicio.ValueChanged += (_, _) => ValidarFechas();
            dtpFechaFin.ValueChanged += (_, _) => ValidarFechas();

            ValidarFechas();
        }

        private const int EspacioEntreBotones = 10;

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            CentrarBotones();
        }

        private void CentrarBotones()
        {
            if (btnBuscar is null || btnCancelar is null) return;

            int anchoTotal = btnBuscar.Width + EspacioEntreBotones + btnCancelar.Width;
            btnBuscar.Left = (ClientSize.Width - anchoTotal) / 2;
            btnCancelar.Left = btnBuscar.Right + EspacioEntreBotones;
        }

        private bool ValidarFechas()
        {
            bool valido = DateRangeValidator.IsValid(dtpFechaInicio.Value, dtpFechaFin.Value);
            lblError.Text = valido ? "" : DateRangeValidator.InvalidRangeMessage;
            btnBuscar.Enabled = valido && !_consultaEnCurso;
            return valido;
        }

        private async void BtnBuscar_Click(object? sender, EventArgs e)
        {
            if (!ValidarFechas()) return;

            DateTime inicio = dtpFechaInicio.Value.Date;
            DateTime fin = DateRangeValidator.GetExclusiveEnd(dtpFechaFin.Value);

            var cts = new CancellationTokenSource();
            _cts = cts;
            SetConsultando(true);
            lblError.Text = "";
            bool exportacionCompletada = false;

            try
            {
                var datos = await _dbService.GenerateReportAsync(inicio, fin, cts.Token);

                if (datos.Count == 0)
                {
                    MessageBox.Show("No se encontraron registros en el rango seleccionado.",
                                    "Sin Resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                this.Hide();

                using (PreviewForm preview = new PreviewForm(datos))
                {
                    exportacionCompletada = preview.ShowDialog() == DialogResult.OK;
                }
            }
            catch (OperationCanceledException)
            {
                lblError.Text = "Consulta cancelada.";
            }
            catch (Exception) when (cts.IsCancellationRequested)
            {
                lblError.Text = "Consulta cancelada.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error crítico: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetConsultando(false);
                _cts = null;
                cts.Dispose();
                if (exportacionCompletada)
                {
                    this.Close();
                }
                else if (!this.Visible)
                {
                    this.Show();
                }
            }
        }

        private void BtnCancelar_Click(object? sender, EventArgs e)
        {
            if (_cts is null) return;

            btnCancelar.Enabled = false;
            lblError.Text = "Cancelando consulta...";
            _cts.Cancel();
        }

        private void FechasForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!_consultaEnCurso) return;

            e.Cancel = true;
            lblError.Text = "Cancelando consulta...";
            _cts?.Cancel();
        }

        private void SetConsultando(bool consultando)
        {
            _consultaEnCurso = consultando;
            progressBar.Visible = consultando;
            btnCancelar.Visible = consultando;
            btnCancelar.Enabled = consultando;
            dtpFechaInicio.Enabled = !consultando;
            dtpFechaFin.Enabled = !consultando;
            btnBuscar.Enabled = !consultando && DateRangeValidator.IsValid(dtpFechaInicio.Value, dtpFechaFin.Value);
            this.Cursor = consultando ? Cursors.WaitCursor : Cursors.Default;
        }
    }
}
