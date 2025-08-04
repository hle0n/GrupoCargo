using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class FILEFECH: BaseDTO
    {
        
        [DbField]
        [DataMember]
        public string DOCUMEN { get; set; }

        [DbField]
        [DataMember]
        public string NUMERO { get; set; }

        [DbField]
        [DataMember]
        public string NUM_ITEM { get; set; }

        [DbField]
        [DataMember]
        public string CODIGO { get; set; }

        [DbField]
        [DataMember]
        public string DESCRIP { get; set; }

        [DbField]
        [DataMember]
        public DateTime? ESTIMADA { get; set; }

        [DbField]
        [DataMember]
        public DateTime? REAL { get; set; }

        [DbField]
        [DataMember]   
        public string ALARMA { get; set; } 

        [DbField]
        [DataMember]
        public string MOSTRAR { get; set; }

        [DbField]
        [DataMember]
        public string OBSERVACIO { get; set; }

        [DbField]
        [DataMember]
        public int BLOQUEAR { get; set; }

        [DbField]
        [DataMember]
        public string USUARIO_ACI { get; set; }
      
    }
}