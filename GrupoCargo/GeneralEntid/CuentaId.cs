using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class CuentaId : BaseDTO
    {      
        [DbField]
        [DataMember]
        public int IdCuenta { get; set; }

        [DbField]
        [DataMember]
        public string NombreCuenta { get; set; }

        [DbField]
        [DataMember]
        public string Telefono { get; set; }

        [DbField]
        [DataMember]
        public string EMail { get; set; }

        [DbField]
        [DataMember]
        public string EMailAlternativo { get; set; }
   
        [DbField]
        [DataMember]
        public string Comercial { get; set; }
  
        [DbField]
        [DataMember]
        public string Direccion { get; set; }

        [DbField]
        [DataMember]
        public Int32? idContacto { get; set; }

        [DbField]
        [DataMember]
        public string Nit { get; set; }
   
    }
}