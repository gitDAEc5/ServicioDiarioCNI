using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicioDiarioCNI
{
    class EntidadGeomatica
    {
        public int id_geo { get; set; }
        public string municipio { get; set; }
        public string colonia { get; set; }
        public string calle { get; set; }
        public string cruce { get; set; }
        public string zona { get; set; }
        public string localidad { get; set; }
        public string latitud { get; set; }
        public string longitud { get; set; }
    }
}
