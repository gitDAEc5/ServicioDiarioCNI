using CsvHelper;
using CsvHelper.Configuration;
using MySqlConnector;
using Npgsql;
using OfficeOpenXml;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ServicioDiarioCNI
{
    class ManejoDatos : AccesoDatos
    {
        //clase para Log
        Log lg = new Log();
        #region ALERTA CLOUD
        //cargar datos 9-1-1
        public void cargar911()
        {
            String calle = "";
            String ip = "";
            String UUID_ORIGEN = "";
            String folio = "";
            String yesterday = DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy") + " 00:00:00";
            String today = DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy") + " 23:59:59";
            //String yesterday = "01/10/2024 00:00:00";
            //String today = "14/10/2024 23:59:59";
            DataTable tabRepor = reportesTab();//instanciar tabla reportes
            for (int i = 0; i < GlobalVariables.RegionesD.Count; i++)
            {
                calle = GlobalVariables.RegionesD[i];//región a procesar
                ip = ipServer(calle);
                UUID_ORIGEN = GET_UUID_ORIGEN(calle);
                string oradb = "Data Source=(DESCRIPTION=" + "(ADDRESS=(PROTOCOL=TCP)(HOST=" + ip + ")(PORT=1521))" + "(CONNECT_DATA=" + "(SERVER = DEDICATED)" + "(SERVICE_NAME=acloudbd)));" + "User Id=ACLOUD_LECT;Password=lectura;";
                OracleConnection conn = new OracleConnection(oradb);
                try
                {
                    Console.WriteLine("CONECTANDO A REGIÓN: " + regJALISCO(calle));
                    //creating TNS entries                
                    conn.Open();
                    OracleCommand command = new OracleCommand();
                    command.Connection = conn;
                    //DATOS GENERALES
                    //configurar sesión
                    OracleGlobalization info = conn.GetSessionInfo();
                    //establecer formato
                    info.DateFormat = "dd-mm-yyyy hh24:mi:ss";
                    conn.SetSessionInfo(info);
                    command.CommandText = $@"SELECT E.ID_EVENTO, 
E.FOLIO,
CM.ID_ESTADO,
CM.ID_MUNICIPIO, 
CO.NOMBRE_ORIGEN,
TO_CHAR(E.FECHA_EVENTO, 'dd/mm/yyyy hh24:mi:ss') AS FECHA,
CMO.ID_CATALOGO_NACIONAL,
DE.CALLE,
DE.NUMERO,
CC.NOMBRE_COLONIA,
CM.NOMBRE_MUNICIPIO, 
DE.LATITUD,
DE.LONGITUD, 
TO_CHAR(IA.FECHA_ASIGNACION, 'dd/mm/yyyy hh24:mi:ss') AS FECHA_CANALIZACION, 
CI.NOMBRE_INSTITUCION,
(
SELECT DISTINCT HORA_DESPACHO
FROM 
(SELECT CASE 
	WHEN (( SELECT MIN(TO_CHAR(RA.FECHA_CREACION, 'dd/mm/yyyy hh24:mi:ss')) 
    FROM {calle}.RECURSO_ASIGNADO RA 
    LEFT JOIN {calle}.CAT_RECURSO CR ON CR.ID_RECURSO = RA.ID_RECURSO AND CR.UUID = RA.UUID  
    WHERE RA.ID_EVENTO =E.ID_EVENTO AND RA.ID_INST_ASIGNADA =IA.ID_INST_ASIGNADA AND RA.ID_TIPO_MOVIMIENTO =1) < 
    (TO_CHAR(IA.FECHA_CREACION, 'hh24:mi:ss')))  
THEN
(SELECT MAX(TO_CHAR(RA.FECHA_CREACION, 'dd/mm/yyyy hh24:mi:ss'))
					FROM {calle}.RECURSO_ASIGNADO RA
                    LEFT JOIN {calle}.CAT_RECURSO CR ON CR.ID_RECURSO = RA.ID_RECURSO AND CR.UUID = RA.UUID
                    WHERE RA.ID_EVENTO =E.ID_EVENTO AND RA.ID_INST_ASIGNADA =IA.ID_INST_ASIGNADA AND RA.ID_TIPO_MOVIMIENTO =1) 
 ELSE
 (SELECT MIN(TO_CHAR(RA.FECHA_CREACION, 'dd/mm/yyyy hh24:mi:ss'))
					FROM {calle}.RECURSO_ASIGNADO RA
                    LEFT JOIN {calle}.CAT_RECURSO CR ON CR.ID_RECURSO = RA.ID_RECURSO AND CR.UUID = RA.UUID
                    WHERE RA.ID_EVENTO =E.ID_EVENTO AND RA.ID_INST_ASIGNADA =IA.ID_INST_ASIGNADA AND RA.ID_TIPO_MOVIMIENTO =1)  
 END
 HORA_DESPACHO
 FROM {calle}.RECURSO_ASIGNADO RA
 LEFT JOIN {calle}.CAT_RECURSO CR ON CR.ID_RECURSO = RA.ID_RECURSO AND CR.UUID = RA.UUID
 WHERE RA.ID_EVENTO =E.ID_EVENTO AND RA.ID_INST_ASIGNADA =IA.ID_INST_ASIGNADA AND RA.ID_TIPO_MOVIMIENTO =1)) AS HORA_DESPACHO,
 (
SELECT DISTINCT HORA_DE_ARRIBO
FROM 
(SELECT CASE 
	WHEN (( SELECT MIN(TO_CHAR(RA.FECHA_CREACION, 'dd/mm/yyyy hh24:mi:ss')) 
    FROM {calle}.RECURSO_ASIGNADO RA 
    LEFT JOIN {calle}.CAT_RECURSO CR ON CR.ID_RECURSO = RA.ID_RECURSO AND CR.UUID = RA.UUID  
    WHERE RA.ID_EVENTO =E.ID_EVENTO AND RA.ID_INST_ASIGNADA =IA.ID_INST_ASIGNADA AND RA.ID_TIPO_MOVIMIENTO =2) < 
    (TO_CHAR(IA.FECHA_CREACION, 'hh24:mi:ss')))  
THEN
(SELECT MAX(TO_CHAR(RA.FECHA_CREACION, 'dd/mm/yyyy hh24:mi:ss'))
					FROM {calle}.RECURSO_ASIGNADO RA
                    LEFT JOIN {calle}.CAT_RECURSO CR ON CR.ID_RECURSO = RA.ID_RECURSO AND CR.UUID = RA.UUID
                    WHERE RA.ID_EVENTO =E.ID_EVENTO AND RA.ID_INST_ASIGNADA =IA.ID_INST_ASIGNADA AND RA.ID_TIPO_MOVIMIENTO =2) 
 ELSE
 (SELECT MIN(TO_CHAR(RA.FECHA_CREACION, 'dd/mm/yyyy hh24:mi:ss'))
					FROM {calle}.RECURSO_ASIGNADO RA
                    LEFT JOIN {calle}.CAT_RECURSO CR ON CR.ID_RECURSO = RA.ID_RECURSO AND CR.UUID = RA.UUID
                    WHERE RA.ID_EVENTO =E.ID_EVENTO AND RA.ID_INST_ASIGNADA =IA.ID_INST_ASIGNADA AND RA.ID_TIPO_MOVIMIENTO =2)  
 END
 HORA_DE_ARRIBO
 FROM {calle}.RECURSO_ASIGNADO RA
 LEFT JOIN {calle}.CAT_RECURSO CR ON CR.ID_RECURSO = RA.ID_RECURSO AND CR.UUID = RA.UUID
 WHERE RA.ID_EVENTO =E.ID_EVENTO AND RA.ID_INST_ASIGNADA =IA.ID_INST_ASIGNADA AND RA.ID_TIPO_MOVIMIENTO =2)) AS HORA_DE_ARRIBO,
 CS.NOMBRE_SEXO,
 PINV.EDAD,
 (
 SELECT LISTAGG(replace (COB.NOMBRE_OBJETO, chr (10), ' '), ';' ON OVERFLOW TRUNCATE) WITHIN GROUP (ORDER BY COB.NOMBRE_OBJETO) AS DROGA 
FROM {calle}.OBJETO_INVOLUCRADO OI
LEFT JOIN {calle}.CAT_OBJETO COB ON OI.ID_OBJETO = COB.ID_OBJETO
LEFT JOIN {calle}.CAT_CATEGORIA_OBJETO CCO ON COB.ID_CATEGORIA_OBJETO = CCO.ID_CATEGORIA_OBJETO 
WHERE OI.ID_EVENTO= E.ID_EVENTO AND CCO.ID_CATEGORIA_OBJETO=2
 ) AS DROGA,
 (
 SELECT LISTAGG(replace (COB.NOMBRE_OBJETO, chr (10), ' '), ';' ON OVERFLOW TRUNCATE) WITHIN GROUP (ORDER BY COB.NOMBRE_OBJETO) AS ARMA 
FROM {calle}.OBJETO_INVOLUCRADO OI
LEFT JOIN {calle}.CAT_OBJETO COB ON OI.ID_OBJETO = COB.ID_OBJETO
LEFT JOIN {calle}.CAT_CATEGORIA_OBJETO CCO ON COB.ID_CATEGORIA_OBJETO = CCO.ID_CATEGORIA_OBJETO 
WHERE OI.ID_EVENTO= E.ID_EVENTO AND CCO.ID_CATEGORIA_OBJETO=1
 ) AS ARMA,
 (
 SELECT TO_CHAR(LM.FECHA_CREACION, 'dd/mm/yyyy hh24:mi:ss') AS FECHA_COLGADO  FROM {calle}.LLAMADA_MOVIMIENTOS LM
LEFT JOIN {calle}.PREFOLIO P ON LM.ID_LLAMADA = P.CALLERID 
WHERE P.PREFOLIO =E.PREFOLIO AND LM.ID_TIPO_MOVIMIENTO =3 fetch first 1 row only
 ) AS FECHA_COLGADO,
 (
SELECT DISTINCT HORA_FIN_DESPACHO
FROM 
(SELECT CASE 
	WHEN (( SELECT MIN(TO_CHAR(RA.FECHA_CREACION, 'hh24:mi:ss')) 
    FROM {calle}.RECURSO_ASIGNADO RA 
    LEFT JOIN {calle}.CAT_RECURSO CR ON CR.ID_RECURSO = RA.ID_RECURSO AND CR.UUID = RA.UUID  
    WHERE RA.ID_EVENTO =E.ID_EVENTO AND RA.ID_INST_ASIGNADA =IA.ID_INST_ASIGNADA AND RA.ID_TIPO_MOVIMIENTO =2) > 
    (SELECT MIN(TO_CHAR(RA.FECHA_CREACION, 'hh24:mi:ss'))
    FROM {calle}.RECURSO_ASIGNADO RA 
    LEFT JOIN {calle}.CAT_RECURSO CR ON CR.ID_RECURSO = RA.ID_RECURSO AND CR.UUID = RA.UUID
    WHERE RA.ID_EVENTO =E.ID_EVENTO AND RA.ID_INST_ASIGNADA =IA.ID_INST_ASIGNADA AND RA.ID_TIPO_MOVIMIENTO =12) OR ( SELECT MIN(TO_CHAR(RA.FECHA_CREACION, 'hh24:mi:ss')) 
    FROM {calle}.RECURSO_ASIGNADO RA 
    LEFT JOIN {calle}.CAT_RECURSO CR ON CR.ID_RECURSO = RA.ID_RECURSO AND CR.UUID = RA.UUID  
    WHERE RA.ID_EVENTO =E.ID_EVENTO AND RA.ID_INST_ASIGNADA =IA.ID_INST_ASIGNADA AND RA.ID_TIPO_MOVIMIENTO =12) < 
    (TO_CHAR(IA.FECHA_CREACION, 'hh24:mi:ss')))  
THEN
(SELECT MAX(TO_CHAR(RA.FECHA_CREACION, 'hh24:mi:ss'))
					FROM {calle}.RECURSO_ASIGNADO RA
                    LEFT JOIN {calle}.CAT_RECURSO CR ON CR.ID_RECURSO = RA.ID_RECURSO AND CR.UUID = RA.UUID
                    WHERE RA.ID_EVENTO =E.ID_EVENTO AND RA.ID_INST_ASIGNADA =IA.ID_INST_ASIGNADA AND RA.ID_TIPO_MOVIMIENTO =12) 
 ELSE
 (SELECT MIN(TO_CHAR(RA.FECHA_CREACION, 'hh24:mi:ss'))
					FROM {calle}.RECURSO_ASIGNADO RA
                    LEFT JOIN {calle}.CAT_RECURSO CR ON CR.ID_RECURSO = RA.ID_RECURSO AND CR.UUID = RA.UUID
                    WHERE RA.ID_EVENTO =E.ID_EVENTO AND RA.ID_INST_ASIGNADA =IA.ID_INST_ASIGNADA AND RA.ID_TIPO_MOVIMIENTO =12)  
 END
 HORA_FIN_DESPACHO
 FROM {calle}.RECURSO_ASIGNADO RA
 LEFT JOIN {calle}.CAT_RECURSO CR ON CR.ID_RECURSO = RA.ID_RECURSO AND CR.UUID = RA.UUID
 WHERE RA.ID_EVENTO =E.ID_EVENTO AND RA.ID_INST_ASIGNADA =IA.ID_INST_ASIGNADA AND RA.ID_TIPO_MOVIMIENTO =12)) AS HORA_FIN_DESPACHO,
 NVL(CTC.NOMBRE_TIPO, '--') AS RESULTADO_DEPENDENCIA
FROM {calle}.EVENTO E 
LEFT JOIN {calle}.DIRECCION_EVENTO DE ON E.ID_EVENTO = DE.ID_EVENTO 
LEFT JOIN {calle}.CAT_MUNICIPIO CM ON DE.ID_MUNICIPIO = CM.ID_MUNICIPIO 
LEFT JOIN {calle}.CAT_ORIGEN CO ON E.ID_ORIGEN = CO.ID_ORIGEN 
LEFT JOIN {calle}.CAT_MOTIVO CMO ON E.ID_MOTIVO = CMO.ID_MOTIVO 
LEFT JOIN {calle}.CAT_COLONIA CC ON DE.ID_COLONIA =CC.ID_COLONIA 
LEFT JOIN {calle}.INSTITUCION_ASIGNADA IA ON E.ID_EVENTO = IA.ID_EVENTO 
LEFT JOIN {calle}.CAT_INSTITUCION CI ON IA.ID_INSTITUCION = CI.ID_INSTITUCION 
LEFT JOIN {calle}.PERSONA_INVOLUCRADA PINV ON E.ID_EVENTO = PINV.ID_EVENTO 
LEFT JOIN {calle}.CAT_SEXO CS ON PINV.SEXO = CS.ID_SEXO
LEFT JOIN {calle}.CAT_TIPO_CIERRE CTC ON IA.ID_TIPO_CIERRE = CTC.ID_TIPO_CIERRE
WHERE E.ID_ORIGEN NOT IN ('44','51') AND E.ID_MOTIVO IN (212,1272,30,1035,177,1230,152,153,1184,1185,129,130,1161,1162,1203)
AND E.FECHA_INICIO  >= to_date('" + yesterday + "', 'DD/MM/YYYY HH24:MI:SS') AND E.FECHA_INICIO <= to_date('" + today + "', 'DD/MM/YYYY HH24:MI:SS') AND E.UUID_ORIGEN='" + UUID_ORIGEN + "' ORDER BY E.FOLIO, CI.NOMBRE_INSTITUCION, CS.NOMBRE_SEXO";
                    OracleDataReader reader = command.ExecuteReader();
                    //RECORRIDO NORMAL
                    while (reader.Read())
                    {
                        folio= reader["FOLIO"].ToString();
                        DataRow workRow;//crear fila
                        workRow = tabRepor.NewRow();//agregarla a la tabla
                        workRow["ID_INTERNO"] = reader["ID_EVENTO"].ToString();
                        workRow["FOLIO_DEL_INCIDENTE"] = reader["FOLIO"].ToString();
                        workRow["ENTIDAD_FEDERATIVA"] = reader["ID_ESTADO"].ToString();
                        workRow["MUNICIPIO"] = reader["ID_MUNICIPIO"].ToString();
                        workRow["MODO_DE_RECEPCION"] = reader["NOMBRE_ORIGEN"].ToString();
                        workRow["FECHA_HORA_DE_RECEPCION"] = reader["FECHA"].ToString();
                        workRow["CODIGO_DEL_INCIDENTE"] = reader["ID_CATALOGO_NACIONAL"].ToString();
                        workRow["CONDICION_DE_LA_PERSONA"] = "";
                        workRow["CALLE"] = reader["CALLE"].ToString().Replace(",", "");
                        workRow["NUMERO_EXTERIOR"] = reader["NUMERO"].ToString().ToString().Replace(",", "");
                        workRow["COLONIA"] = reader["NOMBRE_COLONIA"].ToString().ToString().Replace(",", "");
                        workRow["CIUDAD_LOCALIDAD"] = reader["NOMBRE_MUNICIPIO"].ToString();
                        workRow["CODIGO_POSTAL"] = "";
                        workRow["LONGITUD"] = reader["LONGITUD"].ToString();
                        workRow["LATITUD"] = reader["LATITUD"].ToString();
                        workRow["FECHA_HORA_CANALIZACION"] = reader["FECHA_CANALIZACION"].ToString();
                        workRow["CORPORACION"] = reader["NOMBRE_INSTITUCION"].ToString();
                        workRow["FECHA_HORA_DESPACHO"] = reader["HORA_DESPACHO"].ToString();
                        workRow["FECHA_HORA_ARRIBO"] = reader["HORA_DE_ARRIBO"].ToString();
                        workRow["SEXO"] = reader["NOMBRE_SEXO"].ToString();
                        workRow["EDAD"] = reader["EDAD"].ToString();
                        workRow["DROGA"] = validarDroga(reader["DROGA"].ToString());
                        workRow["TIPO_DE_DROGA"] = reader["DROGA"].ToString();
                        workRow["ARMA"] = armasInv(reader["ARMA"].ToString());
                        workRow["FECHA_HORA_FIN_LLAMADA"] = reader["FECHA_COLGADO"].ToString();
                        workRow["FECHA_HORA_CIERRE"] = reader["HORA_FIN_DESPACHO"].ToString();
                        workRow["MOTIVO_CIERRE"] = reader["RESULTADO_DEPENDENCIA"].ToString();
                        //VALIDACIONES
                        tabRepor.Rows.Add(workRow);
                        Console.WriteLine("FOLIO GUARDADO: " + reader["FOLIO"].ToString());
                    }
                    reader.Close();//cerrar lector
                }
                catch (Exception ex)
                {
                    lg.LogException("ServicioDiarioCNI", "cargar911()", calle + " "+ "folio" + ex.Message);
                }
                finally
                {
                    //Close and Dispose OracleConnection object
                    conn.Close();
                    conn.Dispose();
                }
            }
            guardarCSV(tabRepor);
            //guardarExcel(tabRepor);
        }       
        //GUARDAR CSV GENERAL
        public void guardarCSV(DataTable ar)
        {
            try
            {
                DateTime thisDay = DateTime.Today.AddDays(-1);
                Console.WriteLine("GUARDANDO EN CSV...");
                //licencia de EPPLUS
                ExcelPackage.LicenseContext = LicenseContext.Commercial;
                //un dia anterior
                String filename = "Jalisco-" + thisDay.ToString("ddMMyyyy").Replace(":", "_") + ".csv";
                String mes = DateTime.Now.Date.AddDays(-1).ToString("MMMM");
                //string AppLocation = "";
                //AppLocation = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().CodeBase);
                //AppLocation = AppLocation.Replace("file:\\", "");
                //string location = AppLocation + "\\Archivos\\" + filename;
                string location = "\\\\C5-NT-HELPDESK\\DatosCNI\\" + filename;
                if (File.Exists(location))
                {
                    File.Delete(location);
                }
                FileInfo file = new FileInfo(location);//crear objeto FileInfo
                var config = new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
                {
                    Delimiter = "|",
                };
                using (var stream = File.Open(location, FileMode.Append))
                using (var writer = new StreamWriter(stream, Encoding.GetEncoding("windows-1254")))
                {
                    using (CsvWriter csv = new CsvWriter(writer, config))
                    {
                        // write datatable to csv c#
                        foreach (DataColumn column in ar.Columns)
                            csv.WriteField(column.ColumnName);
                        csv.NextRecord();
                        // convert datatable to csv c#
                        foreach (DataRow row in ar.Rows)
                        {
                            for (var i = 0; i < ar.Columns.Count; i++)
                                csv.WriteField(row[i]);
                            csv.NextRecord();//csvhelper datatable to csv
                        }
                    }               
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        //GUARDAR EXCEL 9-1-1
        public void guardarExcel(DataTable ar)
        {
            try
            {
                DateTime thisDay = DateTime.Today;
                Console.WriteLine("GUARDANDO EN EXCEL...");
                //licencia de EPPLUS
                ExcelPackage.LicenseContext = LicenseContext.Commercial;
                //un dia anterior
                String filename = "Jalisco-" + thisDay.ToString("ddMMyyyy").Replace(":", "_") + ".csv";
                String mes = DateTime.Now.Date.AddDays(-1).ToString("MMMM");
                //string AppLocation = "";
                //AppLocation = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().CodeBase);
                //AppLocation = AppLocation.Replace("file:\\", "");
                //string location = AppLocation + "\\Archivos\\" + filename;
                string location = @"C:\\ArchivosCNI\\" + filename;
                if (File.Exists(location))
                {
                    File.Delete(location);
                }
                FileInfo file = new FileInfo(location);//crear objeto FileInfo
                using (ExcelPackage pck = new ExcelPackage(file))//crear objeto EPPlus
                {
                    ExcelWorksheet ws = pck.Workbook.Worksheets.Add("DATOS");//añadir una hoja al xls
                                                                             //rango de celdas                                                                     
                    ws.Cells["A1"].LoadFromDataTable(ar, true);//cargar datos desde la tabla
                    ws.Column(1).AutoFit();
                    ws.Column(2).AutoFit();
                    ws.Column(3).AutoFit();
                    ws.Column(4).AutoFit();
                    ws.Column(5).AutoFit();
                    ws.Column(6).AutoFit();
                    ws.Column(7).AutoFit();
                    ws.Column(8).AutoFit();
                    ws.Column(9).AutoFit();
                    ws.Column(10).AutoFit();
                    ws.Column(11).AutoFit();
                    ws.Column(12).AutoFit();
                    ws.Column(13).AutoFit();
                    ws.Column(14).AutoFit();
                    ws.Column(15).AutoFit();
                    ws.Column(16).AutoFit();
                    ws.Column(17).AutoFit();
                    ws.Column(18).AutoFit();
                    ws.Column(19).AutoFit();
                    ws.Column(20).AutoFit();
                    ws.Column(21).AutoFit();
                    ws.Column(22).AutoFit();
                    ws.Column(23).AutoFit();
                    ws.Column(24).AutoFit();
                    ws.Column(25).AutoFit();
                    ws.Column(26).AutoFit();
                    ws.Column(27).AutoFit();
                    pck.SaveAs(file);//guardar nuevo archivo
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        //TABLA GENERAL
        public DataTable reportesTab()
        {
            DataTable reportes = new DataTable();
            //CREAR COLUMNAS
            reportes.Columns.Add("ID_INTERNO", typeof(string));
            reportes.Columns.Add("FOLIO_DEL_INCIDENTE", typeof(string));
            reportes.Columns.Add("ENTIDAD_FEDERATIVA", typeof(string));
            reportes.Columns.Add("MUNICIPIO", typeof(string));
            reportes.Columns.Add("MODO_DE_RECEPCION", typeof(string));
            reportes.Columns.Add("FECHA_HORA_DE_RECEPCION", typeof(string));
            reportes.Columns.Add("CODIGO_DEL_INCIDENTE", typeof(string));
            reportes.Columns.Add("CONDICION_DE_LA_PERSONA", typeof(string));
            reportes.Columns.Add("CALLE", typeof(string));
            reportes.Columns.Add("NUMERO_EXTERIOR", typeof(string));
            reportes.Columns.Add("COLONIA", typeof(string));
            reportes.Columns.Add("CIUDAD_LOCALIDAD", typeof(string));
            reportes.Columns.Add("CODIGO_POSTAL", typeof(string));
            reportes.Columns.Add("LONGITUD", typeof(string));
            reportes.Columns.Add("LATITUD", typeof(string));
            reportes.Columns.Add("FECHA_HORA_CANALIZACION", typeof(string));
            reportes.Columns.Add("CORPORACION", typeof(string));
            reportes.Columns.Add("FECHA_HORA_DESPACHO", typeof(string));
            reportes.Columns.Add("FECHA_HORA_ARRIBO", typeof(string));
            reportes.Columns.Add("SEXO", typeof(string));
            reportes.Columns.Add("EDAD", typeof(string));
            reportes.Columns.Add("DROGA", typeof(string));
            reportes.Columns.Add("TIPO_DE_DROGA", typeof(string));
            reportes.Columns.Add("ARMA", typeof(string));
            reportes.Columns.Add("FECHA_HORA_FIN_LLAMADA", typeof(string));
            reportes.Columns.Add("FECHA_HORA_CIERRE", typeof(string));
            reportes.Columns.Add("MOTIVO_CIERRE", typeof(string));
            return reportes;
        }
        //validar si hay drogas involucradas
        public string validarDroga(string DROGA)
        {
            string result = "NO";
            try
            {
                if (!DROGA.Equals(""))
                {
                    result = "SÍ";
                }
            }
            catch (Exception ex)
            {
                result="NO";
            }
            return result;
        }
        //obtener la hoja del servidor
        public string ipServer(String calle)
        {
            String Server = "";
            switch (calle)
            {
                case "AC14REG01":
                    Server = "192.168.13.231";
                    break;
                case "AC14REG02":
                    Server = "192.168.6.231";
                    break;
                case "AC14REG03":
                    Server = "192.168.7.231";
                    break;
                case "AC14REG04":
                    Server = "192.168.9.231";
                    break;
                case "AC14REG05":
                    Server = "192.168.11.231";
                    break;
                case "AC14REG06":
                    Server = "192.168.5.231";
                    break;
                case "AC14REG07":
                    Server = "192.168.12.231";
                    break;
                case "AC14REG08":
                    Server = "192.168.14.231";
                    break;
                case "AC14REG09":
                    Server = "10.23.171.5";
                    break;
                case "AC14REG10":
                    Server = "000.000.000.000";
                    break;
                case "AC14REG11":
                    Server = "192.168.8.231";
                    break;
                case "AC14REG12":
                    Server = "172.16.0.100";
                    break;
                default:
                    break;
            }
            return Server;
        }
        //REGIONES SIDEEM
        public string regJALISCO(String calle)
        {
            String Server = "";
            switch (calle)
            {
                case "AC14REG01":
                    Server = "NORTE";
                    break;
                case "AC14REG02":
                    Server = "ALTOS NORTE";
                    break;
                case "AC14REG03":
                    Server = "ALTOS SUR";
                    break;
                case "AC14REG04":
                    Server = "CIENEGA";
                    break;
                case "AC14REG05":
                    Server = "SURESTE";
                    break;
                case "AC14REG06":
                    Server = "SUR";
                    break;
                case "AC14REG07":
                    Server = "SIERRA DE AMULA";
                    break;
                case "AC14REG08":
                    Server = "COSTA SUR";
                    break;
                case "AC14REG09":
                    Server = "COSTA NORTE";
                    break;
                case "AC14REG10":
                    Server = "SIERRA OCCIDENTAL";
                    break;
                case "AC14REG11":
                    Server = "VALLES";
                    break;
                case "AC14REG12":
                    Server = "CENTRO";
                    break;
                default:
                    break;
            }
            return Server;
        }
        //UUID_ORIGEN
        public string GET_UUID_ORIGEN(String calle)
        {
            String Server = "";
            switch (calle)
            {
                case "AC14REG01":
                    Server = "201";
                    break;
                case "AC14REG02":
                    Server = "202";
                    break;
                case "AC14REG03":
                    Server = "203";
                    break;
                case "AC14REG04":
                    Server = "204";
                    break;
                case "AC14REG05":
                    Server = "205";
                    break;
                case "AC14REG06":
                    Server = "206";
                    break;
                case "AC14REG07":
                    Server = "207";
                    break;
                case "AC14REG08":
                    Server = "208";
                    break;
                case "AC14REG09":
                    Server = "209";
                    break;
                case "AC14REG10":
                    Server = "210";
                    break;
                case "AC14REG11":
                    Server = "211";
                    break;
                case "AC14REG12":
                    Server = "212";
                    break;
                default:
                    break;
            }
            return Server;
        }
        //ARMAS INVOLUCRADAS
        public string armasInv(string arma)
        {
            string result = "";
            if (arma.Equals(""))
            {
                result = "1";
            }
            else if (arma.Equals("NO ESPECIFICADO")) {
                result = "1";
            }
            else
            {
                result = "3";
            }
            return result;
        }
        #endregion
        #region PREVENTEL
        //CLASE PARA CONVERTIR COORDENADAS
        UtmToLatLonConverter converter = new UtmToLatLonConverter();
        //OBTENER INFORMIX 089
        public void cargar089()
        {
            String yesterday = DateTime.Now.AddDays(-1).ToString("MM/dd/yyyy");
            //String yesterday = "09/30/2024";
            DataTable tabDenun = denunciasTab();//instanciar tabla reportes
            IDataReader reader = null;//lector de datos
            String denuncia = "";
            String municipio = "";
            String municipio_geo = "";
            try
            {
                Open("DSN=preventel;");
                string sesion_cmd = @"select dp.contador_serv,
dp.id_user,
dp.id_geo,
cm.descripcion as municipio,
cl.descripcion as colonia,
dp.calle_hechos,
dp.cruce1_hechos,
dp.cruce2_hechos,
dp.num_ext_hechos,
dp.fecha,
dp.hora,
dp.cve_receptor,
dp.numero_detenidos,
dp.guia_roji,
dp.fuente,
ch.descripcion as horario_delito,
ca.descripcion as actitud,
cd.descripcion as delito,
dp.otros_delitos,
dp.otras_drogas, 
dp.observ_servicio,
dp.id_voz,
dp.caracteristicas_he,
lv.descripcion as lugar_venta,
me.medio
from informix.d_preventel dp 
left join informix.c_municipios cm on dp.municipio_hechos = cm.cve_municipio
left join informix.c_horarios ch on dp.cve_horario =ch.cve_horario
left join informix.c_actitudes ca on dp.cve_actitud= ca.cve_actitud
left join informix.c_delitos cd on dp.cve_delito = cd.cve_delito
left join informix.c_colonias cl on dp.colonia_hechos = cl.cve_colonia
left join informix.c_lugar_venta lv on dp.cve_lugar=lv.cve_lugar
left join informix.c_medios me on dp.medio=me.cve_medio
where fecha = '"+yesterday+"';";
                reader = ExecuteReader(CommandType.Text, sesion_cmd.ToString());//ejecutar lectura
                while (reader.Read())//mientras existan registros
                {
                    denuncia = reader["contador_serv"].ToString();
                    municipio= reader["municipio"].ToString();
                    DataRow workRow;//crear fila
                    workRow = tabDenun.NewRow();//agregarla a la tabla
                    workRow["denuncia"] = reader["contador_serv"].ToString();
                    workRow["actitud"] = reader["actitud"].ToString();
                    workRow["droga"] = drogas(reader["contador_serv"].ToString());
                    workRow["delito"] = reader["delito"].ToString().Replace(",", ";");
                    workRow["otros_delitos"] = reader["otros_delitos"].ToString().Replace(",",";");
                    workRow["otras_drogas"] = reader["otras_drogas"].ToString().ToString().Replace(",", ";");
                    workRow["municipio"] = reader["municipio"].ToString();
                    workRow["colonia"] = reader["colonia"].ToString();
                    workRow["calle_hechos"] = reader["calle_hechos"].ToString();
                    workRow["cruce1_hechos"] = reader["cruce1_hechos"].ToString();
                    workRow["cruce2_hechos"] = reader["cruce2_hechos"].ToString();
                    workRow["num_ext_hechos"] = reader["num_ext_hechos"].ToString();
                    workRow["fecha_año_mes"] = reader["fecha"].ToString();
                    workRow["hora"] = reader["hora"].ToString();
                    workRow["detenidos"] = reader["numero_detenidos"].ToString();
                    workRow["horarios_hechos"] = reader["horario_delito"].ToString();
                    workRow["cve_receptor"] = reader["cve_receptor"].ToString();
                    workRow["guia_roji"] = reader["guia_roji"].ToString();
                    workRow["lugar_venta"] = reader["lugar_venta"].ToString();
                    workRow["correo_voz"] = reader["id_voz"].ToString();
                    workRow["correo_web"] = reader["fuente"].ToString();
                    workRow["medio"] = reader["medio"].ToString();
                    workRow["id_geo"] = reader["id_geo"].ToString();
                    //DATOS GEOMÁTICA
                    if (!reader["id_geo"].ToString().Equals("0"))
                    {
                        EntidadGeomatica oEg = getLocationGEO(reader["id_geo"].ToString());
                        workRow["Municipio_GEO"] = oEg.municipio;
                        workRow["Colonia_GEO"] = oEg.colonia;
                        workRow["Zona_GEO"] = oEg.zona;
                        workRow["Localidad_GEO"] = oEg.localidad;
                        workRow["Calle_GEO"] = oEg.calle;
                        workRow["Cruce1_GEO"] = oEg.cruce;
                        workRow["Latitud"] = oEg.latitud;
                        workRow["Longitud"] = oEg.longitud;
                        municipio_geo = oEg.municipio;
                    }
                    workRow["Presuntos_Responsables"] = presuntos_resp(reader["contador_serv"].ToString());
                    workRow["Vehiculos_Involucrados"] = vehiculos_inv(reader["contador_serv"].ToString());
                    workRow["Dependencia_Turnada"] = dependencia_turn(reader["contador_serv"].ToString());
                    workRow["Observaciones_hechos"] = Regex.Replace(reader["caracteristicas_he"].ToString(), @"\t|\n|\r|,", "");
                    workRow["Hechos"] = Regex.Replace(reader["observ_servicio"].ToString(), @"\t|\n|\r|,", "");
                    //VALIDACIONES
                    municipio = validarNull(municipio);
                    municipio_geo = validarNull(municipio_geo);
                    if(municipio.Equals("TLAJOMULCO DE ZÚÑIGA")|| municipio.Equals("TLAJOMULCO DE ZUÑIGA") || municipio_geo.Equals("TLAJOMULCO DE ZÚÑIGA") || municipio_geo.Equals("TLAJOMULCO DE ZUÑIGA")) { 
                    tabDenun.Rows.Add(workRow);
                    }
                    municipio_geo = "";
                    Console.WriteLine("DENUNCIA GUARDADA: " + reader["contador_serv"].ToString());
                }
                reader.Close();//cerrar lector de lectura de datos
            }
            catch (Exception ex)
            {
                lg.LogException("ServicioDiarioCNI", "cargar089()", denuncia + " " + ex.Message);
            }
            finally
            {
                Close();
            }
            guardarCSV089(tabDenun);
        }
        //OBTENER INFORMIX 089
        public void cargar089FULL()
        {
            String yesterday = DateTime.Now.AddDays(-1).ToString("MM/dd/yyyy");
            //String yesterday = "09/30/2024";
            DataTable tabDenun = denunciasTabFULL();//instanciar tabla reportes
            IDataReader reader = null;//lector de datos
            String denuncia = "";
            String municipio = "";
            String TOTAL = "";
            try
            {
                Open("DSN=preventel;");
                string stm_count = @"select count(contador_serv) from informix.d_preventel where fecha='" + yesterday + "';";
                TOTAL = ExecuteScalar(CommandType.Text, stm_count);
                string sesion_cmd = @"select dp.contador_serv,
dp.id_user,
dp.id_geo,
cm.descripcion as municipio,
cl.descripcion as colonia,
dp.calle_hechos,
dp.cruce1_hechos,
dp.cruce2_hechos,
dp.num_ext_hechos,
dp.fecha,
dp.hora,
dp.cve_receptor,
dp.numero_detenidos,
dp.guia_roji,
dp.fuente,
ch.descripcion as horario_delito,
ca.descripcion as actitud,
cd.descripcion as delito,
dp.otros_delitos,
dp.otras_drogas, 
dp.observ_servicio,
dp.id_voz,
dp.caracteristicas_he,
lv.descripcion as lugar_venta,
me.medio
from informix.d_preventel dp 
left join informix.c_municipios cm on dp.municipio_hechos = cm.cve_municipio
left join informix.c_horarios ch on dp.cve_horario =ch.cve_horario
left join informix.c_actitudes ca on dp.cve_actitud= ca.cve_actitud
left join informix.c_delitos cd on dp.cve_delito = cd.cve_delito
left join informix.c_colonias cl on dp.colonia_hechos = cl.cve_colonia
left join informix.c_lugar_venta lv on dp.cve_lugar=lv.cve_lugar
left join informix.c_medios me on dp.medio=me.cve_medio
where fecha = '" + yesterday + "';";
                reader = ExecuteReader(CommandType.Text, sesion_cmd.ToString());//ejecutar lectura
                while (reader.Read())//mientras existan registros
                {
                    EntidadGeomatica oEg = new EntidadGeomatica();
                    List<String> lF = GlobalVariables.getDate(reader["fecha"].ToString());
                    denuncia = reader["contador_serv"].ToString();
                    municipio = reader["municipio"].ToString();
                    DataRow workRow;//crear fila
                    workRow = tabDenun.NewRow();//agregarla a la tabla                                               
                    //DATOS GEOMÁTICA
                    if (!reader["id_geo"].ToString().Equals("0"))
                    {
                        oEg = getLocationGEO(reader["id_geo"].ToString());
                    }
                    workRow["MUNICIPIO"] = GlobalVariables.validarDato(oEg.municipio, reader["municipio"].ToString());
                    workRow["COLONIA"] = GlobalVariables.validarDato(oEg.colonia, reader["colonia"].ToString());
                    workRow["CALLE"] = GlobalVariables.validarDato(oEg.calle, reader["calle_hechos"].ToString());
                    workRow["CRUCE_1"] = GlobalVariables.validarDato(oEg.cruce, reader["cruce1_hechos"].ToString());
                    //workRow["CRUCE_2"] = GlobalVariables.getCruce2(reader["cruce2_hechos"].ToString());
                    workRow["CRUCE_2"] = reader["cruce2_hechos"].ToString();
                    workRow["LATITUD"] = GlobalVariables.validNull(Convert.ToDouble(oEg.latitud));
                    workRow["LONGITUD"] = GlobalVariables.validNull(Convert.ToDouble(oEg.longitud));
                    workRow["AÑO"] = lF[0];
                    workRow["MES"] = lF[1];
                    workRow["TD"] = GlobalVariables.getDelito( reader["delito"].ToString().Replace(",", ";"), reader["otros_delitos"].ToString().Replace(",", ";"));
                    workRow["2"] = "";
                    workRow["TIPO_DE_DENUNCIA"] = GlobalVariables.getTipo(reader["fuente"].ToString().Replace(",", ";"));
                    workRow["denuncia"] = reader["contador_serv"].ToString();
                    workRow["actitud"] = reader["actitud"].ToString();
                    workRow["delito"] = reader["delito"].ToString().Replace(",", ";");
                    workRow["droga"] = drogas(reader["contador_serv"].ToString());
                    workRow["otros_delitos"] = reader["otros_delitos"].ToString().Replace(",", ";");
                    workRow["otras_drogas"] = reader["otras_drogas"].ToString().ToString().Replace(",", ";");
                    workRow["municipio"] = reader["municipio"].ToString();
                    workRow["colonia"] = reader["colonia"].ToString();
                    workRow["calle_hechos"] = reader["calle_hechos"].ToString();
                    workRow["cruce1_hechos"] = reader["cruce1_hechos"].ToString();
                    workRow["cruce2_hechos"] = reader["cruce2_hechos"].ToString();
                    workRow["num_ext_hechos"] = reader["num_ext_hechos"].ToString();
                    workRow["fecha_año_mes"] = GlobalVariables.getDateI( reader["fecha"].ToString());
                    workRow["hora"] = GlobalVariables.getDateH(reader["hora"].ToString());           
                    workRow["detenidos"] = reader["numero_detenidos"].ToString();
                    workRow["horarios_hechos"] = reader["horario_delito"].ToString();
                    workRow["cve_receptor"] = reader["cve_receptor"].ToString();
                    workRow["guia_roji"] = reader["guia_roji"].ToString();
                    workRow["lugar_venta"] = reader["lugar_venta"].ToString();
                    workRow["correo_voz"] = reader["id_voz"].ToString();
                    workRow["correo_web"] = reader["fuente"].ToString();
                    workRow["medio"] = reader["medio"].ToString();
                    workRow["id_geo"] = reader["id_geo"].ToString();
                    workRow["Municipio_GEO"] = oEg.municipio;
                    workRow["Colonia_GEO"] = oEg.colonia;
                    workRow["Zona_GEO"] = oEg.zona;
                    workRow["Localidad_GEO"] = oEg.localidad;
                    workRow["Calle_GEO"] = oEg.calle;
                    workRow["Cruce1_GEO"] = oEg.cruce;
                    workRow["Presuntos_Responsables"] = presuntos_resp(reader["contador_serv"].ToString());
                    workRow["Vehiculos_Involucrados"] = vehiculos_inv(reader["contador_serv"].ToString());
                    workRow["Dependencia_Turnada"] = dependencia_turn(reader["contador_serv"].ToString());
                    //workRow["Observaciones_hechos"] = Regex.Replace(reader["caracteristicas_he"].ToString(), @"\t|\n|\r|,", "");
                    workRow["Hechos"] = Regex.Replace(reader["observ_servicio"].ToString(), @"\t|\n|\r|,", "");
                    //VALIDACIONES
                    if (GlobalVariables.validNull(Convert.ToDouble(oEg.latitud)) == 0 && GlobalVariables.validarDato(oEg.calle, reader["calle_hechos"].ToString()).Equals("N.D."))
                    {
                        EntidadPreventel.d_preventel oEp = getCoordenadas(GlobalVariables.validarDato(oEg.municipio, reader["municipio"].ToString()), GlobalVariables.validarDato(oEg.colonia, reader["colonia"].ToString()));
                        workRow["LATITUD"] = GlobalVariables.validNull(Convert.ToDouble(oEp.latitud));
                        workRow["LONGITUD"] = GlobalVariables.validNull(Convert.ToDouble(oEp.longitud));
                    }
                    tabDenun.Rows.Add(workRow);
                    Console.WriteLine("DENUNCIA GUARDADA: " + reader["contador_serv"].ToString());
                }
                reader.Close();//cerrar lector de lectura de datos
            }
            catch (Exception ex)
            {
                lg.LogException("ServicioDiarioCNI", "cargar089FULL()", denuncia + " " + ex.Message);
            }
            finally
            {
                Close();
            }
            guardarExcel089FULL(tabDenun, TOTAL);
        }
        //DROGAS
        public string drogas(string contador_serv)
        {
            string result = "";
            try
            {
                IDataReader reader = null;//lector de datos
                //Open();
                string sesion_cmd = @"select cm.descripcion 
from informix.d_preventel dp 
left join informix.d_modalidades dm on dp.contador_serv = dm.contador_serv
left join informix.c_delitos cd on dm.cve_delito=cd.cve_delito
left join informix.c_modalidades cm on dm.cve_modalidad = cm.cve_modalidad
where dm.contador_serv='" + contador_serv + "';";
                reader = ExecuteReaderHelper(CommandType.Text, sesion_cmd.ToString());//ejecutar lectura
                while (reader.Read())//mientras existan registros
                {
                    result += reader["descripcion"].ToString()+";";
                };
                reader.Close();
                }
            catch (Exception ex)
            {
                result = "";
            }
            if (!result.Equals("")) { 
                result = result.Remove(result.Length - 1);
                result = Regex.Replace(result, @"\t|\n|\r|,", "");
            }
            return result;
        }
        //PRESUNTOS RESPONSABLES
        public string presuntos_resp(string contador_serv)
        {
            string result = "";
            try
            {
                IDataReader reader = null;//lector de datos
                //Open();
                string sesion_cmd = @"select pr.contador_serv,
pr.nombre,
pr.a_paterno,
pr.a_materno,
pr.alias,
pr.estatura,
pr.edad,
pr.sexo,
cp.descripcion as complexion,
ct.descripcion as tez,
pr.senias_part
from informix.d_presuntos_resp pr
left join informix.c_complexion cp on pr.cve_complexion=cp.cve_complexion
left join informix.c_tez ct on pr.cve_tez=ct.cve_tez
where pr.contador_serv='" + contador_serv + "';";
                reader = ExecuteReaderHelper(CommandType.Text, sesion_cmd.ToString());//ejecutar lectura
                while (reader.Read())//mientras existan registros
                {
                    result += "Nombre: "+reader["nombre"].ToString()+" "+reader["a_paterno"].ToString()+" "+reader["a_materno"].ToString() +" Alias: "+ reader["alias"].ToString() 
                        + " Estatura: " + reader["estatura"].ToString() + " Edad: " + reader["edad"].ToString() + " Sexo: " + reader["sexo"].ToString() + " Complexión: " + reader["complexion"].ToString() 
                        + " Tez: " + reader["tez"].ToString() + " Señas particulares: " + reader["senias_part"].ToString() + ";";
                };
                reader.Close();
            }
            catch (Exception ex)
            {
                result = "";
            }
            if (!result.Equals(""))
            {
                result = result.Remove(result.Length - 1);
                result = Regex.Replace(result, @"\t|\n|\r|,", "");
            }
            return result;
        }
        //VEHICULOS INVOLUCRADOS
        public string vehiculos_inv(string contador_serv)
        {
            string result = "";
            try
            {
                IDataReader reader = null;//lector de datos
                //Open();
                string sesion_cmd = @"select dv.contador_serv,
dv.placas,
dv.marca,
dv.tipo,
dv.modelo,
dv.color,
ct.descripcion,
dv.observaciones
from informix.d_vehiculos dv
left join informix.c_tripulantes ct on dv.cve_tripulante= ct.cve_tripulante
where dv.contador_serv='" + contador_serv + "';";
                reader = ExecuteReaderHelper(CommandType.Text, sesion_cmd.ToString());//ejecutar lectura
                while (reader.Read())//mientras existan registros
                {
                    result += "Placas: " + reader["placas"].ToString() + " Marca: " + reader["marca"].ToString() + " Tipo: " + reader["tipo"].ToString() + " Modelo: " + reader["modelo"].ToString() 
                        + " Color: " + reader["color"].ToString() + " Descripción: " + reader["descripcion"].ToString() + " Observaciones: " + reader["observaciones"].ToString() + ";";
                };
                reader.Close();
            }
            catch (Exception ex)
            {
                result = "";
            }
            if (!result.Equals(""))
            {
                result = result.Remove(result.Length - 1);
                result = Regex.Replace(result, @"\t|\n|\r|,", "");
            }
            return result;
        }
        //DEPENDENCIAS TURNADAS
        public string dependencia_turn(string contador_serv)
        {
            string result = "";
            try
            {
                IDataReader reader = null;//lector de datos
                //Open();
                string sesion_cmd = @"select dt.contador_serv,
dt.fecha_trunado,
cd.descripcion as dependencia,
dt.oficio_turnado,
dt.respuesta,
dt.oficio_respuesta,
cdt.descripcion as dependencia_responde,
dt.fecha_resp,
dt.n_detenidos,
dt.observaciones,
dt.fecha_hora
from informix.d_turnados dt
left join informix.c_dependencia cd on dt.cve_dep_trunado=cd.cve_dependencia 
left join informix.c_dependencia cdt on dt.cve_dep_responde=cdt.cve_dependencia 
where dt.contador_serv='" + contador_serv + "';";
                reader = ExecuteReaderHelper(CommandType.Text, sesion_cmd.ToString());//ejecutar lectura
                while (reader.Read())//mientras existan registros
                {
                    result += "Fecha turnado: " + reader["fecha_hora"].ToString() + " Dependencia: " + reader["dependencia"].ToString() + " Oficio: " + reader["oficio_turnado"].ToString() + " Respuesta: " + reader["respuesta"].ToString()
                        + " Oficio de respuesta: " + reader["oficio_respuesta"].ToString() + " Dependencia que responde: " + reader["dependencia_responde"].ToString() + " Fecha de respuesta: " + reader["fecha_resp"].ToString() + " Detenidos: " + reader["n_detenidos"].ToString()
                        + " Observaciones: " + reader["observaciones"].ToString() +";";
                };
                reader.Close();
            }
            catch (Exception ex)
            {
                result = "";
            }
            if (!result.Equals(""))
            {
                result = result.Remove(result.Length - 1);
                result = Regex.Replace(result, @"\t|\n|\r|,", "");
            }
            return result;
        }
        //DATOS GEOMATICA
        public EntidadGeomatica getLocationGEO(string contador_serv)
        {
            //geomática
            String connectionString = "Server=172.16.1.41;Port=5432;Database=postgres;User Id=postgres;Password=admin;";
            String statement = @"select dc.id_geo,
cm.descripcion as municipio,
cc.descripcion as colonia,
dc.calle,
dc.cruce,
cz.descripcion as zona,
cl.descripcion as localidad,
dc.x as latitud,
dc.y as longitud
from d_cruces dc 
left join c_colonias cc on dc.id_colonia =cc.id_colonia 
left join c_municipios cm on cc.id_municipio = cm.id_municipio and cm.id_estado ='14'
left join c_zonas cz on cc.id_zona =cz.id_zona
left join c_localidad cl on dc.id_localidad = cl.id_localidad
where id_geo ='" + contador_serv + "'";
            NpgsqlConnection connection = new NpgsqlConnection(connectionString);

            EntidadGeomatica oEg = new EntidadGeomatica();
            try
            {
                connection.Open();
                NpgsqlCommand cmd = new NpgsqlCommand(statement, connection);

                NpgsqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    oEg.id_geo = Convert.ToInt32(reader["id_geo"]);
                    oEg.municipio = reader["municipio"].ToString();
                    oEg.colonia = reader["colonia"].ToString();
                    oEg.calle = reader["calle"].ToString();
                    oEg.cruce = reader["cruce"].ToString();
                    oEg.zona = reader["zona"].ToString();
                    oEg.localidad = reader["localidad"].ToString();
                    oEg.latitud = reader["latitud"].ToString();
                    oEg.longitud = reader["longitud"].ToString();
                }
                string location = converter.ConvertTolatlngString(Convert.ToDouble(oEg.latitud), Convert.ToDouble(oEg.longitud));
                string[] words = location.Split(',');
                oEg.latitud = words[0];
                oEg.longitud = words[1];
            }
            catch (Exception ex)
            {
                oEg.latitud = "0";
            }
            finally
            {
                connection.Close();
            }
            return oEg;
        }
        //MYSQL
        public EntidadPreventel.d_preventel getCoordenadas(string municipio, string colonia)
        {
            string result = "";
            EntidadPreventel.d_preventel oEp = new EntidadPreventel.d_preventel();
            string oradb = @"server=172.16.1.42; database=dae_eventos; User id=izyalyth; password=Alvarez777;SSL Mode=None;";
            string stm = "select LATITUD, LONGITUD from catalogo_coloniasd where MUNICIPIO='"+municipio+"' and COLONIA='"+colonia+"' and CALLE='N.D.' limit 1;";
            var con = new MySqlConnection(oradb);
            try
            {
                con.Open();
                var cmd = new MySqlCommand(stm);
                cmd.Connection = con;
                MySqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    oEp.latitud = rdr["LATITUD"].ToString();
                    oEp.longitud = rdr["LONGITUD"].ToString();
                    
                }
                rdr.Close();
            }
            catch (Exception ex)
            {

                lg.LogException("ServicioDiarioCNI", "getCoordenadas()" , ex.Message);
            }
            finally
            {
                con.Close();
            }
            return oEp;
        }
        //GUARDAR CSV 089
        public void guardarCSV089(DataTable ar)
        {
            try
            {
                DateTime thisDay = DateTime.Today.AddDays(-1);
                Console.WriteLine("GUARDANDO EN CSV...");
                //licencia de EPPLUS
                ExcelPackage.LicenseContext = LicenseContext.Commercial;
                //un dia anterior
                String filename = "Jalisco089-" + thisDay.ToString("ddMMyyyy").Replace(":", "_") + ".csv";
                String mes = DateTime.Now.Date.AddDays(-1).ToString("MMMM");
                //string AppLocation = "";
                //AppLocation = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().CodeBase);
                //AppLocation = AppLocation.Replace("file:\\", "");
                //string location = AppLocation + "\\Archivos\\" + filename;
                string location = "\\\\C5-NT-HELPDESK\\DatosCNI\\" + filename;
                if (File.Exists(location))
                {
                    File.Delete(location);
                }
                FileInfo file = new FileInfo(location);//crear objeto FileInfo
                var config = new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
                {
                    Delimiter = "|",
                };
                using (var stream = File.Open(location, FileMode.Append))
                using (var writer = new StreamWriter(stream, Encoding.GetEncoding("windows-1254")))
                {
                    using (CsvWriter csv = new CsvWriter(writer, config))
                    {
                        // write datatable to csv c#
                        foreach (DataColumn column in ar.Columns)
                            csv.WriteField(column.ColumnName);
                        csv.NextRecord();
                        // convert datatable to csv c#
                        foreach (DataRow row in ar.Rows)
                        {
                            for (var i = 0; i < ar.Columns.Count; i++)
                                csv.WriteField(row[i]);
                            csv.NextRecord();//csvhelper datatable to csv
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        //GUARDAR EXCEL 089
        public void guardarExcel089(DataTable ar)
        {
            try
            {
                DateTime thisDay = DateTime.Today;
                Console.WriteLine("GUARDANDO EN EXCEL...");
                //licencia de EPPLUS
                ExcelPackage.LicenseContext = LicenseContext.Commercial;
                //un dia anterior
                String filename = "Jalisco089-" + thisDay.ToString("ddMMyyyy").Replace(":", "_") + ".csv";
                String mes = DateTime.Now.Date.AddDays(-1).ToString("MMMM");
                //string AppLocation = "";
                //AppLocation = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().CodeBase);
                //AppLocation = AppLocation.Replace("file:\\", "");
                //string location = AppLocation + "\\Archivos\\" + filename;
                string location = @"C:\\ArchivosCNI\\" + filename;
                if (File.Exists(location))
                {
                    File.Delete(location);
                }
                FileInfo file = new FileInfo(location);//crear objeto FileInfo
                using (ExcelPackage pck = new ExcelPackage(file))//crear objeto EPPlus
                {
                    ExcelWorksheet ws = pck.Workbook.Worksheets.Add("DATOS");//añadir una hoja al xls
                                                                             //rango de celdas                                                                     
                    ws.Cells["A1"].LoadFromDataTable(ar, true);//cargar datos desde la tabla
                    ws.Column(1).AutoFit();
                    ws.Column(2).AutoFit();
                    ws.Column(3).AutoFit();
                    ws.Column(4).AutoFit();
                    ws.Column(5).AutoFit();
                    ws.Column(6).AutoFit();
                    ws.Column(7).AutoFit();
                    ws.Column(8).AutoFit();
                    ws.Column(9).AutoFit();
                    ws.Column(10).AutoFit();
                    ws.Column(11).AutoFit();
                    ws.Column(12).AutoFit();
                    ws.Column(13).AutoFit();
                    ws.Column(14).AutoFit();
                    ws.Column(15).AutoFit();
                    ws.Column(16).AutoFit();
                    ws.Column(17).AutoFit();
                    ws.Column(18).AutoFit();
                    ws.Column(19).AutoFit();
                    ws.Column(20).AutoFit();
                    ws.Column(21).AutoFit();
                    ws.Column(22).AutoFit();
                    ws.Column(23).AutoFit();
                    ws.Column(24).AutoFit();
                    ws.Column(25).AutoFit();
                    ws.Column(26).AutoFit();
                    ws.Column(27).AutoFit();
                    ws.Column(28).AutoFit();
                    ws.Column(29).AutoFit();
                    ws.Column(30).AutoFit();
                    ws.Column(31).AutoFit();
                    ws.Column(32).AutoFit();
                    ws.Column(33).AutoFit();
                    ws.Column(34).AutoFit();
                    pck.SaveAs(file);//guardar nuevo archivo
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        //GUARDAR EXCEL 089
        public void guardarExcel089FULL(DataTable ar, string total)
        {
            try
            {
                DateTime thisDay = DateTime.Now.Date.AddDays(-1);
                Console.WriteLine("GUARDANDO EN EXCEL...");
                //licencia de EPPLUS
                ExcelPackage.LicenseContext = LicenseContext.Commercial;
                //un dia anterior
                String filename = "Jalisco089FULL-" + thisDay.ToString("ddMMyyyy").Replace(":", "_") + ".xlsx";
                String mes = DateTime.Now.Date.AddDays(-1).ToString("MMMM");
                //string AppLocation = "";
                //AppLocation = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().CodeBase);
                //AppLocation = AppLocation.Replace("file:\\", "");
                //string location = AppLocation + "\\Archivos\\" + filename;
                string location = @"C:\\089Diario\\089\\" + filename;
                if (File.Exists(location))
                {
                    File.Delete(location);
                }
                FileInfo file = new FileInfo(location);//crear objeto FileInfo
                using (ExcelPackage pck = new ExcelPackage(file))//crear objeto EPPlus
                {
                    ExcelWorksheet ws = pck.Workbook.Worksheets.Add("DATOS");//añadir una hoja al xls
                                                                             //rango de celdas                                                                     
                    ws.Cells["A1"].LoadFromDataTable(ar, true);//cargar datos desde la tabla
                    ws.Column(1).AutoFit();
                    ws.Column(2).AutoFit();
                    ws.Column(3).AutoFit();
                    ws.Column(4).AutoFit();
                    ws.Column(5).AutoFit();
                    ws.Column(6).AutoFit();
                    ws.Column(7).AutoFit();
                    ws.Column(8).AutoFit();
                    ws.Column(9).AutoFit();
                    ws.Column(10).AutoFit();
                    ws.Column(11).AutoFit();
                    ws.Column(12).AutoFit();
                    ws.Column(13).AutoFit();
                    ws.Column(14).AutoFit();
                    ws.Column(15).AutoFit();
                    ws.Column(16).AutoFit();
                    ws.Column(17).AutoFit();
                    ws.Column(18).AutoFit();
                    ws.Column(19).AutoFit();
                    ws.Column(20).AutoFit();
                    ws.Column(21).AutoFit();
                    ws.Column(22).AutoFit();
                    ws.Column(23).AutoFit();
                    ws.Column(24).AutoFit();
                    ws.Column(25).AutoFit();
                    ws.Column(25).Style.Numberformat.Format = "dd/MM/yyyy";//ajustar en base al texto
                    ws.Column(26).AutoFit();
                    ws.Column(26).Style.Numberformat.Format = "dd/MM/yyyy HH:mm:ss";//ajustar en base al texto
                    ws.Column(27).AutoFit();
                    ws.Column(28).AutoFit();
                    ws.Column(29).AutoFit();
                    ws.Column(30).AutoFit();
                    ws.Column(31).AutoFit();
                    ws.Column(32).AutoFit();
                    ws.Column(33).AutoFit();
                    ws.Column(34).AutoFit();
                    ws.Column(35).AutoFit();
                    ws.Column(36).AutoFit();
                    ws.Column(37).AutoFit();
                    ws.Column(38).AutoFit();
                    ws.Column(39).AutoFit();
                    ws.Column(40).AutoFit();
                    ws.Column(41).AutoFit();
                    //ws.Column(42).AutoFit();
                    //ws.Column(43).AutoFit();
                    //ws.Column(44).AutoFit();
                    //ws.Column(45).AutoFit();
                    ExcelWorksheet ws1 = pck.Workbook.Worksheets.Add("TOTAL");//añadir una hoja al xls                                                                   
                    ws1.Cells[1, 1].Value = "TOTAL";
                    ws1.Cells[1, 2].Value = total;
                    ws1.Cells["A1"].Style.Font.Bold = true;
                    ws1.Column(1).AutoFit();//ajustar en base al texto
                    ws1.Column(2).AutoFit();
                    pck.SaveAs(file);//guardar nuevo archivo
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        //TABLA GENERAL
        public DataTable denunciasTab()
        {
            DataTable reportes = new DataTable();
            //CREAR COLUMNAS
            reportes.Columns.Add("denuncia", typeof(string));
            reportes.Columns.Add("actitud", typeof(string));
            reportes.Columns.Add("droga", typeof(string));
            reportes.Columns.Add("delito", typeof(string));
            reportes.Columns.Add("otros_delitos", typeof(string));
            reportes.Columns.Add("otras_drogas", typeof(string));
            reportes.Columns.Add("municipio", typeof(string));
            reportes.Columns.Add("colonia", typeof(string));
            reportes.Columns.Add("calle_hechos", typeof(string));
            reportes.Columns.Add("cruce1_hechos", typeof(string));
            reportes.Columns.Add("cruce2_hechos", typeof(string));
            reportes.Columns.Add("num_ext_hechos", typeof(string));
            reportes.Columns.Add("fecha_año_mes", typeof(string));
            reportes.Columns.Add("hora", typeof(string));
            reportes.Columns.Add("detenidos", typeof(string));
            reportes.Columns.Add("horarios_hechos", typeof(string));
            reportes.Columns.Add("cve_receptor", typeof(string));
            reportes.Columns.Add("guia_roji", typeof(string));
            reportes.Columns.Add("lugar_venta", typeof(string));
            reportes.Columns.Add("correo_voz", typeof(string));
            reportes.Columns.Add("correo_web", typeof(string));
            reportes.Columns.Add("medio", typeof(string));
            reportes.Columns.Add("id_geo", typeof(string));
            reportes.Columns.Add("Municipio_GEO", typeof(string));
            reportes.Columns.Add("Colonia_GEO", typeof(string));
            reportes.Columns.Add("Zona_GEO", typeof(string));
            reportes.Columns.Add("Localidad_GEO", typeof(string));
            reportes.Columns.Add("Calle_GEO", typeof(string));
            reportes.Columns.Add("Cruce1_GEO", typeof(string));
            reportes.Columns.Add("Latitud", typeof(string));
            reportes.Columns.Add("Longitud", typeof(string));
            reportes.Columns.Add("Presuntos_Responsables", typeof(string));
            reportes.Columns.Add("Vehiculos_Involucrados", typeof(string));
            reportes.Columns.Add("Dependencia_Turnada", typeof(string));
            reportes.Columns.Add("Observaciones_hechos", typeof(string));
            reportes.Columns.Add("Hechos", typeof(string));
            return reportes;
        }

        //TABLA GENERAL
        public DataTable denunciasTabFULL()
        {
            DataTable reportes = new DataTable();
            //CREAR COLUMNAS
            reportes.Columns.Add("MUNICIPIO", typeof(string));
            reportes.Columns.Add("COLONIA", typeof(string));
            reportes.Columns.Add("CALLE", typeof(string));
            reportes.Columns.Add("CRUCE_1", typeof(string));
            reportes.Columns.Add("CRUCE_2", typeof(string));
            reportes.Columns.Add("LATITUD", typeof(double));
            reportes.Columns.Add("LONGITUD", typeof(double));
            reportes.Columns.Add("AÑO", typeof(int));
            reportes.Columns.Add("MES", typeof(string));
            reportes.Columns.Add("TD", typeof(string));
            reportes.Columns.Add("2", typeof(string));
            reportes.Columns.Add("TIPO_DE_DENUNCIA", typeof(string));
            reportes.Columns.Add("denuncia", typeof(int));
            reportes.Columns.Add("actitud", typeof(string));
            reportes.Columns.Add("delito", typeof(string));
            reportes.Columns.Add("droga", typeof(string));
            reportes.Columns.Add("otros_delitos", typeof(string));
            reportes.Columns.Add("otras_drogas", typeof(string));
            reportes.Columns.Add("municipio", typeof(string));
            reportes.Columns.Add("colonia", typeof(string));
            reportes.Columns.Add("calle_hechos", typeof(string));
            reportes.Columns.Add("cruce1_hechos", typeof(string));
            reportes.Columns.Add("cruce2_hechos", typeof(string));
            reportes.Columns.Add("num_ext_hechos", typeof(string));
            reportes.Columns.Add("fecha_año_mes", typeof(DateTime));
            reportes.Columns.Add("hora", typeof(string));
            reportes.Columns.Add("detenidos", typeof(string));
            reportes.Columns.Add("horarios_hechos", typeof(string));
            reportes.Columns.Add("cve_receptor", typeof(string));
            reportes.Columns.Add("guia_roji", typeof(string));
            reportes.Columns.Add("lugar_venta", typeof(string));
            reportes.Columns.Add("correo_voz", typeof(string));
            reportes.Columns.Add("correo_web", typeof(string));
            reportes.Columns.Add("medio", typeof(string));
            reportes.Columns.Add("id_geo", typeof(string));
            reportes.Columns.Add("Municipio_GEO", typeof(string));
            reportes.Columns.Add("Colonia_GEO", typeof(string));
            reportes.Columns.Add("Zona_GEO", typeof(string));
            reportes.Columns.Add("Localidad_GEO", typeof(string));
            reportes.Columns.Add("Calle_GEO", typeof(string));
            reportes.Columns.Add("Cruce1_GEO", typeof(string));
            reportes.Columns.Add("Presuntos_Responsables", typeof(string));
            reportes.Columns.Add("Vehiculos_Involucrados", typeof(string));
            reportes.Columns.Add("Dependencia_Turnada", typeof(string));
            reportes.Columns.Add("Hechos", typeof(string));
            return reportes;
        }
        //cambiar null
        public string validarNull(string value)
        {
            string result = "";
            if (value != null)
            {
                result = value;
            }
            return result;
        }
        #endregion
        #region SIDEEM
        //OBTENER INFORMIX SIDEEM
        public void cargarSIDEEM()
        {
            String yesterday = DateTime.Now.AddDays(-1).ToString("MM/dd/yyyy");
            String today = DateTime.Now.ToString("MM/dd/yyyy");
            //String yesterday = "12/31/2022";
            DataTable tabRepor = reportesTab();//instanciar tabla reportes
            IDataReader reader = null;//lector de datos
            String id = "";
            String DSN="";
            for (int i = 0; i < GlobalVariables.regiones_dsns.Count; i++)
            {
                DSN = GlobalVariables.regiones_dsns[i];//región a procesar
                try
                {
                    Open(DSN);
                    string sesion_cmd = @"select r.id, r.municipio, r.origen, TO_CHAR(r.fecha,'%d/%m/%Y') as fecha, r.hora, em.codigo,em.subcodigo,r.calle,r.direccion, r.numeroext,r.colonia,r.localidad,r.xmo,r.ymo, 
rtur.horaregistro as hora_canaliza, tur.descripcio as dependencia, rtur.horadespa, rtur.horallegad, r.horacolgado, rtur.horafin as hora_cierre,
rtur.codatencion, rtur.codresultado, rtur.coddespacho, rtur.codcierre
from registro r
left join remergen em on r.id=em.id
left join rturnar rtur on r.id=rtur.id
left join turnos tur on rtur.turnar=tur.codigo and rtur.depend=tur.dependenci
where r.id >='220701' and r.id < '220826' and em.codigo in('044','047','092','10316','30446','30447','30603','30605','10209','30406','30407','30429','30430','30906') order by id;";
                    reader = ExecuteReader(CommandType.Text, sesion_cmd.ToString());//ejecutar lectura
                    while (reader.Read())//mientras existan registros
                    {
                        //código de municipio
                        Dictionary<string, string> dicMun = dicMunicipio();
                        String municipio = dicMun.TryGetValue(reader["municipio"].ToString(), out municipio) ? municipio : "000";
                        String motivo_cierre = motivoCierre(reader["dependencia"].ToString(), reader["codatencion"].ToString(), reader["coddespacho"].ToString(), reader["codresultado"].ToString(), reader["codcierre"].ToString());
                        id = reader["id"].ToString();
                        DataRow workRow;//crear fila
                        workRow = tabRepor.NewRow();//agregarla a la tabla
                        workRow["ID_INTERNO"] = reader["id"].ToString();
                        workRow["FOLIO_DEL_INCIDENTE"] = reader["id"].ToString();
                        workRow["ENTIDAD_FEDERATIVA"] = "14";
                        workRow["MUNICIPIO"] = municipio;
                        workRow["MODO_DE_RECEPCION"] = reader["origen"].ToString().Replace("\"","").Trim();
                        workRow["FECHA_HORA_DE_RECEPCION"] = reader["fecha"].ToString()+" "+ reader["hora"].ToString();
                        workRow["CODIGO_DEL_INCIDENTE"] = reader["codigo"].ToString();
                        workRow["CONDICION_DE_LA_PERSONA"] = "";
                        workRow["CALLE"] = direccion(reader["calle"].ToString().Replace(",", ""), Regex.Replace(reader["direccion"].ToString(), @"\t|\n|\r|,", ""));
                        workRow["NUMERO_EXTERIOR"] = reader["numeroext"].ToString().ToString().Replace(",", "");
                        workRow["COLONIA"] = reader["colonia"].ToString().ToString().Replace(",", "");
                        workRow["CIUDAD_LOCALIDAD"] = reader["localidad"].ToString();
                        workRow["CODIGO_POSTAL"] = "";
                        workRow["LONGITUD"] = reader["xmo"].ToString();
                        workRow["LATITUD"] = reader["ymo"].ToString();
                        workRow["FECHA_HORA_CANALIZACION"] = reader["fecha"].ToString() + " " + reader["hora_canaliza"].ToString();
                        workRow["CORPORACION"] = reader["dependencia"].ToString();
                        workRow["FECHA_HORA_DESPACHO"] = reader["fecha"].ToString() + " " + reader["horadespa"].ToString();
                        workRow["FECHA_HORA_ARRIBO"] = reader["fecha"].ToString() + " " + reader["horallegad"].ToString();
                        workRow["SEXO"] = "";
                        workRow["EDAD"] = "";
                        workRow["DROGA"] = "";
                        workRow["TIPO_DE_DROGA"] = "";
                        workRow["ARMA"] = "";
                        workRow["FECHA_HORA_FIN_LLAMADA"] = reader["fecha"].ToString() + " " + reader["horacolgado"].ToString();
                        workRow["FECHA_HORA_CIERRE"] = reader["fecha"].ToString() + " " + reader["hora_cierre"].ToString();
                        workRow["MOTIVO_CIERRE"] = motivo_cierre;
                        //VALIDACIONES
                        if(equivalencias(reader["codigo"].ToString(), reader["subcodigo"].ToString()))
                        tabRepor.Rows.Add(workRow);
                        Console.WriteLine("REPORTE GUARDADO: " + reader["id"].ToString()+" "+DSN);
                    }
                    reader.Close();//cerrar lector de lectura de datos
                }
                catch (Exception ex)
                {
                    lg.LogException("ServicioDiarioCNI", "cargarSIDEEM()", id + " "+DSN +" "+ ex.Message);
                }
                finally
                {
                    Close();
                }
            }//end for
            guardarCSVSIDEEM(tabRepor);
        }
        //REGLAS DE NEGOCIO CÓDIGOS DE CIERRE SIDEEM
        public string motivoCierre(string dependencia, string codatencion, string coddespacho, string codresultado, string codcierre)
        {
            string result = "SIN DATO";
            try
            {
                //VALIDAR CÓDIGOS CODCIERRE
                if (codatencion.Equals("1") && codresultado.Equals("1") && codcierre.Equals("0"))
                {
                    result = "Positivo";
                }
                if (codatencion.Equals("1") && codresultado.Equals("1") && codcierre.Equals("1"))
                {
                    result = "Positivo diferente";
                }
                if (codatencion.Equals("1") && codresultado.Equals("1") && codcierre.Equals("2"))
                {
                    result = "Sin novedad";
                }
                if (codatencion.Equals("1") && codresultado.Equals("1") && codcierre.Equals("3"))
                {
                    result = "Reporte falso";
                }
                //VALIDAR CÓDIGOS CODDESPACHO
                if (codatencion.Equals("2") && coddespacho.Equals("0"))
                {
                    result = "Atiende otra base";
                }
                if (codatencion.Equals("2") && coddespacho.Equals("1"))
                {
                    result = "Operativo seguridad";
                }
                if (codatencion.Equals("2") && coddespacho.Equals("2"))
                {
                    result = "Orientación y/o canalización";
                }
                if (codatencion.Equals("2") && coddespacho.Equals("3"))
                {
                    result = "Servicio controlado";
                }
                if (codatencion.Equals("2") && coddespacho.Equals("4"))
                {
                    result = "Servicio repetido";
                }
                if (codatencion.Equals("2") && coddespacho.Equals("5"))
                {
                    result = "Falta de unidades";
                }
                //DESPACHOS REMOTOS
                if (GlobalVariables.RemotosL.Contains(dependencia))
                {
                    if (codresultado.Equals("1"))
                    {
                        result = "Se acudió y se verificó que el servicio fue positivo.";
                    }
                    if (codresultado.Equals("2"))
                    {
                        result = "Se acudió y se verificó la existencia de un incidente pero diferente al reportado.";
                    }
                    if (codresultado.Equals("3"))
                    {
                        result = "Se acudió y no se pudo verificar la existencia del incidente (sin novedad).";
                    }
                    if (codresultado.Equals("4"))
                    {
                        result = "Se acudió y se verificó que se trató de un servicio falso.";
                    }
                    if (codresultado.Equals("5"))
                    {
                        result = "No se acudió porque atiende otra corporación.";
                    }
                    if (codresultado.Equals("6"))
                    {
                        result = "No se acudió por tratarse de un servicio repetido ya atendido.";
                    }
                    if (codresultado.Equals("7"))
                    {
                        result = "No se acudió porque se le dieron pasos a seguir al usuario vía telefónica.";
                    }
                    if (codresultado.Equals("8"))
                    {
                        result = "No se acudió por tratarse de un servicio extemporáneo.";
                    }
                    if (codresultado.Equals("9"))
                    {
                        result = "No se acudió por tratarse de un operativo controlado.";
                    }
                }
            }
            catch (Exception ex)
            {
                result="SIN DATO";
            }
            return result;
        }
        //VALIDAR DIRECCION
        public string direccion(string calle, string direccion)
        {
            string result = calle;
            try
            {
                if (calle.Equals(""))
                {
                    result = direccion;
                }
            }
            catch (Exception ex)
            {

                result="";
            }
            return result;
        }
        //EQUIVALENCIAS
        public bool equivalencias(string codigo, string subcodigo)
        {
            bool result = true;
            try
            {
                if (codigo.Equals("10316") && subcodigo.Equals("ZV2"))
                {
                    result = false;
                }
                if (codigo.Equals("30446") && subcodigo.Equals("ZV2"))
                {
                    result = false;
                }
                if (codigo.Equals("30605") && subcodigo.Equals("ZV2"))
                {
                    result = false;
                }
                if (codigo.Equals("30429") && subcodigo.Equals(""))
                {
                    result = false;
                }
                if (codigo.Equals("30430") && subcodigo.Equals(""))
                {
                    result = false;
                }
            }
            catch (Exception ex)
            {
                result = false;
            }
            return result;
        }
        //GUARDAR CSV GENERAL
        public void guardarCSVSIDEEM(DataTable ar)
        {
            try
            {
                DateTime thisDay = DateTime.Today.AddDays(-1);
                Console.WriteLine("GUARDANDO EN CSV...");
                //licencia de EPPLUS
                ExcelPackage.LicenseContext = LicenseContext.Commercial;
                //un dia anterior
                String filename = "JaliscoSIDEEM-" + thisDay.ToString("ddMMyyyy").Replace(":", "_") + ".csv";
                String mes = DateTime.Now.Date.AddDays(-1).ToString("MMMM");
                //string AppLocation = "";
                //AppLocation = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().CodeBase);
                //AppLocation = AppLocation.Replace("file:\\", "");
                //string location = AppLocation + "\\Archivos\\" + filename;
                string location = @"C:\\ArchivosCNI\\" + filename;
                if (File.Exists(location))
                {
                    File.Delete(location);
                }
                FileInfo file = new FileInfo(location);//crear objeto FileInfo
                var config = new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
                {
                    Delimiter = "|",
                };
                using (var stream = File.Open(location, FileMode.Append))
                using (var writer = new StreamWriter(stream, Encoding.GetEncoding("windows-1254")))
                {
                    using (CsvWriter csv = new CsvWriter(writer, config))
                    {
                        // write datatable to csv c#
                        foreach (DataColumn column in ar.Columns)
                            csv.WriteField(column.ColumnName);
                        csv.NextRecord();
                        // convert datatable to csv c#
                        foreach (DataRow row in ar.Rows)
                        {
                            for (var i = 0; i < ar.Columns.Count; i++)
                                csv.WriteField(row[i]);
                            csv.NextRecord();//csvhelper datatable to csv
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        //obtener el municipio por el nombre
        public Dictionary<String, String> dicMunicipio()
        {
            var codigos = new Dictionary<String, String>();
            codigos.Add("NO PROPORCIONA", "0");
            codigos.Add("FUERA DE JALISCO", "0");
            codigos.Add("ACATIC", "1");
            codigos.Add("ACATLÁN DE JUÁREZ", "2");
            codigos.Add("AHUALULCO DE MERCADO", "3");
            codigos.Add("AMACUECA", "4");
            codigos.Add("AMATITÁN", "5");
            codigos.Add("AMECA", "6");
            codigos.Add("SAN JUANITO DE ESCOBEDO", "7");
            codigos.Add("ARANDAS", "8");
            codigos.Add("EL ARENAL", "9");
            codigos.Add("ATEMAJAC DE BRIZUELA", "10");
            codigos.Add("ATENGO", "11");
            codigos.Add("ATENGUILLO", "12");
            codigos.Add("ATOTONILCO EL ALTO", "13");
            codigos.Add("ATOYAC", "14");
            codigos.Add("AUTLÁN DE NAVARRO", "15");
            codigos.Add("AYOTLÁN", "16");
            codigos.Add("AYUTLA", "17");
            codigos.Add("LA BARCA", "18");
            codigos.Add("BOLAÑOS", "19");
            codigos.Add("CABO CORRIENTES", "20");
            codigos.Add("CASIMIRO CASTILLO", "21");
            codigos.Add("CIHUATLÁN", "22");
            codigos.Add("ZAPOTLÁN EL GRANDE", "23");
            codigos.Add("COCULA", "24");
            codigos.Add("COLOTLÁN", "25");
            codigos.Add("CONCEPCIÓN DE BUENOS AIRES", "26");
            codigos.Add("CUAUTITLÁN DE GARCÍA BARRAGÁN", "27");
            codigos.Add("CUAUTLA", "28");
            codigos.Add("CUQUÍO", "29");
            codigos.Add("CHAPALA", "30");
            codigos.Add("CHIMALTITÁN", "31");
            codigos.Add("CHIQUILISTLÁN", "32");
            codigos.Add("DEGOLLADO", "33");
            codigos.Add("EJUTLA", "34");
            codigos.Add("ENCARNACIÓN DE DÍAZ", "35");
            codigos.Add("ETZATLÁN", "36");
            codigos.Add("EL GRULLO", "37");
            codigos.Add("GUACHINANGO", "38");
            codigos.Add("GUADALAJARA", "39");
            codigos.Add("HOSTOTIPAQUILLO", "40");
            codigos.Add("HUEJÚCAR", "41");
            codigos.Add("HUEJUQUILLA EL ALTO", "42");
            codigos.Add("LA HUERTA", "43");
            codigos.Add("IXTLAHUACÁN DE LOS MEMBRILLOS", "44");
            codigos.Add("IXTLAHUACÁN DEL RÍO", "45");
            codigos.Add("JALOSTOTITLÁN", "46");
            codigos.Add("JAMAY", "47");
            codigos.Add("JESÚS MARÍA", "48");
            codigos.Add("JILOTLÁN DE LOS DOLORES", "49");
            codigos.Add("JOCOTEPEC", "50");
            codigos.Add("JUANACATLÁN", "51");
            codigos.Add("JUCHITLÁN", "52");
            codigos.Add("LAGOS DE MORENO", "53");
            codigos.Add("EL LIMÓN", "54");
            codigos.Add("MAGDALENA", "55");
            codigos.Add("SANTA MARÍA DEL ORO", "56");
            codigos.Add("LA MANZANILLA DE LA PAZ", "57");
            codigos.Add("MASCOTA", "58");
            codigos.Add("MAZAMITLA", "59");
            codigos.Add("MEXTICACÁN", "60");
            codigos.Add("MEZQUITIC", "61");
            codigos.Add("MIXTLÁN", "62");
            codigos.Add("OCOTLÁN", "63");
            codigos.Add("OJUELOS DE JALISCO", "64");
            codigos.Add("PIHUAMO", "65");
            codigos.Add("PONCITLÁN", "66");
            codigos.Add("PUERTO VALLARTA", "67");
            codigos.Add("VILLA PURIFICACIÓN", "68");
            codigos.Add("QUITUPAN", "69");
            codigos.Add("EL SALTO", "70");
            codigos.Add("SAN CRISTÓBAL DE LA BARRANCA", "71");
            codigos.Add("SAN DIEGO DE ALEJANDRÍA", "72");
            codigos.Add("SAN JUAN DE LOS LAGOS", "73");
            codigos.Add("SAN JULIÁN", "74");
            codigos.Add("SAN MARCOS", "75");
            codigos.Add("SAN MARTÍN DE BOLAÑOS", "76");
            codigos.Add("SAN MARTÍN HIDALGO", "77");
            codigos.Add("SAN MIGUEL EL ALTO", "78");
            codigos.Add("GÓMEZ FARÍAS", "79");
            codigos.Add("SAN SEBASTIÁN DEL OESTE", "80");
            codigos.Add("SANTA MARÍA DE LOS ÁNGELES", "81");
            codigos.Add("SAYULA", "82");
            codigos.Add("TALA", "83");
            codigos.Add("TALPA DE ALLENDE", "84");
            codigos.Add("TAMAZULA DE GORDIANO", "85");
            codigos.Add("TAPALPA", "86");
            codigos.Add("TECALITLÁN", "87");
            codigos.Add("TECOLOTLÁN", "88");
            codigos.Add("TECHALUTA DE MONTENEGRO", "89");
            codigos.Add("TENAMAXTLÁN", "90");
            codigos.Add("TEOCALTICHE", "91");
            codigos.Add("TEOCUITATLÁN DE CORONA", "92");
            codigos.Add("TEPATITLÁN DE MORELOS", "93");
            codigos.Add("TEQUILA", "94");
            codigos.Add("TEUCHITLÁN", "95");
            codigos.Add("TIZAPÁN EL ALTO", "96");
            codigos.Add("TLAJOMULCO DE ZÚÑIGA", "97");
            codigos.Add("TLAQUEPAQUE", "98");
            codigos.Add("SAN PEDRO TLAQUEPAQUE", "98");
            codigos.Add("TOLIMÁN", "99");
            codigos.Add("TOMATLÁN", "100");
            codigos.Add("TONALÁ", "101");
            codigos.Add("TONAYA", "102");
            codigos.Add("TONILA", "103");
            codigos.Add("TOTATICHE", "104");
            codigos.Add("TOTOTLÁN", "105");
            codigos.Add("TUXCACUESCO", "106");
            codigos.Add("TUXCUECA", "107");
            codigos.Add("TUXPAN", "108");
            codigos.Add("UNIÓN DE SAN ANTONIO", "109");
            codigos.Add("UNIÓN DE TULA", "110");
            codigos.Add("VALLE DE GUADALUPE", "111");
            codigos.Add("VALLE DE JUÁREZ", "112");
            codigos.Add("SAN GABRIEL", "113");
            codigos.Add("VILLA CORONA", "114");
            codigos.Add("VILLA GUERRERO", "115");
            codigos.Add("VILLA HIDALGO", "116");
            codigos.Add("CAÑADAS DE OBREGÓN", "117");
            codigos.Add("YAHUALICA DE GONZÁLEZ GALLO", "118");
            codigos.Add("ZACOALCO DE TORRES", "119");
            codigos.Add("ZAPOPAN", "120");
            codigos.Add("ZAPOTILTIC", "121");
            codigos.Add("ZAPOTITLÁN DE VADILLO", "122");
            codigos.Add("ZAPOTLÁN DEL REY", "123");
            codigos.Add("ZAPOTLANEJO", "124");
            codigos.Add("SAN IGNACIO CERRO GORDO", "125");

            return codigos;
        }
        //REGIONES PROMAD
        public string regSIDEEM(String dsn)
        {
            String Server = "";
            switch (dsn)
            {
                case "201":
                    Server = "NORTE";
                    break;
                case "202":
                    Server = "ALTOS NORTE";
                    break;
                case "203":
                    Server = "ALTOS SUR";
                    break;
                case "204":
                    Server = "CIENEGA";
                    break;
                case "205":
                    Server = "SURESTE";
                    break;
                case "206":
                    Server = "SUR";
                    break;
                case "207":
                    Server = "SIERRA DE AMULA";
                    break;
                case "208":
                    Server = "COSTA SUR";
                    break;
                case "209":
                    Server = "COSTA NORTE";
                    break;
                case "210":
                    Server = "SIERRA OCCIDENTAL";
                    break;
                case "211":
                    Server = "VALLES";
                    break;
                case "212":
                    Server = "CENTRO";
                    break;
                default:
                    break;
            }
            return Server;
        }
        #endregion
    }
}
