using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Lab2CSV.Services;

namespace Lab2CSV
{
    public partial class PreviewForm : Form
    {
        private Dictionary<string, Dictionary<string, object>> _data;
        private DatabaseService _dbService;

        private class ColumnaInfo
        {
            public string Header { get; set; }
            public string KeyFija { get; set; }
            public int? IdPrueba { get; set; }

            public ColumnaInfo(string header, string keyFija, int? idPrueba = null)
            {
                Header = header;
                KeyFija = keyFija;
                IdPrueba = idPrueba;
            }
        }

        private readonly List<ColumnaInfo> _todasLasColumnas = new List<ColumnaInfo>
        {
            new ColumnaInfo("codigoE", "codigoE"),
            new ColumnaInfo("Boleta", "Boleta"),
            new ColumnaInfo("FechaTomaMx", "FechaTomaMx"),
            new ColumnaInfo("Paciente", "Paciente"),
            new ColumnaInfo("Edad", "Edad"),
            new ColumnaInfo("Sexo", "Sexo"),
            new ColumnaInfo("Expediente", "Expediente"),
            new ColumnaInfo("Recepcion", "Recepcion"),
            new ColumnaInfo("Procesamiento", "Procesamiento"),
            new ColumnaInfo("FResultado", "FResultado"),
            new ColumnaInfo("Resultado", null, 852),
            new ColumnaInfo("FechaRechazo", "FechaRechazo"),
            new ColumnaInfo("EstadoPaciente", "EstadoPaciente"),
            new ColumnaInfo("StdoBoleta", "StdoBoleta"),
            new ColumnaInfo("Update", "Update"),
            new ColumnaInfo("ReferidoPor", "ReferidoPor"),
            new ColumnaInfo("Id", "Id"),
            new ColumnaInfo("ResultadoIRT", null, 859),
            new ColumnaInfo("ResultadoPKU", null, 854),
            new ColumnaInfo("Resultado17OH", null, 883),
            new ColumnaInfo("ResultadoJarabeA1", null, 886),
            new ColumnaInfo("ResultadoJarabeA2", null, 885),
            new ColumnaInfo("ResultadoTyr", null, 888),
            new ColumnaInfo("ResultHbF", null, 889),
            new ColumnaInfo("ResultHbA", null, 890),
            new ColumnaInfo("ResultHbS", null, 891),
            new ColumnaInfo("ResultHbC", null, 892)
        };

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

            foreach (var col in _todasLasColumnas)
            {
                dgvResultados.Columns.Add(col.Header, col.Header);
            }

            dgvResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            // CAMBIO: Hacer toda la tabla de solo lectura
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

                foreach (var col in _todasLasColumnas)
                {
                    string valor = "#NULL#";

                    if (col.IdPrueba.HasValue)
                    {
                        if (resultados.ContainsKey(col.IdPrueba.Value))
                            valor = resultados[col.IdPrueba.Value];
                    }
                    else
                    {
                        if (boleta.ContainsKey(col.KeyFija))
                            valor = boleta[col.KeyFija]?.ToString() ?? "#NULL#";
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
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV files (*.csv)|*.csv";
            sfd.FileName = $"Reporte_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // 1. Generamos el archivo físico
                    GenerarArchivoCSV(sfd.FileName);

                    // 2. ACTUALIZACIÓN REAL EN BASE DE DATOS - Marca Update='X' donde esté NULL
                    var listaBoletas = _data.Keys;
                    _dbService.MarcarOrdenesComoProcesadas(listaBoletas);

                    // 3. Mensaje final y cierre
                    MessageBox.Show("Archivo generado y base de datos actualizada con éxito. El programa se cerrará.",
                                    "Proceso Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Application.Exit();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error en el proceso final: {ex.Message}", "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void GenerarArchivoCSV(string filepath)
        {
            StringBuilder sb = new StringBuilder();

            List<string> headers = new List<string>();
            foreach (var col in _todasLasColumnas)
            {
                headers.Add($"\"{col.Header}\"");
            }
            sb.AppendLine(string.Join(",", headers));

            foreach (var key in _data.Keys)
            {
                var boleta = _data[key];
                var resultados = (Dictionary<int, string>)boleta["Resultados"];
                List<string> rowValues = new List<string>();

                foreach (var col in _todasLasColumnas)
                {
                    string valor = "#NULL#";
                    if (col.IdPrueba.HasValue)
                    {
                        if (resultados.ContainsKey(col.IdPrueba.Value))
                            valor = resultados[col.IdPrueba.Value];
                    }
                    else
                    {
                        if (boleta.ContainsKey(col.KeyFija))
                            valor = boleta[col.KeyFija]?.ToString() ?? "#NULL#";
                    }
                    rowValues.Add(FormatearValorCSV(valor));
                }
                sb.AppendLine(string.Join(",", rowValues));
            }

            File.WriteAllText(filepath, sb.ToString(), Encoding.GetEncoding(1252));
        }

        private string FormatearValorCSV(string valor)
        {
            if (string.IsNullOrEmpty(valor)) return "\"\"";

            // IMPORTANTE: Los valores #NULL# no llevan comillas dobles
            if (valor.StartsWith("#")) return valor;

            return $"\"{valor.Replace("\"", "\"\"")}\"";
        }

        private void btnAtras_Click(object sender, EventArgs e)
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