using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicioDiarioCNI
{
    class Log
    {
        //guardar cambios
        public void LogException(string strFilename, string strFunctionName, string strContent)
        {
            StreamWriter writer = null;
            StringBuilder strBuilder = null;
            string dir = "C:\\ArchivosCNI\\";
            //checar si el archivo existe
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);//crear directorio de cuentas
            }
            string path = Path.Combine(dir, strFilename + ".log");
            strBuilder = new StringBuilder("Log : ");
            strBuilder.Append(strFunctionName + " | ");
            strBuilder.Append(strContent + " " + DateTime.Now);
            writer = new StreamWriter(path, true);
            writer.WriteLine(strBuilder);//cerrar linea
            writer.Close();//cerrar writer
        }
    }
}
