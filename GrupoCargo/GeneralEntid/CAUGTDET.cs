using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class CAUGTDET:BaseDTO
    {
        [DbField]
        [DataMember]
        public string DOCUMENTO { get; set; } 

        [DbField]
        [DataMember]
        public string NUMERO_CPB { get; set; }

        [DbField]
        [DataMember]
        public DateTime FECH_FAC { get; set; }

        [DbField]
        [DataMember]
        public string CIT { get; set; }

        [DbField]
        [DataMember]
        public string RCL { get; set; }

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
        public string IVA { get; set; }

        [DbField]
        [DataMember]
        public string CEN_COSTO { get; set; }

        [DbField]
        [DataMember]
        public string CUENTA_I { get; set; }

        [DbField]
        [DataMember]
        public string CUENTA_R { get; set; }

        [DbField]
        [DataMember]
        public string CUENTA_P { get; set; }

        [DbField]
        [DataMember]
        public string CEN_COST { get; set; }

        [DbField]
        [DataMember]
        public string RTE_FTE { get; set; }

        [DbField]
        [DataMember]
        public decimal PORCENTA { get; set; }

        [DbField]
        [DataMember]
        public string SUB_COSTO { get; set; }

        [DbField]
        [DataMember]
        public string A_NULAR { get; set; }

        [DbField]
        [DataMember]
        public decimal VALOR_USD { get; set; }

        [DbField]
        [DataMember]
        public decimal TASA { get; set; }

        [DbField]
        [DataMember]
        public string FILE_NUM { get; set; }

        [DbField]
        [DataMember]
        public string CUENTA_C_S { get; set; }

        [DbField]
        [DataMember]
        public string CUENTA_IC { get; set; }

        [DbField]
        [DataMember]
        public string CUENTA_R_S { get; set; }

        [DbField]
        [DataMember]
        public string TERCERO2 { get; set; }

        [DbField]
        [DataMember]
        public int CONT_20 { get; set; }

        [DbField]
        [DataMember]
        public int CONT_40 { get; set; }

        [DbField]
        [DataMember]
        public decimal VR_BASE { get; set; }

        [DbField]
        [DataMember]
        public decimal PORC_B { get; set; }

        [DbField]
        [DataMember]
        public string RET_NAT { get; set; }

        [DbField]
        [DataMember]
        public int BLOQUEAR { get; set; }

        [DbField]
        [DataMember]
        public string C_COSTO { get; set; }

        [DbField]
        [DataMember]
        public string DESCRIP { get; set; }

        [DbField]
        [DataMember]
        public string FACTURA2 { get; set; }

        [DbField]
        [DataMember]
        public decimal IVA2 { get; set; }

        [DbField]
        [DataMember]
        public string CIUDAD_DES { get; set; }

        [DbField]
        [DataMember]
        public string RET_CRE { get; set; }

        [DbField]
        [DataMember]
        public string COD_PRE { get; set; }

        [DbField]
        [DataMember]
        public string ESQUEMA { get; set; }
    }
}