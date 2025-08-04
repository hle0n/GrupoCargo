using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class Contacto : BaseDTO
    {
        [DbField]
        [DataMember]
        public string CreatedBy { get; set; }

        [DbField]
        [DataMember]
        public DateTime CreatedDate { get; set; }

        [DbField]
        [DataMember]
        public string UpdatedBy { get; set; }

        [DbField]
        [DataMember]
        public DateTime UpdatedDate { get; set; }

        [DbField]
        [DataMember]
        public string NombreContacto { get; set; }

        [DbField]
        [DataMember]
        public string Apellido { get; set; }

        [DbField]
        [DataMember]
        public Int32 Cuenta { get; set; }

        [DbField]
        [DataMember]
        public string Telefono { get; set; }

        [DbField]
        [DataMember]
        public string EMail { get; set; }

        [DbField]
        [DataMember]
        public Int32? AsignadoA { get; set; }

        [DbField]
        [DataMember]
        public Int32 Ciudad { get; set; }

        [DbField]
        [DataMember]
        public string OtroTelefono { get; set; }

        [DbField]
        [DataMember]
        public string Direccion { get; set; }

        [DbField]
        [DataMember]
        public Int32 Cargo { get; set; }

        [DbField]
        [DataMember]
        public Int32? elegidoNotificacionZarpe { get; set; }

        [DbField]
        [DataMember]
        public Int32? elegidoNotificacionArribo { get; set; }

        [DbField]
        [DataMember]
        public string Direccion2 { get; set; }

        [DbField]
        [DataMember]
        public int Activo { get; set; }

        [DbField]
        [DataMember]
        public DateTime fechaCumple { get; set; }
    }
}