using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class VisitaDTO : BaseDTO
    {       

        [DbField]
        [DataMember]
        public string Telemercadeo { get; set; }

        [DbField]
        [DataMember]
        public string Comentarios { get; set; }

        [DbField]
        [DataMember]
        public string PtoOrigen { get; set; }

        [DbField]
        [DataMember]
        public string PtoDestino { get; set; }

        [DbField]
        [DataMember]
        public string PlanAccion { get; set; }

        [DbField]
        [DataMember]
        public string Contacto { get; set; }

        [DbField]
        [DataMember]
        public string Fecha { get; set; }
    }
}