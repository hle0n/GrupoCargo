using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class OTROS_DATOS_FEN : BaseDTO
    {
        [DbField]
        [DataMember]
        public string NUMERO { get; set; }

        [DbField]
        [DataMember]
        public string COD_VEND { get; set; }

        [DbField]
        [DataMember]
        public string DOCUMEN { get; set; }

        [DbField]
        [DataMember]
        public string CLI_REFERIDO { get; set; }

        [DbField]
        [DataMember]
        public string NOTIROUINS { get; set; }

        [DbField]
        [DataMember]
        public string COMENTARIO { get; set; }
    }
}