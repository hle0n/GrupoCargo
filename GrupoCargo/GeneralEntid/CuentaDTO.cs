using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class CuentaDTO : BaseDTO
    {     

        [DbField]
        [DataMember]
        [Required]
        public string NombreCuenta { get; set; }

        [DbField]
        [DataMember]
        public string Telefono { get; set; }

        [DbField]
        [DataMember]
        [Required]
        public string Nit { get; set; }

        [DbField]
        [DataMember]
        public string Direccion { get; set; }

        [DbField]
        [DataMember]
        public string Email { get; set; }

        [DbField]
        [DataMember]
        public string EmailAlternativo { get; set; }

    }
}