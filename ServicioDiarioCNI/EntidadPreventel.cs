using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicioDiarioCNI
{
    class EntidadPreventel
    {
        //clase general
        public class d_preventel
        {
            public int contador_serv { get; set; }  // equivalente a contador_serv INT PRIMARY KEY
            public int id_user { get; set; }        // equivalente a id_user INT
            public int id_geo { get; set; }         // equivalente a id_geo INT
            public string municipio { get; set; }   // equivalente a municipio VARCHAR(40)
            public string colonia { get; set; }     // equivalente a colonia VARCHAR(50)
            public string calle_hechos { get; set; }    // equivalente a calle_hechos VARCHAR(60)
            public string cruce1_hechos { get; set; }   // equivalente a cruce1_hechos VARCHAR(60)
            public string cruce2_hechos { get; set; }   // equivalente a cruce2_hechos VARCHAR(60)
            public string num_ext_hechos { get; set; }  // equivalente a num_ext_hechos VARCHAR(10)
            public DateTime fecha { get; set; }     // equivalente a fecha DATE
            public DateTime hora { get; set; }      // equivalente a hora DATETIME
            public string horario_delito { get; set; }  // equivalente a horario_delito VARCHAR(12)
            public string actitud { get; set; }     // equivalente a actitud VARCHAR(10)
            public string delito { get; set; }      // equivalente a delito VARCHAR(30)
            public string otros_delitos { get; set; }   // equivalente a otros_delitos VARCHAR(60)
            public string otras_drogas { get; set; }    // equivalente a otras_drogas VARCHAR(60)
            public string lugar_venta { get; set; }     // equivalente a lugar_venta VARCHAR(20)
            public string medio { get; set; }       // equivalente a medio VARCHAR(30)
            public string latitud { get; set; }     // equivalente a latitud varchar(50)
            public string longitud { get; set; }    // equivalente a longitud varchar(50)
        }
        //clase general
        public class d_preventel_c
        {
            public int MUNICIPIO { get; set; }  // equivalente a contador_serv INT PRIMARY KEY
            public int COLONIA { get; set; }        // equivalente a id_user INT
            public int CALLE { get; set; }         // equivalente a id_geo INT
            public string CRUCE_1 { get; set; }   // equivalente a municipio VARCHAR(40)
            public string CRUCE_2 { get; set; }     // equivalente a colonia VARCHAR(50)
            public double LATITUD { get; set; }    // equivalente a calle_hechos VARCHAR(60)
            public double LONGITUD { get; set; }   // equivalente a cruce1_hechos VARCHAR(60)
            public string AÑO { get; set; }   // equivalente a cruce2_hechos VARCHAR(60)
            public string MES { get; set; }  // equivalente a num_ext_hechos VARCHAR(10)
            public string TD { get; set; }   // equivalente a cruce2_hechos VARCHAR(60)
            public string DOS { get; set; }  // equivalente a num_ext_hechos VARCHAR(10)
            public string TIPO_DE_DENUNCIA { get; set; }   // equivalente a cruce2_hechos VARCHAR(60)
            public string denuncia { get; set; }  // equivalente a num_ext_hechos VARCHAR(10)
            public string actitud { get; set; }   // equivalente a cruce2_hechos VARCHAR(60)
            public string delito { get; set; }  // equivalente a num_ext_hechos VARCHAR(10)
            public string droga { get; set; }   // equivalente a cruce2_hechos VARCHAR(60)
            public string otros_delitos { get; set; }  // equivalente a num_ext_hechos VARCHAR(10)
            public string otras_drogas { get; set; }   // equivalente a cruce2_hechos VARCHAR(60)
            public string municipio { get; set; }   // equivalente a cruce2_hechos VARCHAR(60)
            public string colonia { get; set; }  // equivalente a num_ext_hechos VARCHAR(10)
            public string calle_hechos { get; set; }   // equivalente a cruce2_hechos VARCHAR(60)
            public string cruce1_hechos { get; set; }   // equivalente a cruce2_hechos VARCHAR(60)
            public string cruce2_hechos { get; set; }   // equivalente a cruce2_hechos VARCHAR(60)
            public string num_ext_hechos { get; set; }   // equivalente a cruce2_hechos VARCHAR(60)
            public DateTime fecha_año_mes { get; set; }     // equivalente a fecha DATE
            public DateTime hora { get; set; }      // equivalente a hora DATETIME
            public string detenidos { get; set; }  // equivalente a num_ext_hechos VARCHAR(10)
            public string horarios_hechos { get; set; }  // equivalente a num_ext_hechos VARCHAR(10)
            public string cve_receptor { get; set; }  // equivalente a num_ext_hechos VARCHAR(10)
            public string guia_roji { get; set; }  // equivalente a horario_delito VARCHAR(12)
            public string lugar_venta { get; set; }     // equivalente a actitud VARCHAR(10)
            public string correo_voz { get; set; }      // equivalente a delito VARCHAR(30)
            public string correo_web { get; set; }   // equivalente a otros_delitos VARCHAR(60)
            public string medio { get; set; }    // equivalente a otras_drogas VARCHAR(60)
            public string id_geo { get; set; }     // equivalente a lugar_venta VARCHAR(20)
            public string Municipio_GEO { get; set; }       // equivalente a medio VARCHAR(30)
            public string Colonia_GEO { get; set; }     // equivalente a latitud varchar(50)
            public string Zona_GEO { get; set; }    // equivalente a longitud varchar(50)
            public string Localidad_GEO { get; set; }       // equivalente a medio VARCHAR(30)
            public string Calle_GEO { get; set; }     // equivalente a latitud varchar(50)
            public string Cruce1_GEO { get; set; }    // equivalente a longitud varchar(50)
            public string Presuntos_Responsables { get; set; }       // equivalente a medio VARCHAR(30)
            public string Vehiculos_Involucrados { get; set; }     // equivalente a latitud varchar(50)
            public string Dependencia_Turnada { get; set; }    // equivalente a longitud varchar(50)
            public string Hechos { get; set; }    // equivalente a longitud varchar(50)
        }
        //clase d_drogas
        public class d_drogas
        {
            public int contador_serv { get; set; }            // equivalente a contador_serv INT
            public string descripcion_delito { get; set; }    // equivalente a descripcion_delito VARCHAR(30)
            public string descripcion_modalidad { get; set; } // equivalente a descripcion_modalidad VARCHAR(20)
        }
        //clase d_presuntos_resp
        public class d_presuntos_resp
        {
            public int contador_serv { get; set; }       // equivalente a contador_serv INT
            public string nombre { get; set; }           // equivalente a nombre VARCHAR(30)
            public string a_paterno { get; set; }        // equivalente a a_paterno VARCHAR(30)
            public string a_materno { get; set; }        // equivalente a a_materno VARCHAR(30)
            public string alias { get; set; }            // equivalente a alias VARCHAR(20)
            public int estatura { get; set; }            // equivalente a estatura INT
            public int edad { get; set; }                // equivalente a edad INT
            public char sexo { get; set; }               // equivalente a sexo CHAR(1)
            public string complexion { get; set; }       // equivalente a complexion VARCHAR(20)
            public string tez { get; set; }              // equivalente a tez VARCHAR(20)
            public string senias_part { get; set; }      // equivalente a senias_part TEXT
        }
        //clase d_vehiculos
        public class d_vehiculos
        {
            public int contador_serv { get; set; }    // equivalente a contador_serv INT
            public string placas { get; set; }        // equivalente a placas VARCHAR(10)
            public string marca { get; set; }         // equivalente a marca VARCHAR(60)
            public string tipo { get; set; }          // equivalente a tipo VARCHAR(50)
            public int modelo { get; set; }           // equivalente a modelo INT
            public string color { get; set; }         // equivalente a color VARCHAR(60)
            public string tripulante { get; set; }    // equivalente a tripulante VARCHAR(12)
            public string observaciones { get; set; } // equivalente a observaciones TEXT
        }
        //clase d_turnados
        public class d_turnados
        {
            public int contador_serv { get; set; }            // equivalente a contador_serv INT
            public DateTime fecha_trunado { get; set; }       // equivalente a fecha_trunado DATE
            public string dependencia_trunado { get; set; }   // equivalente a dependencia_trunado VARCHAR(60)
            public string oficio_turnado { get; set; }        // equivalente a oficio_turnado VARCHAR(100)
            public string respuesta { get; set; }             // equivalente a respuesta TEXT
            public string oficio_respuesta { get; set; }      // equivalente a oficio_respuesta VARCHAR(100)
            public string dependencia_responde { get; set; }  // equivalente a dependencia_responde VARCHAR(60)
            public DateTime fecha_resp { get; set; }          // equivalente a fecha_resp DATE
            public int n_detenidos { get; set; }              // equivalente a n_detenidos INT
            public string observaciones { get; set; }         // equivalente a observaciones TEXT
            public DateTime fecha_hora { get; set; }          // equivalente a fecha_hora DATE
        }
        //clase d_usuarios
        public class d_usuarios
        {
            public int id_usuario { get; set; }    // equivalente a id_usuario INT PRIMARY KEY
            public string nombre { get; set; }     // equivalente a nombre VARCHAR(40)
            public string observ { get; set; }     // equivalente a observ VARCHAR(255)
        }
    }
}
