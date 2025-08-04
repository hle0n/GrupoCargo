using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class CboPuerto : BaseDTO
    {
        [DbField]
        [DataMember]
        public string Codigo { get; set; }

        [DbField]
        [DataMember]
        public string Nombre { get; set; }
    }
}