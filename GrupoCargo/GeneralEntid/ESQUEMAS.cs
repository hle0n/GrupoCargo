using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class ESQUEMAS : BaseDTO
    {
        [DbField]
        [DataMember]
        public string ESQUEMA { get; set; }

        [DbField]
        [DataMember]
        public string DESCRIPCIO { get; set; }
    }
}