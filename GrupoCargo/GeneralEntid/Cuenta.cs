using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class Cuenta : BaseDTO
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
        public string NombreCuenta { get; set; }

        [DbField]
        [DataMember]
        public string Telefono { get; set; }

        [DbField]
        [DataMember]
        public string PaginaWeb { get; set; }

        [DbField]
        [DataMember]
        public string Fax { get; set; }

        [DbField]
        [DataMember]
        public string TelefonoAlternativo { get; set; }

        [DbField]
        [DataMember]
        public string EMail { get; set; }

        [DbField]
        [DataMember]
        public string EMailAlternativo { get; set; }

        [DbField]
        [DataMember]
        public Int32? AreaContacto { get; set; }

        [DbField]
        [DataMember]
        public Int32 AsignadoA { get; set; }

        [DbField]
        [DataMember]
        public string Descripcion { get; set; }

        [DbField]
        [DataMember]
        public string Direccion { get; set; }

        [DbField]
        [DataMember]
        public Int32? idContacto { get; set; }

        [DbField]
        [DataMember]
        public string Nit { get; set; }

        [DbField]
        [DataMember]
        public int? ClienteFAM { get; set; }

        [DbField]
        [DataMember]
        public Int32 Id_Tipo { get; set; }

    }
}