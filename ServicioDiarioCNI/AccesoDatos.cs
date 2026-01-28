using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Odbc;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicioDiarioCNI
{
    class AccesoDatos
    {
        #region Variables y propiedades
        private string cadena = string.Empty;
        //propiedades de conexión
        public OdbcConnection oConnection { get; set; }
        public OdbcCommand oCommand { get; set; }
        public OdbcCommand oCommandh { get; set; }
        public IDataReader Lector { get; set; }
        public object ConfigurationManager { get; private set; }
        #endregion
        public AccesoDatos()
        {
            cadena = "DSN=preventel;";//DSN de la aplicación
            //cadena = "Server=NombreServidor;Database=NombreBD;User Id=usuario;password=contraseña";
            oConnection = new OdbcConnection();
            oConnection.ConnectionTimeout = 80;
            oCommand = new OdbcCommand();
            oCommandh = new OdbcCommand();
        }
        public void Open(string dsn)
        {
            if (oConnection.State == ConnectionState.Open)
            {
                return;//si el estado es abierto no hacer nada
            }
            oConnection.ConnectionString = dsn;//agregar el valor cadena
            try
            {
                oConnection.Open();//abrir conexión
            }
            catch
            {
                throw;//error el a atención 
            }
        }
        public void Close()
        {
            if (oConnection.State == ConnectionState.Closed)
            {
                return;//no hacer nada
            }
            oConnection.Close();//cerrar conexion
        }
        //metodo para select 
        public IDataReader ExecuteReader(CommandType tipoComando, String consulta)
        {
            Lector = null;
            oCommand.Connection = oConnection;
            oCommand.CommandType = tipoComando;
            oCommand.CommandText = consulta;
            try
            {
                Lector = oCommand.ExecuteReader();//ejecutar comando
            }
            catch
            {
                throw;//error de lectura
            }
            return Lector;
        }//metodo para select alternativo
        public IDataReader ExecuteReaderHelper(CommandType tipoComando, String consulta)
        {
            Lector = null;
            oCommandh.Connection = oConnection;
            oCommandh.CommandType = tipoComando;
            oCommandh.CommandText = consulta;
            try
            {
                Lector = oCommandh.ExecuteReader();//ejecutar comando
            }
            catch
            {
                throw;//error de lectura
            }
            return Lector;
        }
        //metodo para select 
        public IDataReader ExecuteReader2(CommandType tipoComando, String consulta)
        {
            Lector = null;
            oCommand.Connection = oConnection;
            oCommand.CommandType = tipoComando;
            oCommand.CommandText = consulta;
            try
            {
                Lector = oCommand.ExecuteReader();//ejecutar comando
            }
            catch
            {

                throw;
            }
            return Lector;
        }
        //metodo para select con solo la primer linea de la tabla
        public String ExecuteScalar(CommandType tipoComando, String consulta)
        {
            String Lector = "";
            oCommand.Connection = oConnection;
            oCommand.CommandType = tipoComando;
            oCommand.CommandText = consulta;
            try
            {
                Lector = oCommand.ExecuteScalar().ToString();
            }
            catch
            {

                throw;
            }
            return Lector;
        }
        //metodo para insert y update
        public string ExecuteNonQuery(CommandType tipoComando, String consulta)
        {
            //creacion de objetos oCommand
            oCommand.Connection = oConnection;
            oCommand.CommandType = tipoComando;
            oCommand.CommandText = consulta;
            try
            {
                oCommand.ExecuteNonQuery();//ejecutar comando
                return "OK";
            }
            catch
            {
                throw;
            }
        }
    }
}
