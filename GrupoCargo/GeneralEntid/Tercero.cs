using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class Tercero: BaseDTO
    {
        [DbField]
        [DataMember]
        public string TERCERO { get; set; }

        [DbField]
        [DataMember]
        public string TER_RAZONS { get; set; }

    }
}