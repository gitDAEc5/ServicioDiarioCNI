using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicioDiarioCNI
{
    class Program
    {
        static void Main(string[] args)
        {
            //objeto de la clase
            ManejoDatos oMd = new ManejoDatos();
            oMd.cargar911();//información 9-1-1
            oMd.cargar089();//información 089
            oMd.cargar089FULL();
            //oMd.cargarSIDEEM();//información SIDEEM
        }
    }
}
