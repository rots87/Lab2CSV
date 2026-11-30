using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Lab2CSV.Models;
using Lab2CSV.Services;

namespace Lab2CSV
{
    public partial class PreviewForm : Form
    {
        private readonly Dictionary<string, Dictionary<string, object>> _data;
        private readonly DatabaseService _dbService;

        public PreviewForm(Dictionary<string, Dictionary<string, object>> data)
        {
            InitializeComponent();
            _data = data;
            _dbService = new DatabaseService();
            ConfigurarTabla();
            CargarDatos();

            btnAtras.Click += btnAtras_Click;
        }

        private void ConfigurarTabla()
        {
            dgvResultados.Columns.Clear();
            dgvResultados.AutoGenerateColumns = false;

            foreach (var col in ReportColumns.All)
            {
                dgvResultados.Columns.Add(col.Header, col.Header);
            }

            dgvResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvResultados.ReadOnly = true;

            btnExportar.Click += BtnExportar_Click;
        }

        private void CargarDatos()
        {
            dgvResultados.Rows.Clear();

            foreach (var boletaKey in _data.Keys)
            {
                var boleta = _data[boletaKey];
                var resultados = (Dictionary<int, string>)boleta["Resultados"];

                int rowIndex = dgvResultados.Rows.Add();
                DataGridViewRow row = dgvResultados.Rows[rowIndex];

                foreach (var col in ReportColumns.All)
                {
                    string valor = "#NULL#";

                    if (col.TestId.HasValue)
                    {
                        if (resultados.TryGetValue(col.TestId.Value, out var resultado))
                            valor = resultado;
                    }
                    else if (col.FixedKey is not null && boleta.TryGetValue(col.FixedKey, out var fijo))
                    {
                        valor = fijo?.ToString() ?? "#NULL#";
                    }

                    row.Cells[col.Header].Value = valor;
                }

                string estado = boleta["StdoBoleta"]?.ToString() ?? "";
                if (estado == "A") row.DefaultCellStyle.BackColor = Color.LightGreen;
                else if (estado == "R") row.DefaultCellStyle.BackColor = Color.Salmon;
            }
        }

        private void BtnExportar_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog();
            sfd.Filter = "CSV files (*.csv)|*.csv";
            sfd.FileName = $"Reporte_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            if (sfd.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                CsvReportWriter.WriteFile(sfd.FileName, _data.Values);

                var listaBoletas = _data.Keys;
                _dbService.MarcarOrdenesComoProcesadas(listaBoletas);

                MessageBox.Show("Archivo generado y base de datos actualizada con éxito. El programa se cerrará.",
                                "Proceso Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Application.Exit();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en el proceso final: {ex.Message}", "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAtras_Click(object? sender, EventArgs e)
        {
            DialogResult confirmacion = MessageBox.Show(
                "¿Desea regresar a la selección de fechas? Los datos no se guardarán.",
                "Regresar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
