using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class ComercialCRM : BaseDTO
    {
        [DbField]
        [DataMember]
        public string IdUsuario { get; set; }

        [DbField]
        [DataMember]
        public string Usuario { get; set; }

        [DbField]
        [DataMember]
        public string NombreComercial { get; set; }

    }
}