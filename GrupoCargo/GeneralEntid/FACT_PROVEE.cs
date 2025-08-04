using System.Runtime.Serialization;
using System;
using System.Collections.Generic;
using System.Data;

namespace GrupoCargo.GeneralEntid{

    public class FACT_PROVEE : BaseDTO
    {

        [DbField]
        [DataMember]
        public string DOCUMENTO { get; set; }

        [DbField]
        [DataMember]
        public string NUMERO_CPB { get; set; }

        [DbField]
        [DataMember]
        public string TERCERO { get; set; }

        [DbField]
        [DataMember]
        public DateTime? FECH_FAC { get; set; }

        [DbField]
        [DataMember]
        public string LNA { get; set; }

        [DbField]
        [DataMember]
        public decimal VALOR { get; set; }

        [DbField]
        [DataMember]
        public decimal NUM_ITEM { get; set; }

        [DbField]
        [DataMember]
        public string TPO_PAGO { get; set; }

        [DbField]
        [DataMember]
        public DateTime? FECH_VEN { get; set; }

        [DbField]
        [DataMember]
        public string NUMERO_FAC { get; set; }

        [DbField]
        [DataMember]
        public decimal DCTO { get; set; }

        [DbField]
        [DataMember]
        public string CIUDAD { get; set; }

        [DbField]
        [DataMember]
        public string CEN_COST { get; set; }

        [DbField]
        [DataMember]
        public Int32 BLOQUEAR { get; set; }

        [DbField]
        [DataMember]
        public string ANULADA { get; set; }

        [DbField]
        [DataMember]
        public string APROBADO { get; set; }

        [DbField]
        [DataMember]
        public string RESPONSABL { get; set; }

        [DbField]
        [DataMember]
        public string ESTADO { get; set; }

        [DbField]
        [DataMember]
        public string OBSERVACIO { get; set; }

        [DbField]
        [DataMember]
        public string NO_ORDEN { get; set; }

        [DbField]
        [DataMember]
        public string NOMBRE { get; set; }

        [DbField]
        [DataMember]
        public string REVISADO { get; set; }

        [DbField]
        [DataMember]
        public decimal SALDO { get; set; }
    }
}