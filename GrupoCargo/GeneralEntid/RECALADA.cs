using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class RECALADA:BaseDTO
    {
        [DbField]
        [DataMember]
        public string RCL { get; set; }

        [DbField]
        [DataMember]
        public string LNA { get; set; }

    }
}