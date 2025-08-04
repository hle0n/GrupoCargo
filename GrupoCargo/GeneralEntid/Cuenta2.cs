using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class Cuenta2 : Cuenta
    {      

        [DbField]
        [DataMember]
        public int IdCuenta { get; set; }

        [DbField]
        [DataMember]
        public string empresa { get; set; }

    }
}