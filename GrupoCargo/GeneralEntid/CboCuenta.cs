using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class CboCuenta : BaseDTO
    {
        [DbField]
        [DataMember]
        public string Nit { get; set; }

        [DbField]
        [DataMember]
        public string NombreCuenta { get; set; }

        [DbField]
        [DataMember]
        public string IdCuenta { get; set; }
    }
}