using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class TASA:BaseDTO
    {
        [DbField]
        [DataMember]
        public string MONEDA { get; set; }

        [DbField]
        [DataMember]
        public string MCB_VALOR { get; set; }

        [DbField]
        [DataMember]
        public string MCB_FECHA { get; set; }
    }
}