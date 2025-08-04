using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class Pais : BaseDTO
    {
        [DbField]
        [DataMember]
        public string PAIS { get; set; }

        [DbField]
        [DataMember]
        public string NMP { get; set; }
    }
}