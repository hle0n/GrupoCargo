using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class ContactoDTO : BaseDTO
    {
        [DbField]
        [DataMember]
        [Required]
        public int IdContacto { get; set; }

        [DbField]
        [DataMember]
        [Required]
        public string NombreContacto { get; set; }

        [DbField]
        [DataMember]
        public string Apellido { get; set; }

        [DbField]
        [DataMember]
        [Required]
        public string Telefono { get; set; }

        [DbField]
        [DataMember]
        public string OtroTelefono { get; set; }

        [DbField]
        [DataMember]
        public string Direccion { get; set; }

        [DbField]
        [DataMember]
        public string Email { get; set; }
    }
}