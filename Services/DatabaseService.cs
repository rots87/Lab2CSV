using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Lab2CSV.Services
{
    public class DatabaseService
    {
        private const string ReportQuery = @"
                        SELECT OT.num_ingreso, 
                               TO_CHAR(OT.fecha_toma_muestra, 'YYYY-MM-DD HH24:MI:SS') as fecha_toma_safe, 
                               P.nombre, P.apellido, P.sexo, P.ci_paciente, 
                               TO_CHAR(RN.actualizado_timestamp, 'YYYY-MM-DD HH24:MI:SS') as rn_ts_safe, 
                               RN.valor AS valor_numerico, 
                               PR.id, PO.id AS po_id, OT.numero, OTDE.edad_dias, OTDE.edad_horas, 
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
                        ORDER BY OTDE.fecha_recepcion ASC, OT.id ASC, PO.id ASC, PR.id ASC, RN.id ASC, RA.id ASC";

        private const string MarkProcessedSql = @"
                            UPDATE orden_trabajo_datos_extra 
                            SET ""update"" = 'X' 
                            WHERE orden_id IN (
                                SELECT id FROM orden_trabajo WHERE num_ingreso = ANY(@nums)
                            ) AND (""update"" IS NULL OR ""update"" = '');";

        private NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(ConnectionStringProvider.GetConnectionString());
        }

        public Dictionary<string, Dictionary<string, object>> GenerateReport(DateTime fechaInicio, DateTime fechaFin)
        {
            var boletasAgrupadas = new Dictionary<string, Dictionary<string, object>>();
            var decisiones = new Dictionary<string, List<PruebaRowDecision>>();

            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();

                    using (var cmd = CreateReportCommand(conn, fechaInicio, fechaFin))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ProcessRow(reader, boletasAgrupadas, decisiones);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error: {ex.Message}", ex);
                }
            }

            AplicarDecisiones(boletasAgrupadas, decisiones);
            BoletaRules.ApplyFinalStatus(boletasAgrupadas.Values);
            BoletaRules.ReordenarHemoglobinas(boletasAgrupadas.Values);

            return boletasAgrupadas;
        }

        public async Task<Dictionary<string, Dictionary<string, object>>> GenerateReportAsync(
            DateTime fechaInicio,
            DateTime fechaFin,
            CancellationToken cancellationToken = default)
        {
            var boletasAgrupadas = new Dictionary<string, Dictionary<string, object>>();
            var decisiones = new Dictionary<string, List<PruebaRowDecision>>();

            await using (var conn = GetConnection())
            {
                try
                {
                    await conn.OpenAsync(cancellationToken).ConfigureAwait(false);

                    await using (var cmd = CreateReportCommand(conn, fechaInicio, fechaFin))
                    {
                        await using (var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                            {
                                ProcessRow(reader, boletasAgrupadas, decisiones);
                            }
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error: {ex.Message}", ex);
                }
            }

            AplicarDecisiones(boletasAgrupadas, decisiones);
            BoletaRules.ApplyFinalStatus(boletasAgrupadas.Values);
            BoletaRules.ReordenarHemoglobinas(boletasAgrupadas.Values);

            return boletasAgrupadas;
        }

        private static NpgsqlCommand CreateReportCommand(NpgsqlConnection conn, DateTime fechaInicio, DateTime fechaFin)
        {
            var cmd = new NpgsqlCommand(ReportQuery, conn);
            cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio);
            cmd.Parameters.AddWithValue("@FechaFin", fechaFin);
            return cmd;
        }

        private void ProcessRow(
            NpgsqlDataReader reader,
            Dictionary<string, Dictionary<string, object>> boletasAgrupadas,
            Dictionary<string, List<PruebaRowDecision>> decisiones)
        {
            string numIngreso = reader["num_ingreso"]?.ToString() ?? "";
            if (numIngreso == "1" || string.IsNullOrEmpty(numIngreso)) return;
            if (!long.TryParse(numIngreso, out _)) return;

            string fechaToma = ReportValueFormatter.ParseDateOnly(reader["fecha_toma_safe"]) ?? "NULL";
            string? fechaRecepcionStr = ReportValueFormatter.ParseDateOnly(reader["fecha_recep_safe"]);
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
                    codigoBloom, codigoDtic);
            }

            var boleta = boletasAgrupadas[numIngreso];
            var resultados = (Dictionary<int, string>)boleta["Resultados"];

            string? updateVal = reader["update_safe"]?.ToString();
            boleta["Update"] = !string.IsNullOrEmpty(updateVal) ? updateVal.ToUpper() : "#NULL#";

            var idPruebaObj = reader["id"];
            if (idPruebaObj != DBNull.Value)
            {
                int idPrueba = Convert.ToInt32(idPruebaObj);
                int poId = Convert.ToInt32(reader["po_id"]);
                string nombrePrueba = reader["nombre_prueba"]?.ToString() ?? "Prueba Desconocida";
                bool esValida = PruebaCatalog.ValidIds.Contains(idPrueba);

                if (!decisiones.TryGetValue(numIngreso, out var listaDecisiones))
                {
                    listaDecisiones = new List<PruebaRowDecision>();
                    decisiones[numIngreso] = listaDecisiones;
                }
                listaDecisiones.Add(new PruebaRowDecision(poId, idPrueba, nombrePrueba, esValida));

                if (esValida)
                {
                    string valorResultado = "#NULL#";

                    if (PruebaCatalog.NumericIds.Contains(idPrueba))
                    {
                        valorResultado = ReportValueFormatter.FormatNumber(reader["valor_numerico"]);
                    }
                    else if (PruebaCatalog.AlphaIds.Contains(idPrueba))
                    {
                        var validadoPor = reader["validado_por"] as int? ?? 0;

                        if (validadoPor != 0)
                            valorResultado = reader["valor_texto"]?.ToString() ?? "#NULL#";
                        else
                            valorResultado = ReportValueFormatter.FormatNumber(reader["valor_numerico"]);
                    }

                    if (valorResultado != "#NULL#") resultados[idPrueba] = valorResultado;

                    string? tsFinal = ReportValueFormatter.ParseDateTimeWithTime(reader["rn_ts_safe"]);
                    if (tsFinal == "#NULL#") tsFinal = ReportValueFormatter.ParseDateTimeWithTime(reader["ra_ts_safe"]);

                    if (tsFinal != "#NULL#")
                    {
                        UpdateFechaMasAntigua(boleta, "Procesamiento", tsFinal);
                        UpdateFechaMasAntigua(boleta, "FResultado", tsFinal);
                    }
                }
            }
        }

        private static void AplicarDecisiones(
            Dictionary<string, Dictionary<string, object>> boletasAgrupadas,
            Dictionary<string, List<PruebaRowDecision>> decisiones)
        {
            foreach (var par in decisiones)
            {
                if (!boletasAgrupadas.TryGetValue(par.Key, out var boleta)) continue;

                BoletaStatusDecision decision = PruebaSelection.Resolver(par.Value);

                if (decision.Aceptada)
                {
                    boleta["StdoBoleta"] = "A";
                    boleta["FechaRechazo"] = "#NULL#";
                }
                else
                {
                    boleta["StdoBoleta"] = "R";
                    if (decision.NombrePruebaRechazo != null)
                        boleta["Paciente"] = decision.NombrePruebaRechazo;
                }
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
                        using (var cmd = new NpgsqlCommand(MarkProcessedSql, conn))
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
                { "Resultados", PruebaCatalog.CreateEmptyResults() }
            };
        }

        private void UpdateFechaMasAntigua(Dictionary<string, object> boleta, string campo, string nuevaFechaHash)
        {
            string actual = boleta[campo]?.ToString() ?? "#NULL#";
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
