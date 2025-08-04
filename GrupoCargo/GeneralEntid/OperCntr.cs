using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class OperCntr: BaseDTO
    {
        [DbField]
        [DataMember]
        public string Codigo { get; set; }

        [DbField]
        [DataMember]
        public string Tercero { get; set; }

        [DbField]
        [DataMember]
        public string Origen { get; set; }

        [DbField]
        [DataMember]
        public string Destino { get; set; }

        [DbField]
        [DataMember]
        public string FechaCreacion { get; set; }

        [DbField]
        [DataMember]
        public string BlMaster { get; set; }

        [DbField]
        [DataMember]
        public string BlHijo { get; set; }

        [DbField]
        [DataMember]
        public string DiasLibres { get; set; }

        [DbField]
        [DataMember]
        public string Contenedor { get; set; }

        [DbField]
        [DataMember]
        public string TamanoCntr { get; set; }

        [DbField]
        [DataMember]
        public string Paquetes { get; set; }

        [DbField]
        [DataMember]
        public string Sello { get; set; }

    }
}