using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class Visitas : BaseDTO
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
        public int clienteActual { get; set; }

        [DbField]
        [DataMember]
        public int apl { get; set; }

        [DbField]
        [DataMember]
        public int ewl { get; set; }

        [DbField]
        [DataMember]
        public int las2 { get; set; }

        [DbField]
        [DataMember]
        public int apll { get; set; }

        [DbField]
        [DataMember]
        public string objetivos { get; set; }

        [DbField]
        [DataMember]
        public string notas { get; set; }

        [DbField]
        [DataMember]
        public string otroPlan { get; set; }

        [DbField]
        [DataMember]
        public int evento { get; set; }

        [DbField]
        [DataMember]
        public int IdCuenta { get; set; }

        [DbField]
        [DataMember]
        public int IdPlanAccion { get; set; }

        [DbField]
        [DataMember]
        public int Telemercadeo { get; set; }

        [DbField]
        [DataMember]
        public int? Cotizacion { get; set; }

        [DbField]
        [DataMember]
        public int? Modalidad { get; set; }

        //[DbField]
        //[DataMember]
        //public string TerminoNeg { get; set; }

        [DbField]
        [DataMember]
        public string PtoOrigen { get; set; }

        [DbField]
        [DataMember]
        public string PtoDestino { get; set; }

        //[DbField]
        //[DataMember]
        //public int? CotGeneradas { get; set; }

        //[DbField]
        //[DataMember]
        //public int? CotAceptadas { get; set; }

        //[DbField]
        //[DataMember]
        //public string AeroOrigen { get; set; }

        //[DbField]
        //[DataMember]
        //public string AeroDestino { get; set; }
    } 
}