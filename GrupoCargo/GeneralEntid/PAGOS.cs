using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class PAGOS:BaseDTO
    {
        [DbField]
        [DataMember]
        public string TIPO_PAGO { get; set; }

        [DbField]
        [DataMember]
        public string NOM_TIPO { get; set; }
    }
}