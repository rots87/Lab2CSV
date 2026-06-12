using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab2CSV.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString = "Host=172.17.90.26;Username=labsis;Password=labsis;Database=labsis;Port=5432";

        private readonly HashSet<int> _validIds = new HashSet<int> { 852, 859, 854, 883, 886, 885, 888, 889, 890, 891, 892 };
        private readonly HashSet<int> _numericIds = new HashSet<int> { 852, 854, 859, 883, 886, 885, 888 };
        private readonly HashSet<int> _alphaIds = new HashSet<int> { 889, 890, 891, 892 };

        public DatabaseService()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        private NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }

        public Dictionary<string, Dictionary<string, object>> GenerateReport(DateTime fechaInicio, DateTime fechaFin)
        {
            var boletasAgrupadas = new Dictionary<string, Dictionary<string, object>>();

            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = @"
                        SELECT OT.num_ingreso, 
                               TO_CHAR(OT.fecha_toma_muestra, 'YYYY-MM-DD HH24:MI:SS') as fecha_toma_safe, 
                               P.nombre, P.apellido, P.sexo, P.ci_paciente, 
                               TO_CHAR(RN.actualizado_timestamp, 'YYYY-MM-DD HH24:MI:SS') as rn_ts_safe, 
                               RN.valor AS valor_numerico, 
                               PR.id, OT.numero, OTDE.edad_dias, OTDE.edad_horas, 
                               SM.codigo_bloom, 
                               SM.codigo_dtic AS cod_dtic_safe, 
                               TO_CHAR(OTDE.fecha_recepcion, 'YYYY-MM-DD HH24:MI:SS') as fecha_recep_safe, 
                               RA.valor AS valor_texto, 
                               RA.validado_por, 
                               OTDE.update AS update_safe, 
                               TO_CHAR(RA.actualizado_timestamp, 'YYYY-MM-DD HH24:MI:SS') as ra_ts_safe, 
                               PR.nombre AS nombre_prueba,
                               OT.clasificacion_orden_trabajo_id,
                               OTDE.muestra as tipo_muestra
                        FROM orden_trabajo OT
                        LEFT JOIN paciente P ON OT.paciente_ID = P.id
                        LEFT JOIN prueba_orden PO ON OT.id = PO.orden_id
                        LEFT JOIN resultado_numer RN ON PO.id = RN.pruebao_id
                        LEFT JOIN prueba PR ON PR.id = PO.prueba_id
                        LEFT JOIN orden_trabajo_datos_extra OTDE ON OT.id = OTDE.orden_id
                        LEFT JOIN servicio_medico SM ON OT.servicio_medico_id = SM.id
                        LEFT JOIN resultado_alpha RA ON PO.id = RA.pruebao_id
                        WHERE OTDE.fecha_recepcion >= @FechaInicio AND OTDE.fecha_recepcion < @FechaFin
                        AND SM.codigo_bloom IS NOT NULL
                        AND SM.codigo_dtic IS NOT NULL
                        ORDER BY OTDE.fecha_recepcion ASC";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                        cmd.Parameters.AddWithValue("@FechaFin", fechaFin);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string numIngreso = reader["num_ingreso"]?.ToString() ?? "";
                                if (numIngreso == "1" || string.IsNullOrEmpty(numIngreso)) continue;
                                if (!long.TryParse(numIngreso, out _)) continue;  // skip si tiene guiones, letras, o es no-numérico


                                string fechaToma = ParseDateOnly(reader["fecha_toma_safe"]) ?? "NULL";
                                string? fechaRecepcionStr = ParseDateOnly(reader["fecha_recep_safe"]);
                                string fechaRecepcionSafe = fechaRecepcionStr != null ? $"#{fechaRecepcionStr}#" : "#NULL#";

                                string nombre = reader["nombre"]?.ToString() ?? "";
                                string apellido = reader["apellido"]?.ToString() ?? "";
                                string nombreCompleto = Regex.Replace($"{nombre} {apellido}", @"\s+", " ").Trim();
                                string nombrePaciente = UtfToAnsi(nombreCompleto);

                                int edadDias = reader["edad_dias"] as int? ?? 0;
                                int edadHoras = reader["edad_horas"] as int? ?? 0;
                                if (edadDias == 0 && edadHoras > 0) edadDias = edadHoras / 24;

                                string codigoBloom = reader["codigo_bloom"]?.ToString() ?? "#NULL#";
                                string codigoDtic = reader["cod_dtic_safe"]?.ToString() ?? "#NULL#";

                                if (!boletasAgrupadas.ContainsKey(numIngreso))
                                {
                                    boletasAgrupadas[numIngreso] = CreateBoletaBase(
                                        numIngreso, fechaToma, nombrePaciente, reader["sexo"]?.ToString(),
                                        reader["ci_paciente"]?.ToString(), edadDias, fechaRecepcionSafe,
                                        codigoBloom, codigoDtic
                                    );
                                }

                                var boleta = boletasAgrupadas[numIngreso];
                                var resultados = (Dictionary<int, string>)boleta["Resultados"];

                                string? updateVal = reader["update_safe"]?.ToString();
                                boleta["Update"] = !string.IsNullOrEmpty(updateVal) ? updateVal.ToUpper() : "#NULL#";

                                var idPruebaObj = reader["id"];
                                if (idPruebaObj != DBNull.Value)
                                {
                                    int idPrueba = Convert.ToInt32(idPruebaObj);
                                    string nombrePrueba = reader["nombre_prueba"]?.ToString() ?? "Prueba Desconocida";

                                    if (_validIds.Contains(idPrueba))
                                    {
                                        string valorResultado = "#NULL#";

                                        if (_numericIds.Contains(idPrueba))
                                        {
                                            valorResultado = FormatNumber(reader["valor_numerico"]);
                                        }
                                        else if (_alphaIds.Contains(idPrueba))
                                        {
                                            var validadoPor = reader["validado_por"] as int? ?? 0;

                                            if (validadoPor != 0)
                                                valorResultado = reader["valor_texto"]?.ToString() ?? "#NULL#";
                                            else
                                                valorResultado = FormatNumber(reader["valor_numerico"]);
                                        }

                                        // Guardamos el valor RAW en el ID original (antes del reordenamiento)
                                        if (valorResultado != "#NULL#") resultados[idPrueba] = valorResultado;

                                        string? tsFinal = ParseDateTimeWithTime(reader["rn_ts_safe"]);
                                        if (tsFinal == "#NULL#") tsFinal = ParseDateTimeWithTime(reader["ra_ts_safe"]);

                                        if (tsFinal != "#NULL#")
                                        {
                                            UpdateFechaMasAntigua(boleta, "Procesamiento", tsFinal);
                                            UpdateFechaMasAntigua(boleta, "FResultado", tsFinal);
                                        }

                                        boleta["StdoBoleta"] = "A";
                                        boleta["FechaRechazo"] = "#NULL#";
                                    }
                                    else
                                    {
                                        boleta["StdoBoleta"] = "R";
                                        boleta["Paciente"] = nombrePrueba;
                                        boleta["FechaRechazo"] = fechaRecepcionSafe;
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error: {ex.Message}", ex);
                }
            }

            ProcessFinalLogic(boletasAgrupadas);

            // NUEVO: Reordenar hemoglobinas después de procesar todo
            ReordenarHemoglobinas(boletasAgrupadas);

            return boletasAgrupadas;
        }

        /// <summary>
        /// Reordena los valores de hemoglobinas (F, A, S, C) a sus columnas correctas
        /// sin importar en qué ID de prueba (889-892) fueron almacenados originalmente.
        /// </summary>
        private void ReordenarHemoglobinas(Dictionary<string, Dictionary<string, object>> boletas)
        {
            foreach (var boleta in boletas.Values)
            {
                var resultados = (Dictionary<int, string>)boleta["Resultados"];

                // Diccionario temporal para almacenar los valores encontrados
                var hemoglobinaEncontrada = new Dictionary<string, string>();

                // Recorremos las 4 pruebas de hemoglobina (889-892)
                foreach (int idHb in _alphaIds)
                {
                    if (resultados.ContainsKey(idHb) && resultados[idHb] != "#NULL#")
                    {
                        string valor = resultados[idHb].Trim().ToUpper();

                        // Validamos que sea una letra válida (F, A, S, C)
                        if (valor == "F" || valor == "A" || valor == "S" || valor == "C")
                        {
                            // Guardamos el valor según la letra (el último prevalece)
                            hemoglobinaEncontrada[valor] = valor;
                        }
                    }
                }

                // Limpiamos los valores originales de las 4 columnas
                resultados[889] = "#NULL#";
                resultados[890] = "#NULL#";
                resultados[891] = "#NULL#";
                resultados[892] = "#NULL#";

                // Asignamos cada valor a su columna correcta según la letra
                if (hemoglobinaEncontrada.ContainsKey("F"))
                    resultados[889] = "F";  // ResultHbF

                if (hemoglobinaEncontrada.ContainsKey("A"))
                    resultados[890] = "A";  // ResultHbA

                if (hemoglobinaEncontrada.ContainsKey("S"))
                    resultados[891] = "S";  // ResultHbS

                if (hemoglobinaEncontrada.ContainsKey("C"))
                    resultados[892] = "C";  // ResultHbC
            }
        }

        public void MarcarOrdenesComoProcesadas(IEnumerable<string> numerosIngreso)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        string sql = @"
                            UPDATE orden_trabajo_datos_extra 
                            SET ""update"" = 'X' 
                            WHERE orden_id IN (
                                SELECT id FROM orden_trabajo WHERE num_ingreso = ANY(@nums)
                            ) AND (""update"" IS NULL OR ""update"" = '');";

                        using (var cmd = new NpgsqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("nums", numerosIngreso.ToArray());
                            cmd.ExecuteNonQuery();
                        }
                        trans.Commit();
                    }
                    catch { trans.Rollback(); throw; }
                }
            }
        }

        private Dictionary<string, object> CreateBoletaBase(string numIngreso, string fechaToma, string nombre, string? sexo, string? ci, int edad, string fechaRecepcion, string codBloom, string codDtic)
        {
            return new Dictionary<string, object>
            {
                { "codigoE", codBloom }, { "Boleta", numIngreso }, { "FechaTomaMx", $"#{fechaToma}#" },
                { "Paciente", nombre }, { "Edad", edad }, { "Sexo", sexo ?? "" }, { "Expediente", ci ?? "" },
                { "Recepcion", fechaRecepcion }, { "Procesamiento", "#NULL#" }, { "FResultado", "#NULL#" },
                { "FechaRechazo", fechaRecepcion }, { "EstadoPaciente", "#NULL#" }, { "StdoBoleta", "R" },
                { "Update", "#NULL#" }, { "ReferidoPor", "#NULL#" }, { "Id", codDtic },
                { "Resultados", new Dictionary<int, string> {
                    { 852, "#NULL#" }, { 859, "#NULL#" }, { 854, "#NULL#" }, { 883, "#NULL#" },
                    { 886, "#NULL#" }, { 885, "#NULL#" }, { 888, "#NULL#" }, { 889, "#NULL#" },
                    { 890, "#NULL#" }, { 891, "#NULL#" }, { 892, "#NULL#" }
                }}
            };
        }

        private void ProcessFinalLogic(Dictionary<string, Dictionary<string, object>> boletas)
        {
            foreach (var boleta in boletas.Values)
            {
                if (boleta["StdoBoleta"].ToString() == "R" && boleta["Procesamiento"].ToString() != "#NULL#")
                {
                    boleta["StdoBoleta"] = "A";
                    boleta["FechaRechazo"] = "#NULL#";
                }
            }
        }

        private string FormatNumber(object dbValue)
        {
            if (dbValue == DBNull.Value || dbValue == null || string.IsNullOrEmpty(dbValue.ToString()))
                return "#NULL#";
            if (decimal.TryParse(dbValue.ToString(), out decimal d))
                return d.ToString("0.0", CultureInfo.InvariantCulture);
            return dbValue.ToString();
        }

        private string? ParseDateOnly(object dbValue)
        {
            if (dbValue == DBNull.Value || dbValue == null) return null;
            if (DateTime.TryParse(dbValue.ToString(), out DateTime dt))
                return dt.ToString("yyyy-MM-dd");
            return null;
        }

        private string ParseDateTimeWithTime(object dbValue)
        {
            if (dbValue == DBNull.Value || dbValue == null) return "#NULL#";
            if (DateTime.TryParse(dbValue.ToString(), out DateTime dt))
                return $"#{dt:yyyy-MM-dd HH:mm:ss}#";
            return "#NULL#";
        }

        private void UpdateFechaMasAntigua(Dictionary<string, object> boleta, string campo, string nuevaFechaHash)
        {
            string actual = boleta[campo].ToString();
            if (actual == "#NULL#") { boleta[campo] = nuevaFechaHash; return; }
            try
            {
                DateTime dtAct = DateTime.Parse(actual.Trim('#'));
                DateTime dtNue = DateTime.Parse(nuevaFechaHash.Trim('#'));
                if (dtNue < dtAct) boleta[campo] = nuevaFechaHash;
            }
            catch { }
        }

        private string UtfToAnsi(string? text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            return text.Replace("ñ", "n").Replace("Ñ", "N")
                       .Replace("á", "a").Replace("Á", "A")
                       .Replace("é", "e").Replace("É", "E")
                       .Replace("í", "i").Replace("Í", "I")
                       .Replace("ó", "o").Replace("Ó", "O")
                       .Replace("ú", "u").Replace("Ú", "U");
        }
    }
}