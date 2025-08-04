using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class RESPONSAB:BaseDTO
    {
        [DbField]
        [DataMember]
        public decimal CODIGO { get; set; }

        [DbField]
        [DataMember]
        public string NOMBRE { get; set; }
    }
}