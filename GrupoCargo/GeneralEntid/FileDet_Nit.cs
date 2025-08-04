using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class FileDet_Nit: BaseDTO
    {
        [DbField]
        [DataMember]
        public string CODIGO { get; set; }

        [DbField]
        [DataMember]
        public string DESCRIP { get; set;}

        [DbField]
        [DataMember]
        public decimal RATE { get; set;}

        [DbField]
        [DataMember]
        public bool FACTURADO { get; set; }

        [DbField]
        [DataMember]
        public string BL_MASTER { get; set; }

        [DbField]
        [DataMember]
        public DateTime DATE_CRT { get; set; }
    }
}