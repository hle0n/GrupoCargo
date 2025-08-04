using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class AGENTE_ADUANA : BaseDTO
    {
        [DbField]
        [DataMember]
        public string ID_AGENTE { get; set; }

        [DbField]
        [DataMember]
        public string NIT_AGENTE { get; set; }

        [DbField]
        [DataMember]
        public string NOMBRE_AGENTE { get; set; }       

    }
}