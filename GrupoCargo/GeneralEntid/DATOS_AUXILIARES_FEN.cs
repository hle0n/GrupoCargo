using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class DATOS_AUXILIARES_FEN : BaseDTO
    {
        [DbField]
        [DataMember]
        public string MODALIDAD { get; set; }

        [DbField]
        [DataMember]
        public string NOMBRE { get; set; }

        [DbField]
        [DataMember]
        public string VALORES { get; set; }
    }
}