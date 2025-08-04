using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class ContactoVisita : BaseDTO
    {
        [DbField]
        [DataMember]
        public string IdContanctoVisita { get; set; }

        [DbField]
        [DataMember]
        public string IdContacto { get; set; }

        [DbField]
        [DataMember]
        public string NombreContacto { get; set; }

        [DbField]
        [DataMember]
        public string IdVisita { get; set; }

    }
}