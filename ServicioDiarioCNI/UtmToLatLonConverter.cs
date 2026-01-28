using ProjNet.CoordinateSystems;
using ProjNet.CoordinateSystems.Transformations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicioDiarioCNI
{
    class UtmToLatLonConverter
    {
        //Zona: 13N
        public string ConvertTolatlngString(double utmX, double utmY)
        {
            double latfromutm = 0;
            double longfromutm = 0;
            try
            {
                //TRANSFORMAR DATOS
                CoordinateTransformationFactory ctfac = new CoordinateTransformationFactory();
                CoordinateSystem wgs84geo = ProjNet.CoordinateSystems.GeographicCoordinateSystem.WGS84;
                CoordinateSystem utm = ProjNet.CoordinateSystems.ProjectedCoordinateSystem.WGS84_UTM(13, true);
                ICoordinateTransformation trans = ctfac.CreateFromCoordinateSystems(utm, wgs84geo);
                double[] pUtm = trans.MathTransform.Transform(new double[] { utmX, utmY });
                //LATITUD Y LONGITUD
                latfromutm = pUtm[1];
                longfromutm = pUtm[0];
            }
            catch (Exception ex)
            {
                throw;
            }
            return latfromutm.ToString() + "," + longfromutm.ToString();
        }
    }
}
