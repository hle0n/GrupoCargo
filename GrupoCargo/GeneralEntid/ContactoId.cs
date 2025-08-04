using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class ContactoId : BaseDTO
    {
        [DbField]
        [DataMember]
        public string IdContacto { get; set; }

        [DbField]
        [DataMember]
        public string NombreCompleto { get; set; }

        [DbField]
        [DataMember]
        public string NombreContacto { get; set; }

        [DbField]
        [DataMember]
        public string Apellido { get; set; }

        [DbField]
        [DataMember]
        public string Telefono { get; set; }

        [DbField]
        [DataMember]
        public string EMail { get; set; }

        [DbField]
        [DataMember]
        public string Ciudad { get; set; }

        [DbField]
        [DataMember]
        public string Direccion { get; set; }

        [DbField]
        [DataMember]
        public string Cargo { get; set; }

   
    }
}