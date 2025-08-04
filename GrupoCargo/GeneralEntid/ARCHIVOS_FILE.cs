using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class ARCHIVOS_FILE : BaseDTO
    {
        [DbField]
        [DataMember]
        public string RutaArchivo { get; set; }

        [DbField]
        [DataMember]
        public string NombreArchivo { get; set; }

        [DbField]
        [DataMember]
        public string NombreCopia { get; set; }

        [DbField]
        [DataMember]
        public string Codigo { get; set; }

        [DbField]
        [DataMember]
        public string File { get; set; }

        [DbField]
        [DataMember]
        public string Hbl { get; set; }=null;

        [DbField]
        [DataMember]
        public string Extension { get; set; }

        [DbField]
        [DataMember]
        public DateTime? FechaCargue { get; set; }

        [DbField]
        [DataMember]
        public DateTime? FechaCopia { get; set; }

        [DbField]
        [DataMember]
        public bool Copiado { get; set; }

        [DbField]
        [DataMember]
        public string Base64 { get; set; }

    }

}