using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class LINEAMAR : BaseDTO
    {
        [DbField]
        [DataMember]
        public string LNA { get; set; }

        [DbField]
        [DataMember]
        public string NOL { get; set; }
    }
}