using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class CAUGTCAB: BaseDTO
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
        public string A_NULAR { get; set; }

        [DbField]
        [DataMember]
        public string TASA { get; set; }

        [DbField]
        [DataMember]
        public int BLOQUEAR { get; set; }

        [DbField]
        [DataMember]
        public string APROBADO { get; set; }

        [DbField]
        [DataMember]
        public string RESPONSABL { get; set; }

        [DbField]
        [DataMember]
        public string OBSERVACIO { get; set; }

        [DbField]
        [DataMember]
        public string NO_ORDEN { get; set; }

        [DbField]
        [DataMember]
        public string FACT_USD { get; set; }

        [DbField]
        [DataMember]
        public DateTime? FECHA_CREA { get; set; }

        [DbField]
        [DataMember]
        public string Cufe_fac { get; set; }

        [DbField]
        [DataMember]
        public string Ctipofe { get; set; }

        [DbField]
        [DataMember]
        public decimal Base_fac { get; set; }

        [DbField]
        [DataMember]
        public decimal Iva_fac { get; set; }

        [DbField]
        [DataMember]
        public decimal Valor_fac { get; set; }

        [DbField]
        [DataMember]
        public string Arch_Zip { get; set; }

        [DbField]
        [DataMember]
        public int Ntipopago { get; set; }

        [DbField]
        [DataMember]
        public string No_Soporte { get; set; }
    }
}