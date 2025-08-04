using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;


namespace GrupoCargo.GeneralEntid
{
    public class TABCCOST : BaseDTO
    {
        [DbField]
        [DataMember]
        public string CEN_COSTO { get; set; }

        [DbField]
        [DataMember]
        public string CCO_DESCRI { get; set; }

        [DbField]
        [DataMember]
        public string SUB_COSTO { get; set; }

        [DbField]
        [DataMember]
        public string LNA { get; set; }

        [DbField]
        [DataMember]
        public string NOMBRE_LNA { get; set; }

        [DbField]
        [DataMember]
        public string PAIS_LNA { get; set; }

        [DbField]
        [DataMember]
        public string NIT_LNA { get; set; }

        [DbField]
        [DataMember]
        public string FACTURA { get; set; }

        [DbField]
        [DataMember]
        public string PROVEEDOR { get; set; }

        [DbField]
        [DataMember]
        public string OBLIGACION { get; set; }

        [DbField]
        [DataMember]
        public string ORDEN_PAGO { get; set; }

        [DbField]
        [DataMember]
        public string OPERATIVO { get; set; }

        [DbField]
        [DataMember]
        public string COMENTARIO { get; set; }

        [DbField]
        [DataMember]
        public string TERCERO_VISUAL { get; set; }

        [DbField]
        [DataMember]
        public string FACTURA_VISUAL { get; set; }

        [DbField]
        [DataMember]
        public string OBLIGACION_VISUAL { get; set; }

        [DbField]
        [DataMember]
        public string ORDEN_PAGO_VISUAL { get; set; }

        [DbField]
        [DataMember]
        public string OPERATIVO_VISUAL { get; set; }

        [DbField]
        [DataMember]
        public string COMENTARIO_VISUAL { get; set; }

        [DbField]
        [DataMember]
        public DateTime? FECHA_ONP { get; set; }

        [DbField]
        [DataMember]
        public DateTime FECHA_ONP_VISUAL { get; set; }
    }
}