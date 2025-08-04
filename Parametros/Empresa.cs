using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parametros.Empresa
{
    //typo enum string para obtener informacion segun se requiera
    public class Linea
    {
        //solo se debe colocar los nombres de las lineas(value) que sean diferentes al nombre de la empresa segun la aplicacion.
        public string OVERSEAS { get { return "OVS"; } }
        public string ULS { get { return "ULS"; } }
        public string BVL { get { return "BVL"; } }
        public string CROL { get { return "CROL"; } }
        public string ULSZF { get { return "ULS"; } }
    }

    public class color
    {
        //esta opcion no esta en uso ya que se esta validando desde el webconfig
        public string ULS { get { return "#00869E"; } }
        public string OVERSEAS { get { return "#800080"; } }
    }
}

