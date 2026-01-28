using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicioDiarioCNI
{
    class GlobalVariables
    {
        //REGIONES ALERTA CLOUD
        public static string[] Regiones = {
        "AC14REG01",//3
        "AC14REG02",//5
        "AC14REG03",//1
        "AC14REG04",//10
        "AC14REG05",//6
        "AC14REG06",//2
        "AC14REG07",//4
        "AC14REG08",//11
        "AC14REG09",//8
        //"AC14REG10",//7
        "AC14REG11",//9
        "AC14REG12",//12
        };
        //REGIONES DINÁMICA
        public static List<string> RegionesD = new List<string>(Regiones);
        //DSN SIDEEM
        public static string[] regiones_dsn = {
        "DSN=bcp_sde_r1",
        "DSN=bcp_sde_r2",
        "DSN=bcp_sde_r3",
        "DSN=bcp_sde_r4",
        "DSN=bcp_sde_r5",
        "DSN=bcp_sde_r6",
        "DSN=bcp_sde_r7",
        "DSN=bcp_sde_r8",
        "DSN=bcp_sde_r9",
        "DSN=bcp_sde_r10",
        "DSN=bcp_sde_r11",
        "DSN=bcp_sde_r12",//12
        };
        //DSN
        public static List<string> regiones_dsns = new List<string>(regiones_dsn);
        //DESPACHOS REMOTOS
        public static string[] Remotos = {
        "GUADREMOTO",//GDL
        "ZAPREMOTO",//ZAP
        "SISTEMA SSP",//ESTADO
        "C5 ZAPOPAN",//CITYMIND
        "C5 FISCALIA",//CITYMIND
        "C5 TZUÑIGA",//CITYMIND
        "C5 GUADALAJARA",//CITYMIND
        "C5 TLAQUEPAQUE",//CITYMIND
        "C5 EL SALTO",//CITYMIND
        "C5 TONALA",//CITYMIND
        "C5 JUANACATLAN",//CITYMIND
        "C5 ZAPOTLANEJO",//CITYMIND
        };
        public static List<string> RemotosL = new List<string>(Remotos);
        //VALIDACIONES
        public static string validarDato(string munic_geo, string munic_man)
        {
            string result = "";
            if (munic_geo==null)
            {
                result = munic_man;
            }
            else
            {
                result = munic_geo;
            }
            return result;
        }
        //separar fecha
        public static List<String> getDate(String Value)
        {
            List<String> lista = new List<String>();
            try
            {
                DateTime fecha = Convert.ToDateTime(Value);
                lista.Add(fecha.Year.ToString());
                lista.Add(fecha.ToString("MMMM", CultureInfo.CreateSpecificCulture("es")));
                lista.Add(fecha.ToString("dddd", CultureInfo.CreateSpecificCulture("es")));
            }
            catch (Exception ex)
            {
                lista.Add("Error");
                lista.Add("Error");
                lista.Add("Error");
            }
            return lista;//retornar resultado
        }
        //separar fecha
        public static string getDateI(String Value)
        {
            String result = "";
            try
            {
                DateTime fecha = Convert.ToDateTime(Value);
                result = fecha.ToString("dd/MM/yyyy");
            }
            catch (Exception ex)
            {
                result = "ERROR";
            }
            return result;//retornar resultado
        }
        //separar HORA
        public static string getDateH(String Value)
        {
            String result = "";
            try
            {
                DateTime fecha = Convert.ToDateTime(Value);
                result = fecha.ToString();
            }
            catch (Exception ex)
            {
                result = "ERROR";
            }
            return result;//retornar resultado
        }
        //obtener delito
        public static string getDelito(string delito, string otro_delito)
        {
            string result = "";
            if (delito.Equals("OTROS"))
            {
                result = otro_delito;
            }
            else
            {
                result = delito;
            }
            return result;
        }
        //OBTENER TIPO DE DENUNCIA
        public static string getTipo(string valor)
        {
            string result = "";
            if (valor.Equals("089@C5JALI"))
            {
                result = "CORREO";
            }
            else
            {
                result = "TELEFONO";
            }
            return result;
        }
        //validar nulos
        public static double validNull(double value)
        {
            double result = 0;
            if (value != 0)
            {
                result = value;
            }
            return result;
        }
        //obtener delito
        public static string getCruce2(string cruce_2)
        {
            string result = "";
            if (cruce_2.Equals(""))
            {
                result = "0";
            }
            else
            {
                result = cruce_2;
            }
            return result;
        }
    }
}
